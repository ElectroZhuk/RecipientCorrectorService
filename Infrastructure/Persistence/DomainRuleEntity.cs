namespace Infrastructure.Persistence;

public class DomainRuleEntity
{
    public Guid Id { get; set; }
    public string Domain { get; set; } = "";
    public List<string> ExcludeAddresses { get; set; } = [];
    public List<string> IncludeAddresses { get; set; } = [];
}