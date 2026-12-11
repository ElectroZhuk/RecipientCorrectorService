namespace Application.Exceptions;

public class RuleAlreadyExistException(string domain) : ApplicationException("Rule is already exist")
{
    public string Domain { get; } = domain;
}