using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DomainRulesRepository(DomainRuleDbContext db) : IDomainRulesRepository
{
    public async Task<IReadOnlyCollection<DomainRule>> GetRulesForDomainsAsync(IEnumerable<EmailDomain> domains, CancellationToken cancellationToken)
    {
        var domainNames = domains.Select(d => d.Name).ToList();

        var foundRules = await db.DomainRules
            .Where(r => domainNames.Contains(r.Domain))
            .ToListAsync(cancellationToken);

        return foundRules.Select(r => new DomainRule(
            new EmailDomain(r.Domain),
            r.ExcludeAddresses.Select(a => new EmailAddress(a)).ToHashSet(),
            r.IncludeAddresses.Select(a => new EmailAddress(a)).ToHashSet())).ToList();
    }
}