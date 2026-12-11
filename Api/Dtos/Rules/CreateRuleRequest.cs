namespace Api.Dtos.Rules;

public record CreateRuleRequest(string Domain, IReadOnlyCollection<string>? ExcludeAddresses, IReadOnlyCollection<string>? IncludeAddresses);