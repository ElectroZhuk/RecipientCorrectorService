using Application.Dtos;
using Application.Models;
using Domain.Models;
using Domain.ValueObjects;

namespace Application.Mapping;

public static class RulesMapper
{
    public static DomainRule ToDomain(this CreateRuleDto source) =>
        new(
            new(source.Domain),
            source.ExcludeAddresses.Select(a => new EmailAddress(a)).ToHashSet(),
            source.IncludeAddresses.Select(a => new EmailAddress(a)).ToHashSet());
    
    public static DomainRule ToDomain(this GetRuleDto source) =>
        new(
            new(source.Domain),
            source.ExcludeAddresses.Select(a => new EmailAddress(a)).ToHashSet(),
            source.IncludeAddresses.Select(a => new EmailAddress(a)).ToHashSet());

    public static GetRuleDto ToGetResponse(this ApplicationRule source) =>
        new()
        {
            Id = source.Id,
            Domain = source.Rule.EmailDomain.Name,
            ExcludeAddresses = source.Rule.ExcludeAddresses.Select(a => a.Value).ToArray(),
            IncludeAddresses = source.Rule.IncludeAddresses.Select(a => a.Value).ToArray()
        };
    
    public static GetRuleDto ToGetResponse(this DomainRule source, Guid id) =>
        new()
        {
            Id = id,
            Domain = source.EmailDomain.Name,
            ExcludeAddresses = source.ExcludeAddresses.Select(a => a.Value).ToArray(),
            IncludeAddresses = source.IncludeAddresses.Select(a => a.Value).ToArray()
        };
}