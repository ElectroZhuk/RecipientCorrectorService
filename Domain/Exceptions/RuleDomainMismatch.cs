namespace Domain.Exceptions;

public class RuleDomainMismatch(string ruleDomain, string emailDomain) : DomainException("Rule's domain does`t match email's domain")
{
    public string RuleDomain { get; } = ruleDomain;
    public string EmailDomain { get; } = emailDomain;
}