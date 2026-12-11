using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests;

public class EmailAddressTests
{
    [Theory]
    [InlineData("user@example.com")]
    [InlineData("user.name@example.com")]
    [InlineData("user+tag@sub.example.com")]
    public void Constructor_Should_CreateInstanceWithAddress_WhenAddressValid(string value)
    {
        var address = new EmailAddress(value);

        address.Value.Should().Be(value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("plainaddress")]
    [InlineData("user@")]
    [InlineData("@example.com")]
    public void Constructor_Should_ThrowException_WhenAddressInvalid(string? value)
    {
        var act = () => new EmailAddress(value!);

        act.Should().Throw<InvalidEmailAddressException>()
            .Which.Address.Should().Be(value);
    }

    [Theory]
    [InlineData("user@example.com", "example.com")]
    [InlineData("user@sub.example.com", "sub.example.com")]
    public void Domain_Should_ReturnPartOfEmailAddress(string email, string expectedDomain)
    {
        var address = new EmailAddress(email);

        address.Domain.Name.Should().Be(expectedDomain);
    }

    [Fact]
    public void TwoAddressesWithSameName_Should_BeEqual()
    {
        var first = new EmailAddress("user@example.com");
        var second = new EmailAddress("user@example.com");

        first.Should().Be(second);
    }
}