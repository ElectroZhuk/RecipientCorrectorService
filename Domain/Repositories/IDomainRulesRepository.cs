using Domain.Models;
using Domain.ValueObjects;

namespace Domain.Repositories;

public interface IDomainRulesRepository
{
    Task<IReadOnlyCollection<DomainRule>> GetRulesForDomainsAsync(IEnumerable<EmailDomain> domains,
        CancellationToken cancellationToken);
}