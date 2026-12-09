using Domain.ValueObjects;

namespace Domain.Models;

public class DomainRule
{
    public EmailDomain EmailDomain { get; }
    public IReadOnlySet<EmailAddress> ExcludeAddresses { get; }
    public IReadOnlySet<EmailAddress> IncludeAddresses { get; }
    
    public DomainRule(EmailDomain domain,
        IReadOnlySet<EmailAddress> excludeAddresses,
        IReadOnlySet<EmailAddress> includeAddresses)
    {
        foreach (var address in excludeAddresses)
        {
            if (address.Domain != domain)
                throw new ArgumentException("Provided domain doesnt match with email domain", nameof(excludeAddresses));
        }
        
        foreach (var address in includeAddresses)
        {
            if (address.Domain != domain)
                throw new ArgumentException("Provided domain doesnt match with email domain", nameof(includeAddresses));
        }
        
        EmailDomain = domain;
        ExcludeAddresses = excludeAddresses;
        IncludeAddresses = includeAddresses;
    }
}