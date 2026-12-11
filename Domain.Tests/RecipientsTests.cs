using Domain.Models;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests;

public class RecipientsTests
{
    private static EmailAddress Address(string value) => new(value);

    private static EmailDomain Domain(string name = "example.com") => new(name);

    private static DomainRule RuleWith(EmailDomain domain, IEnumerable<EmailAddress> exclude, IEnumerable<EmailAddress> include) =>
        new(domain, exclude.ToHashSet(), include.ToHashSet());

    [Fact]
    public void AllAddresses_Should_BeEqualToProvidedAddresses()
    {
        var recipients = new Recipients([Address("to@example.com")], [Address("copy@example.com")]);

        recipients.AllAddresses.Should().BeEquivalentTo([
            Address("to@example.com"),
            Address("copy@example.com")
        ]);
    }

    [Fact]
    public void DuplicatedAddresses_Should_BeDeduplicated()
    {
        var recipients = new Recipients([Address("dup@example.com"), Address("dup@example.com")], [Address("dup@example.com")]);

        recipients.AllAddresses.Should().HaveCount(1);
    }

    [Fact]
    public void ApplyRule_Should_AddsIncludeAddressesToCopy_WhenExcludeAddressesNotMatches()
    {
        var rule = RuleWith(Domain(), [Address("excluded@example.com")], [Address("included@example.com")]);
        var recipients = new Recipients([Address("to@example.com")], []);

        var result = recipients.ApplyRule(rule);

        result.To.Should().BeEquivalentTo([Address("to@example.com")]);
        result.Copy.Should().BeEquivalentTo([Address("included@example.com")]);
    }

    [Fact]
    public void ApplyRule_Should_RemoveIncludeAddresses_WhenExcludeAddressesMatches()
    {
        var rule = RuleWith(Domain(), [Address("excluded@example.com")], [Address("included@example.com")]);
        var recipients = new Recipients([Address("excluded@example.com")], [Address("included@example.com")]);

        var result = recipients.ApplyRule(rule);

        result.To.Should().BeEquivalentTo([Address("excluded@example.com")]);
        result.Copy.Should().BeEmpty();
    }

    [Fact]
    public void ApplyRule_Should_ReturnNewInstanceWithoutEditingCurrent()
    {
        var rule = RuleWith(Domain(), [], [Address("included@example.com")]);
        var recipients = new Recipients([Address("to@example.com")], []);

        var result = recipients.ApplyRule(rule);

        result.Should().NotBeSameAs(recipients);
        recipients.Copy.Should().BeEmpty();
    }

    [Fact]
    public void ApplyRule_Should_ApplyMultipleRulesForDifferentDomainsIndependently()
    {
        var tbankRule = RuleWith(
            new EmailDomain("tbank.ru"),
            [Address("i.ivanov@tbank.ru")],
            [Address("t.tbankovich@tbank.ru")]);
        var alfaRule = RuleWith(
            new EmailDomain("alfa.com"),
            [Address("s.sergeev@alfa.com")],
            [Address("v.vladislavovich@alfa.com")]);
        var recipients = new Recipients([Address("x@tbank.ru")], [Address("y@alfa.com")]);

        var result = recipients.ApplyRule(tbankRule).ApplyRule(alfaRule);

        result.To.Should().BeEquivalentTo([Address("x@tbank.ru")]);
        result.Copy.Should().BeEquivalentTo([
            Address("y@alfa.com"),
            Address("t.tbankovich@tbank.ru"),
            Address("v.vladislavovich@alfa.com")
        ]);
    }
}