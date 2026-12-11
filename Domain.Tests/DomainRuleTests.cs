using Domain.Exceptions;
using Domain.Models;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests;

public class DomainRuleTests
{
    private static EmailDomain Domain(string name = "example.com") => new(name);

    private static EmailAddress Address(string value = "user@example.com") => new(value);

    private static HashSet<EmailAddress> EmptySet() => new();

    [Fact]
    public void Constructor_Should_SetDomainAndAddresses()
    {
        var exclude = new HashSet<EmailAddress> { Address("excluded@example.com") };
        var include = new HashSet<EmailAddress> { Address("included@example.com") };

        var rule = new DomainRule(Domain(), exclude, include);

        rule.EmailDomain.Should().Be(Domain());
        rule.ExcludeAddresses.Should().BeEquivalentTo(exclude);
        rule.IncludeAddresses.Should().BeEquivalentTo(include);
    }

    [Fact]
    public void Constructor_Should_ThrowException_WhenExcludeDomainMismatches()
    {
        var exclude = new HashSet<EmailAddress> { Address("user@other.com") };

        var act = () => new DomainRule(Domain("another.com"), exclude, EmptySet());

        act.Should().Throw<RuleDomainMismatch>()
            .Which.RuleDomain.Should().Be("another.com");
    }

    [Fact]
    public void Constructor_Should_ThrowException_WhenIncludeDomainMismatches()
    {
        var include = new HashSet<EmailAddress> { Address("user@other.com") };

        var act = () => new DomainRule(Domain("another.com"), EmptySet(), include);

        act.Should().Throw<RuleDomainMismatch>()
            .Which.RuleDomain.Should().Be("another.com");
    }

    [Fact]
    public void WithExclude_Should_AddAddressesAndReturnNewInstance()
    {
        var rule = new DomainRule(Domain(), EmptySet(), EmptySet());
        var newAddress = Address("added@example.com");

        var updated = rule.WithExclude([newAddress]);

        updated.ExcludeAddresses.Should().Contain(newAddress);
        rule.ExcludeAddresses.Should().NotContain(newAddress);
    }

    [Fact]
    public void WithoutExclude_Should_RemoveAddressesAndReturnNewInstance()
    {
        var existing = Address("present@example.com");
        var rule = new DomainRule(Domain(), new HashSet<EmailAddress> { existing }, EmptySet());

        var updated = rule.WithoutExclude([existing]);

        updated.ExcludeAddresses.Should().NotContain(existing);
        rule.ExcludeAddresses.Should().Contain(existing);
    }

    [Fact]
    public void WithInclude_Should_AddAddressesAndReturnNewInstance()
    {
        var rule = new DomainRule(Domain(), EmptySet(), EmptySet());
        var newAddress = Address("added@example.com");

        var updated = rule.WithInclude([newAddress]);

        updated.IncludeAddresses.Should().Contain(newAddress);
        rule.IncludeAddresses.Should().NotContain(newAddress);
    }

    [Fact]
    public void WithoutInclude_Should_RemoveAddressesAndReturnNewInstance()
    {
        var existing = Address("present@example.com");
        var rule = new DomainRule(Domain(), EmptySet(), new HashSet<EmailAddress> { existing });

        var updated = rule.WithoutInclude([existing]);

        updated.IncludeAddresses.Should().NotContain(existing);
        rule.IncludeAddresses.Should().Contain(existing);
    }
}