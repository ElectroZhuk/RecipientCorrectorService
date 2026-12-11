using System.Runtime.CompilerServices;
using Application.Models;
using Domain.Models;
using Domain.ValueObjects;
using Infrastructure.Persistence;

namespace Infrastructure.Mapping;

public static class RulesMapper
{
    public static DomainRuleEntity ToEntity(this DomainRule rule)
    {
        var ruleEntity = new DomainRuleEntity()
        {
            Id = Guid.NewGuid(),
            Domain = rule.EmailDomain.Name
        };

        ruleEntity.Addresses =
        [
            .. rule.ExcludeAddresses.ToExcludeEntity(ruleEntity),
            .. rule.IncludeAddresses.ToIncludeEntity(ruleEntity)
        ];

        return ruleEntity;
    }

    public static ApplicationRule ToApplication(this DomainRuleEntity entity) => 
        new (entity.Id, entity.ToDomain());

    public static DomainRule ToDomain(this DomainRuleEntity entity) => 
        new(
            new EmailDomain(entity.Domain),
            entity.Addresses.Where(a => a.Kind == AddressKind.Exclude).Select(a => new EmailAddress(a.Address)).ToHashSet(),
            entity.Addresses.Where(a => a.Kind == AddressKind.Include).Select(a => new EmailAddress(a.Address)).ToHashSet());
}