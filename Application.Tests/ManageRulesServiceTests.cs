using Application.Dtos;
using Application.Exceptions;
using Application.Models;
using Application.Repositories;
using Application.Services.Rules;
using Domain.Models;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Application.Tests;

public class ManageRulesServiceTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static EmailAddress Address(string value) => new(value);

    private static DomainRule Rule(string domain = "example.com",
        IEnumerable<string>? exclude = null,
        IEnumerable<string>? include = null) =>
        new(
            new EmailDomain(domain),
            (exclude ?? []).Select(Address).ToHashSet(),
            (include ?? []).Select(Address).ToHashSet());

    private static CreateRuleDto CreateRequest(string domain = "example.com") =>
        new()
        {
            Domain = domain,
            ExcludeAddresses = ["excluded@example.com"],
            IncludeAddresses = ["included@example.com"]
        };

    [Fact]
    public async Task Create_Should_CreateNewRule_WhenNotExists()
    {
        var repository = new Mock<IRulesRepository>();
        var id = Guid.NewGuid();
        var createdRule = new ApplicationRule(id, Rule(exclude: ["excluded@example.com"], include: ["included@example.com"]));
        repository.Setup(r => r.FindAsync(new EmailDomain("example.com"), Ct)).ReturnsAsync((ApplicationRule?)null);
        repository.Setup(r => r.CreateAsync(It.IsAny<DomainRule>(), Ct)).ReturnsAsync(createdRule);

        var service = new ManageRulesService(repository.Object);

        var result = await service.Create(CreateRequest(), Ct);

        result.Id.Should().Be(id);
        result.Domain.Should().Be("example.com");
        result.ExcludeAddresses.Should().BeEquivalentTo(["excluded@example.com"]);
        result.IncludeAddresses.Should().BeEquivalentTo(["included@example.com"]);
    }

    [Fact]
    public async Task Create_Should_Throw_WhenRuleAlreadyExists()
    {
        var repository = new Mock<IRulesRepository>();
        var existing = new ApplicationRule(Guid.NewGuid(), Rule());
        repository.Setup(r => r.FindAsync(new EmailDomain("example.com"), Ct)).ReturnsAsync(existing);

        var service = new ManageRulesService(repository.Object);

        var act = () => service.Create(CreateRequest(), Ct);

        await act.Should().ThrowAsync<RuleAlreadyExistException>()
            .Where(e => e.Domain == "example.com");
        repository.Verify(r => r.CreateAsync(It.IsAny<DomainRule>(), Ct), Times.Never);
    }

    [Fact]
    public async Task Get_Should_ReturnRule_WhenExists()
    {
        var repository = new Mock<IRulesRepository>();
        var id = Guid.NewGuid();
        repository.Setup(r => r.GetAsync(id, Ct)).ReturnsAsync(new ApplicationRule(id, Rule()));

        var service = new ManageRulesService(repository.Object);

        var result = await service.Get(id, Ct);

        result.Id.Should().Be(id);
        result.Domain.Should().Be("example.com");
    }

    [Fact]
    public async Task Get_Should_Throw_WhenNotFound()
    {
        var repository = new Mock<IRulesRepository>();
        var id = Guid.NewGuid();
        repository.Setup(r => r.GetAsync(id, Ct)).ReturnsAsync((ApplicationRule?)null);

        var service = new ManageRulesService(repository.Object);

        var act = () => service.Get(id, Ct);

        await act.Should().ThrowAsync<RuleNotFoundByIdException>()
            .Where(e => e.Id == id);
    }

    [Fact]
    public async Task Find_Should_ReturnRule_WhenExists()
    {
        var repository = new Mock<IRulesRepository>();
        repository.Setup(r => r.FindAsync(new EmailDomain("example.com"), Ct))
            .ReturnsAsync(new ApplicationRule(Guid.NewGuid(), Rule()));

        var service = new ManageRulesService(repository.Object);

        var result = await service.Find("example.com", Ct);

        result.Domain.Should().Be("example.com");
    }

    [Fact]
    public async Task Find_Should_Throw_WhenNotFound()
    {
        var repository = new Mock<IRulesRepository>();
        repository.Setup(r => r.FindAsync(new EmailDomain("example.com"), Ct)).ReturnsAsync((ApplicationRule?)null);

        var service = new ManageRulesService(repository.Object);

        var act = () => service.Find("example.com", Ct);

        await act.Should().ThrowAsync<RuleNotFoundByDomainException>()
            .Where(e => e.Domain == "example.com");
    }

    [Fact]
    public async Task Delete_Should_CallRepositoryWithId()
    {
        var repository = new Mock<IRulesRepository>();
        var id = Guid.NewGuid();

        var service = new ManageRulesService(repository.Object);

        await service.Delete(id, Ct);

        repository.Verify(r => r.DeleteAsync(id, Ct), Times.Once);
    }

    [Fact]
    public async Task AddExcludeAddresses_Should_AddAddressAndUpdate()
    {
        var repository = new Mock<IRulesRepository>();
        var id = Guid.NewGuid();
        repository.Setup(r => r.GetAsync(id, Ct)).ReturnsAsync(new ApplicationRule(id, Rule()));

        var service = new ManageRulesService(repository.Object);

        var result = await service.AddExcludeAddresses(id, ["added@example.com"], Ct);

        result.ExcludeAddresses.Should().BeEquivalentTo(["added@example.com"]);
        repository.Verify(r => r.UpdateAddressesAsync(id,
            It.Is<DomainRule>(rule => rule.ExcludeAddresses.Any(a => a.Value == "added@example.com")), Ct),
            Times.Once);
    }

    [Fact]
    public async Task RemoveExcludeAddresses_Should_RemoveAddressAndUpdate()
    {
        var repository = new Mock<IRulesRepository>();
        var id = Guid.NewGuid();
        repository.Setup(r => r.GetAsync(id, Ct))
            .ReturnsAsync(new ApplicationRule(id, Rule(exclude: ["present@example.com"])));

        var service = new ManageRulesService(repository.Object);

        var result = await service.RemoveExcludeAddresses(id, ["present@example.com"], Ct);

        result.ExcludeAddresses.Should().BeEmpty();
        repository.Verify(r => r.UpdateAddressesAsync(id,
            It.Is<DomainRule>(rule => rule.ExcludeAddresses.All(a => a.Value != "present@example.com")), Ct),
            Times.Once);
    }

    [Fact]
    public async Task AddIncludeAddresses_Should_AddAddressAndUpdate()
    {
        var repository = new Mock<IRulesRepository>();
        var id = Guid.NewGuid();
        repository.Setup(r => r.GetAsync(id, Ct)).ReturnsAsync(new ApplicationRule(id, Rule()));

        var service = new ManageRulesService(repository.Object);

        var result = await service.AddIncludeAddresses(id, ["added@example.com"], Ct);

        result.IncludeAddresses.Should().BeEquivalentTo(["added@example.com"]);
        repository.Verify(r => r.UpdateAddressesAsync(id,
            It.Is<DomainRule>(rule => rule.IncludeAddresses.Any(a => a.Value == "added@example.com")), Ct),
            Times.Once);
    }

    [Fact]
    public async Task RemoveIncludeAddresses_Should_RemoveAddressAndUpdate()
    {
        var repository = new Mock<IRulesRepository>();
        var id = Guid.NewGuid();
        repository.Setup(r => r.GetAsync(id, Ct))
            .ReturnsAsync(new ApplicationRule(id, Rule(include: ["present@example.com"])));

        var service = new ManageRulesService(repository.Object);

        var result = await service.RemoveIncludeAddresses(id, ["present@example.com"], Ct);

        result.IncludeAddresses.Should().BeEmpty();
        repository.Verify(r => r.UpdateAddressesAsync(id,
            It.Is<DomainRule>(rule => rule.IncludeAddresses.All(a => a.Value != "present@example.com")), Ct),
            Times.Once);
    }
}