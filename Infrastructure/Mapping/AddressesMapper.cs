using Domain.ValueObjects;
using Infrastructure.Persistence;

namespace Infrastructure.Mapping;

public static class AddressesMapper
{
    public static IReadOnlyCollection<DomainRuleAddressEntity> ToExcludeEntity(this IEnumerable<EmailAddress> addresses, DomainRuleEntity rule) =>
        addresses.Select(a => new DomainRuleAddressEntity
        {
            Id = Guid.NewGuid(),
            DomainRuleId = rule.Id,
            DomainRule = rule,
            Address = a.Value,
            Kind = AddressKind.Exclude
        }).ToArray();

    public static IReadOnlyCollection<DomainRuleAddressEntity> ToIncludeEntity(this IEnumerable<EmailAddress> addresses, DomainRuleEntity rule) =>
        addresses.Select(a => new DomainRuleAddressEntity
        {
            Id = Guid.NewGuid(),
            DomainRuleId = rule.Id,
            DomainRule = rule,
            Address = a.Value,
            Kind = AddressKind.Include
        }).ToArray();
}