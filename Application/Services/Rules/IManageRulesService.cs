using Application.Dtos;

namespace Application.Services.Rules;

public interface IManageRulesService
{
    Task<GetRuleDto> Create(CreateRuleDto request, CancellationToken ct);

    Task<GetRuleDto?> Get(Guid id, CancellationToken ct);

    Task<GetRuleDto?> Find(string domainName, CancellationToken ct);

    Task Delete(Guid id, CancellationToken ct);

    Task<GetRuleDto> AddExcludeAddresses(Guid ruleId, IEnumerable<string> addresses, CancellationToken ct);

    Task<GetRuleDto> RemoveExcludeAddresses(Guid ruleId, IEnumerable<string> addresses, CancellationToken ct);
    
    Task<GetRuleDto> AddIncludeAddresses(Guid ruleId, IEnumerable<string> addresses, CancellationToken ct);

    Task<GetRuleDto> RemoveIncludeAddresses(Guid ruleId, IEnumerable<string> addresses, CancellationToken ct);
}