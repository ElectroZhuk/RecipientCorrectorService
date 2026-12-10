using Domain.ValueObjects;

namespace Domain.Models;

public class Recipients
{
    public IReadOnlyCollection<EmailAddress> To => _to;
    public IReadOnlyCollection<EmailAddress> Copy => _copy;
    public IReadOnlyCollection<EmailAddress> AllAddresses => _allAddresses;

    private HashSet<EmailAddress> _to;
    private HashSet<EmailAddress> _copy;
    private HashSet<EmailAddress> _allAddresses;

    public Recipients(IEnumerable<EmailAddress> to, IEnumerable<EmailAddress> copy)
    {
        _to = [.. to];
        _copy = [.. copy];
        _allAddresses = [.. to, .. copy];
    }

    public Recipients ApplyRule(DomainRule rule)
    {
        if (rule.ExcludeAddresses.Overlaps(_allAddresses))
        {
            return new(_to.Except(rule.IncludeAddresses), _copy.Except(rule.IncludeAddresses));
        }
        else
        {
            return new(_to, _copy.Union(rule.IncludeAddresses));
        }
    }
}