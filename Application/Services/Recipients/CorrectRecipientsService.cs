using Application.Dtos;
using Application.Mapping;
using Domain.Repositories;

namespace Application.Services.Recipients;

public class CorrectRecipientsService(IDomainRulesRepository domainRulesRepository) : ICorrectRecipientsService
{
    public async Task<CorrectRecipientsDto> Correct(CorrectRecipientsDto request, CancellationToken cancellationToken)
    {
        var recipients = request.ToDomain();
        var presentDomains = recipients.AllAddresses.Select(e => e.Domain).Distinct().ToList();
        var rules = await domainRulesRepository.GetRulesForDomainsAsync(presentDomains, cancellationToken);

        foreach (var rule in rules)
        {
            recipients = recipients.ApplyRule(rule);
        }

        return recipients.ToResponse();
    }
}