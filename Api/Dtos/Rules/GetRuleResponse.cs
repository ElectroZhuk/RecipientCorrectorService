namespace Api.Dtos.Rules;

public record GetRuleResponse(Guid Id, string Domain, IReadOnlyCollection<string> ExcludeAddresses, IReadOnlyCollection<string> IncludeAddresses);