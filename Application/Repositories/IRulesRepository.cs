using Application.Models;
using Domain.Models;
using Domain.ValueObjects;

namespace Application.Repositories;

public interface IRulesRepository
{
    Task<ApplicationRule> CreateAsync(DomainRule rule, CancellationToken ct);

    Task<ApplicationRule?> GetAsync(Guid id, CancellationToken ct);

    Task<ApplicationRule?> FindAsync(EmailDomain domain, CancellationToken ct);

    Task UpdateAddressesAsync(Guid id, DomainRule rule, CancellationToken ct);

    Task DeleteAsync(Guid id, CancellationToken ct);
}