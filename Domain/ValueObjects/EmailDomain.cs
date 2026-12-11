using Domain.Exceptions;

namespace Domain.ValueObjects;

public record EmailDomain
{
    public string Name { get; }
    
    public EmailDomain(string name)
    {
        if (!IsValid(name))
            throw new InvalidEmailDomainException(name);
        
        Name = name;
    }
    
    private bool IsValid(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        if (name.Contains('@'))
            return false;

        return Uri.CheckHostName(name) != UriHostNameType.Unknown;
    }
}