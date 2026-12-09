using System.Net.Mail;

namespace Domain.ValueObjects;

public record EmailAddress
{
    public string Value { get; }

    public EmailAddress(string value)
    {
        if (!IsValid(value))
            throw new ArgumentException("Not a valid email address", nameof(value));

        Value = value;
    }
    
    private bool IsValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (!MailAddress.TryCreate(value, out var parsed))
            return false;

        return parsed.Address == value;
    }

    public EmailDomain Domain => new EmailDomain(Value.Split('@')[1]);
}