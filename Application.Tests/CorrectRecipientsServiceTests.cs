using Application.Dtos;
using Application.Services.Recipients;
using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Application.Tests;

public class CorrectRecipientsServiceTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static DomainRule Rule(EmailDomain domain, IEnumerable<EmailAddress> exclude, IEnumerable<EmailAddress> include) =>
        new(domain, exclude.ToHashSet(), include.ToHashSet());

    private static EmailAddress Address(string value) => new(value);

    [Fact]
    public async Task Correct_Should_AddIncludeAddressesToCopy_WhenNoExcludeMatches()
    {
        var repository = new Mock<IDomainRulesRepository>();
        var tbank = new EmailDomain("tbank.ru");
        var rule = Rule(tbank, [Address("i.ivanov@tbank.ru")], [Address("t.tbankovich@tbank.ru")]);
        repository
            .Setup(r => r.GetRulesForDomainsAsync(It.IsAny<IEnumerable<EmailDomain>>(), Ct))
            .ReturnsAsync([rule]);

        var service = new CorrectRecipientsService(repository.Object);
        var request = new CorrectRecipientsDto { To = ["x@tbank.ru"], Copy = [] };

        var result = await service.Correct(request, Ct);

        result.To.Should().BeEquivalentTo(["x@tbank.ru"]);
        result.Copy.Should().BeEquivalentTo(["t.tbankovich@tbank.ru"]);
    }

    [Fact]
    public async Task Correct_Should_RemoveIncludeAddresses_WhenExcludeMatches()
    {
        var repository = new Mock<IDomainRulesRepository>();
        var tbank = new EmailDomain("tbank.ru");
        var rule = Rule(tbank, [Address("i.ivanov@tbank.ru")], [Address("t.tbankovich@tbank.ru")]);
        repository
            .Setup(r => r.GetRulesForDomainsAsync(It.IsAny<IEnumerable<EmailDomain>>(), Ct))
            .ReturnsAsync([rule]);

        var service = new CorrectRecipientsService(repository.Object);
        var request = new CorrectRecipientsDto { To = ["i.ivanov@tbank.ru"], Copy = ["t.tbankovich@tbank.ru"] };

        var result = await service.Correct(request, Ct);

        result.To.Should().BeEquivalentTo(["i.ivanov@tbank.ru"]);
        result.Copy.Should().BeEmpty();
    }

    [Fact]
    public async Task Correct_Should_PassDistinctPresentDomainsToRepository()
    {
        var repository = new Mock<IDomainRulesRepository>();
        IEnumerable<EmailDomain>? capturedDomains = null;
        repository
            .Setup(r => r.GetRulesForDomainsAsync(It.IsAny<IEnumerable<EmailDomain>>(), Ct))
            .Callback<IEnumerable<EmailDomain>, CancellationToken>((domains, _) => capturedDomains = domains)
            .ReturnsAsync([]);

        var service = new CorrectRecipientsService(repository.Object);
        var request = new CorrectRecipientsDto
        {
            To = ["a@tbank.ru"],
            Copy = ["b@tbank.ru", "c@alfa.com"]
        };

        await service.Correct(request, Ct);

        capturedDomains.Should().NotBeNull();
        capturedDomains!.Select(d => d.Name).Should().BeEquivalentTo("tbank.ru", "alfa.com");
    }

    [Fact]
    public async Task Correct_Should_ApplyMultipleRulesInOrder()
    {
        var repository = new Mock<IDomainRulesRepository>();
        var tbank = new EmailDomain("tbank.ru");
        var first = Rule(tbank, [], [Address("first@tbank.ru")]);
        var second = Rule(tbank, [Address("second@tbank.ru")], [Address("second-to-remove@tbank.ru")]);
        repository
            .Setup(r => r.GetRulesForDomainsAsync(It.IsAny<IEnumerable<EmailDomain>>(), Ct))
            .ReturnsAsync([first, second]);

        var service = new CorrectRecipientsService(repository.Object);
        var request = new CorrectRecipientsDto
        {
            To = ["second@tbank.ru"],
            Copy = ["first@tbank.ru", "second-to-remove@tbank.ru"]
        };

        var result = await service.Correct(request, Ct);

        result.To.Should().BeEquivalentTo(["second@tbank.ru"]);
        result.Copy.Should().BeEquivalentTo(["first@tbank.ru"]);
    }
}