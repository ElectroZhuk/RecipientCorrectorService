using Application.Exceptions;
using Application.Models;
using Application.Repositories;
using Domain.Models;
using Domain.Repositories;
using Domain.ValueObjects;
using Infrastructure.Mapping;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DomainRulesRepository(DomainRuleDbContext db) : IDomainRulesRepository, IRulesRepository
{
    public async Task<IReadOnlyCollection<DomainRule>> GetRulesForDomainsAsync(IEnumerable<EmailDomain> domains, CancellationToken cancellationToken)
    {
        var domainNames = domains.Select(d => d.Name).ToList();

        var foundRules = await db.DomainRules
            .Where(r => domainNames.Contains(r.Domain))
            .Include(r => r.Addresses)
            .AsNoTrackingWithIdentityResolution()
            .ToListAsync(cancellationToken);

        return foundRules.Select(r => r.ToDomain()).ToList();
    }

    public async Task<ApplicationRule> CreateAsync(DomainRule rule, CancellationToken ct)
    {
        var foundRule = await FindAsync(rule.EmailDomain, ct);

        if (foundRule is not null)
            throw new RuleNotFoundByDomainException(rule.EmailDomain.Name);

        var createdRule = rule.ToEntity();
        await db.DomainRules.AddAsync(createdRule, ct);
        await db.SaveChangesAsync(ct);

        return createdRule.ToApplication();
    }

    public async Task<ApplicationRule?> GetAsync(Guid id, CancellationToken ct)
    {
        var foundRule = await db.DomainRules
            .Include(r => r.Addresses)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        return foundRule?.ToApplication();
    }

    public async Task<ApplicationRule?> FindAsync(EmailDomain domain, CancellationToken ct)
    {
        var foundRule = await db.DomainRules
            .Include(r => r.Addresses)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Domain == domain.Name, ct);

        return foundRule?.ToApplication();
    }

    public async Task UpdateAddressesAsync(Guid id, DomainRule rule, CancellationToken ct)
    {
        var foundRule = await db.DomainRules
            .Include(r => r.Addresses)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (foundRule is null)
            throw new RuleNotFoundByIdException(id);

        foundRule.Addresses.Clear();

        db.DomainRuleAddresses.AddRange(
            rule.ExcludeAddresses
                .Select(a => new DomainRuleAddressEntity
                {
                    Id = Guid.NewGuid(),
                    DomainRuleId = foundRule.Id,
                    Address = a.Value,
                    Kind = AddressKind.Exclude
                })
                .Concat(rule.IncludeAddresses.Select(a => new DomainRuleAddressEntity
                {
                    Id = Guid.NewGuid(),
                    DomainRuleId = foundRule.Id,
                    Address = a.Value,
                    Kind = AddressKind.Include
                })));

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var foundRule = await db.DomainRules.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, ct);

        if (foundRule is null)
            throw new RuleNotFoundByIdException(id);

        db.DomainRules.Remove(foundRule);
        await db.SaveChangesAsync(ct);
    }
}