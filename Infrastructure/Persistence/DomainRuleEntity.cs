namespace Infrastructure.Persistence;

public class DomainRuleEntity
{
    public Guid Id { get; set; }
    public string Domain { get; set; } = "";
    public ICollection<DomainRuleAddressEntity> Addresses { get; set; } = [];
}