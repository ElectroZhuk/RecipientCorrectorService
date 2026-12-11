using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests;

public class EmailDomainTests
{
    [Theory]
    [InlineData("example.com")]
    [InlineData("sub.example.com")]
    [InlineData("tbank.ru")]
    public void Constructor_Should_CreateInstanceWithProvidedDomain(string name)
    {
        var domain = new EmailDomain(name);

        domain.Name.Should().Be(name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("contains@at")]
    [InlineData("not a domain")]
    public void Constructor_Should_ThrowException_WhenDomainInvalid(string? name)
    {
        var act = () => new EmailDomain(name!);

        act.Should().Throw<InvalidEmailDomainException>()
            .Which.Domain.Should().Be(name);
    }

    [Fact]
    public void TwoDomainsWithSameName_Should_BeEqual()
    {
        var first = new EmailDomain("example.com");
        var second = new EmailDomain("example.com");

        first.Should().Be(second);
    }
}