namespace Domain.Exceptions;

public class InvalidEmailDomainException(string domain) : DomainException("Email domain is not valid")
{
    public string Domain { get; } = domain;
}