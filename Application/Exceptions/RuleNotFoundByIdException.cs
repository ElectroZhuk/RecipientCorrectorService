namespace Application.Exceptions;

public class RuleNotFoundByIdException(Guid id) : ApplicationException("Rule not found")
{
    public Guid Id { get; } = id;
}