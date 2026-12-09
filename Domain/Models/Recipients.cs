using Domain.ValueObjects;

namespace Domain.Models;

public class Recipients
{
    public IReadOnlyCollection<EmailAddress> To { get; }
    public IReadOnlyCollection<EmailAddress> Copy { get; }

    public Recipients(IReadOnlyCollection<EmailAddress> to, IReadOnlyCollection<EmailAddress> copy)
    {
        To = to;
        Copy = copy;
    }
}