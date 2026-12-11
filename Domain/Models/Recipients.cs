using Domain.ValueObjects;

namespace Domain.Models;

public class Recipients(IEnumerable<EmailAddress> to, IEnumerable<EmailAddress> copy)
{
    public IReadOnlyCollection<EmailAddress> To => _to;
    public IReadOnlyCollection<EmailAddress> Copy => _copy;
    public IReadOnlyCollection<EmailAddress> AllAddresses => _allAddresses;

    private HashSet<EmailAddress> _to = [.. to];
    private HashSet<EmailAddress> _copy = [.. copy];
    private HashSet<EmailAddress> _allAddresses = [.. to, .. copy];

    public Recipients ApplyRule(DomainRule rule)
    {
        if (rule.ExcludeAddresses.Overlaps(_allAddresses))
            return new(_to.Except(rule.IncludeAddresses), _copy.Except(rule.IncludeAddresses));
        
        return new(_to, _copy.Union(rule.IncludeAddresses));
    }
}