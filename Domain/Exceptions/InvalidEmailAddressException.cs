namespace Domain.Exceptions;

public class InvalidEmailAddressException(string address) : DomainException($"Email address is not valid")
{
    public string Address { get; } = address;
}