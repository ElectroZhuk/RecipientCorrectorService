using Application.Dtos;
using Application.Exceptions;
using Application.Mapping;
using Application.Repositories;
using Domain.Models;
using Domain.ValueObjects;

namespace Application.Services.Rules;

public class ManageRulesService(IRulesRepository rules) : IManageRulesService
{
    public async Task<GetRuleDto> Create(CreateRuleDto request, CancellationToken ct)
    {
        var rule = request.ToDomain();
        var foundRule = await rules.FindAsync(new EmailDomain(request.Domain), ct);
        
        if (foundRule is not null)
            throw new RuleAlreadyExistException(foundRule.Rule.EmailDomain.Name);
        
        var createdRule = await rules.CreateAsync(rule, ct);

        return createdRule.ToGetResponse();
    }

    public async Task<GetRuleDto> Get(Guid id, CancellationToken ct)
    {
        var foundRule = await rules.GetAsync(id, ct);
        var result = foundRule?.ToGetResponse();

        if (result is null)
            throw new RuleNotFoundByIdException(id);

        return result;
    }

    public async Task<GetRuleDto> Find(string domainName, CancellationToken ct)
    {
        var domain = new EmailDomain(domainName);
        var foundRule = await rules.FindAsync(domain, ct);
        var result = foundRule?.ToGetResponse();

        if (result is null)
            throw new RuleNotFoundByDomainException(domainName);

        return result;
    }

    public async Task Delete(Guid id, CancellationToken ct)
    {
        await rules.DeleteAsync(id, ct);
    }

    public async Task<GetRuleDto> AddExcludeAddresses(Guid ruleId, IEnumerable<string> addresses, CancellationToken ct)
    {
        var domainRule = await GetDomainRule(ruleId, ct);
        domainRule = domainRule.WithExclude(addresses.Select(a => new EmailAddress(a)).ToArray());
        await rules.UpdateAddressesAsync(ruleId, domainRule, ct);

        return domainRule.ToGetResponse(ruleId);
    }

    public async Task<GetRuleDto> RemoveExcludeAddresses(Guid ruleId, IEnumerable<string> addresses, CancellationToken ct)
    {
        var domainRule = await GetDomainRule(ruleId, ct);
        domainRule = domainRule.WithoutExclude(addresses.Select(a => new EmailAddress(a)).ToArray());
        await rules.UpdateAddressesAsync(ruleId, domainRule, ct);

        return domainRule.ToGetResponse(ruleId);
    }
    
    public async Task<GetRuleDto> AddIncludeAddresses(Guid ruleId, IEnumerable<string> addresses, CancellationToken ct)
    {
        var domainRule = await GetDomainRule(ruleId, ct);
        domainRule = domainRule.WithInclude(addresses.Select(a => new EmailAddress(a)).ToArray());
        await rules.UpdateAddressesAsync(ruleId, domainRule, ct);

        return domainRule.ToGetResponse(ruleId);
    }

    public async Task<GetRuleDto> RemoveIncludeAddresses(Guid ruleId, IEnumerable<string> addresses, CancellationToken ct)
    {
        var domainRule = await GetDomainRule(ruleId, ct);
        domainRule = domainRule.WithoutInclude(addresses.Select(a => new EmailAddress(a)).ToArray());
        await rules.UpdateAddressesAsync(ruleId, domainRule, ct);

        return domainRule.ToGetResponse(ruleId);
    }

    private async Task<DomainRule> GetDomainRule(Guid id, CancellationToken ct)
    {
        var foundRule = await Get(id, ct);
        if (foundRule is null)
            throw new RuleNotFoundByIdException(id);

        return foundRule.ToDomain();
    }
}