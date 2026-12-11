namespace Application.Exceptions;

public class RuleNotFoundByDomainException(string domain) : ApplicationException("Rule not found")
{
    public string Domain { get; } = domain;
}