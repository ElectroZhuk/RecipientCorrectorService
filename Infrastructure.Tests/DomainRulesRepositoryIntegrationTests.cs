using Application.Exceptions;
using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests;

[Collection("postgres")]
public class DomainRulesRepositoryIntegrationTests
{
    private readonly PostgresContainerFixture _fixture;

    public DomainRulesRepositoryIntegrationTests(PostgresContainerFixture fixture)
    {
        _fixture = fixture;
    }

    private static CancellationToken Ct => CancellationToken.None;

    private static EmailAddress Address(string value) => new(value);

    private static DomainRule Rule(string domain, string[]? exclude = null, string[]? include = null) =>
        new(
            new EmailDomain(domain),
            (exclude ?? []).Select(Address).ToHashSet(),
            (include ?? []).Select(Address).ToHashSet());

    private DomainRulesRepository CreateRepository() => new(_fixture.CreateDbContext());

    private async Task ClearAsync()
    {
        await using var context = _fixture.CreateDbContext();
        await context.Database.ExecuteSqlRawAsync("DELETE FROM domain_rule_addresses; DELETE FROM domain_rules;");
    }

    private async Task<DomainRuleEntity> LoadEntityAsync(Guid id)
    {
        await using var context = _fixture.CreateDbContext();
        return await context.DomainRules
            .Include(r => r.Addresses)
            .SingleAsync(r => r.Id == id);
    }

    [Fact]
    public async Task CreateAsync_Should_PersistRuleWithAddresses()
    {
        await ClearAsync();
        var repository = CreateRepository();
        var domain = "create-test.com";

        var created = await repository.CreateAsync(
            Rule(domain, exclude: ["a@create-test.com"], include: ["b@create-test.com"]), Ct);

        created.Id.Should().NotBeEmpty();
        created.Rule.EmailDomain.Name.Should().Be(domain);

        var entity = await LoadEntityAsync(created.Id);
        entity.Addresses
            .Where(a => a.Kind == AddressKind.Exclude).Select(a => a.Address)
            .Should().BeEquivalentTo(["a@create-test.com"]);
        entity.Addresses
            .Where(a => a.Kind == AddressKind.Include).Select(a => a.Address)
            .Should().BeEquivalentTo(["b@create-test.com"]);
    }

    [Fact]
    public async Task CreateAsync_Should_Throw_WhenDomainAlreadyExists()
    {
        await ClearAsync();
        var repository = CreateRepository();
        var domain = "dup-test.com";

        await repository.CreateAsync(Rule(domain), Ct);

        var act = () => repository.CreateAsync(Rule(domain), Ct);

        await act.Should().ThrowAsync<RuleAlreadyExistException>();
    }

    [Fact]
    public async Task GetRulesForDomainsAsync_Should_ReturnOnlyRulesForRequestedDomains()
    {
        await ClearAsync();
        var repository = CreateRepository();
        await repository.CreateAsync(Rule("first.com", exclude: ["a@first.com"]), Ct);
        await repository.CreateAsync(Rule("second.com", include: ["b@second.com"]), Ct);

        var result = await repository.GetRulesForDomainsAsync([new EmailDomain("first.com")], Ct);

        result.Should().HaveCount(1);
        result.Single().EmailDomain.Name.Should().Be("first.com");
        result.Single().ExcludeAddresses.Select(a => a.Value).Should().BeEquivalentTo(["a@first.com"]);
    }

    [Fact]
    public async Task GetAsync_Should_ReturnNull_WhenNotFound()
    {
        await ClearAsync();
        var repository = CreateRepository();

        var result = await repository.GetAsync(Guid.NewGuid(), Ct);

        result.Should().BeNull();
    }

    [Fact]
    public async Task FindAsync_Should_ReturnRuleByDomain()
    {
        await ClearAsync();
        var repository = CreateRepository();
        var created = await repository.CreateAsync(Rule("find-test.com", include: ["x@find-test.com"]), Ct);

        var found = await repository.FindAsync(new EmailDomain("find-test.com"), Ct);

        found.Should().NotBeNull();
        found!.Id.Should().Be(created.Id);
        found.Rule.IncludeAddresses.Select(a => a.Value).Should().BeEquivalentTo(["x@find-test.com"]);
    }

    [Fact]
    public async Task FindAsync_Should_ReturnNull_WhenNotFound()
    {
        await ClearAsync();
        var repository = CreateRepository();

        var result = await repository.FindAsync(new EmailDomain("absent.com"), Ct);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAddressesAsync_Should_ReplaceAddresses()
    {
        await ClearAsync();
        var repository = CreateRepository();
        var created = await repository.CreateAsync(Rule("update-test.com", exclude: ["old@update-test.com"]), Ct);

        await repository.UpdateAddressesAsync(
            created.Id,
            Rule("update-test.com", exclude: ["new@update-test.com"], include: ["included@update-test.com"]),
            Ct);

        var entity = await LoadEntityAsync(created.Id);
        entity.Addresses
            .Where(a => a.Kind == AddressKind.Exclude).Select(a => a.Address)
            .Should().BeEquivalentTo(["new@update-test.com"]);
        entity.Addresses
            .Where(a => a.Kind == AddressKind.Include).Select(a => a.Address)
            .Should().BeEquivalentTo(["included@update-test.com"]);
    }

    [Fact]
    public async Task UpdateAddressesAsync_Should_Throw_WhenRuleNotFound()
    {
        await ClearAsync();
        var repository = CreateRepository();

        var act = () => repository.UpdateAddressesAsync(Guid.NewGuid(), Rule("update-missing.com"), Ct);

        await act.Should().ThrowAsync<RuleNotFoundByIdException>();
    }

    [Fact]
    public async Task DeleteAsync_Should_RemoveRuleAndItsAddresses()
    {
        await ClearAsync();
        var created = await CreateRepository().CreateAsync(
            Rule("delete-test.com", exclude: ["a@delete-test.com"]), Ct);

        await CreateRepository().DeleteAsync(created.Id, Ct);

        (await CreateRepository().FindAsync(new EmailDomain("delete-test.com"), Ct)).Should().BeNull();

        await using var context = _fixture.CreateDbContext();
        (await context.DomainRuleAddresses.CountAsync(a => a.DomainRuleId == created.Id)).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_Should_Throw_WhenRuleNotFound()
    {
        await ClearAsync();
        var repository = CreateRepository();

        var act = () => repository.DeleteAsync(Guid.NewGuid(), Ct);

        await act.Should().ThrowAsync<RuleNotFoundByIdException>();
    }

    [Fact]
    public async Task UniqueDomainIndex_Should_RejectDuplicateDomains()
    {
        await ClearAsync();
        await using var context = _fixture.CreateDbContext();
        context.DomainRules.Add(new DomainRuleEntity { Id = Guid.NewGuid(), Domain = "unique-test.com" });
        context.DomainRules.Add(new DomainRuleEntity { Id = Guid.NewGuid(), Domain = "unique-test.com" });

        var act = () => context.SaveChangesAsync(Ct);

        await act.Should().ThrowAsync<DbUpdateException>();
    }
}