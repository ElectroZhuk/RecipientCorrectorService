namespace Infrastructure.Persistence;

public enum AddressKind
{
    Exclude,
    Include
}

public class DomainRuleAddressEntity
{
    public Guid Id { get; set; }
    public Guid DomainRuleId { get; set; }
    public DomainRuleEntity DomainRule { get; set; } = null!;
    public string Address { get; set; } = "";
    public AddressKind Kind { get; set; }
}