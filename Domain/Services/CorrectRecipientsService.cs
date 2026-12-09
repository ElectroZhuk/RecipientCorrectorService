using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;

namespace Domain.Services;

public class CorrectRecipientsService(IDomainRulesRepository domainRulesRepository) : ICorrectRecipientsService
{
    public async Task<Recipients> Correct(Recipients recipients, CancellationToken cancellationToken)
    {
        var allAddresses = recipients.To.Concat(recipients.Copy).ToList();
        var presentDomains = allAddresses.Select(e => e.Domain).Distinct().ToList();

        var rules = await domainRulesRepository.GetRulesForDomainsAsync(presentDomains, cancellationToken);

        var to = recipients.To.ToHashSet();
        var copy = recipients.Copy.ToHashSet();

        var allAddressesSet = allAddresses.ToHashSet();
        foreach (var rule in rules)
        {
            if (rule.ExcludeAddresses.Overlaps(allAddressesSet))
            {
                to.ExceptWith(rule.IncludeAddresses);
                copy.ExceptWith(rule.IncludeAddresses);
            }
            else
            {
                copy.UnionWith(rule.IncludeAddresses);
            }
        }

        return new Recipients(to, copy);
    }
}