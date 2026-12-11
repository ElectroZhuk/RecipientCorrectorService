namespace Application.Dtos;

public class GetRuleDto
{
    public Guid Id { get; set; }
    public string Domain { get; set; } = "";
    public IReadOnlyCollection<string> ExcludeAddresses { get; set; } = [];
    public IReadOnlyCollection<string> IncludeAddresses { get; set; } = [];
}