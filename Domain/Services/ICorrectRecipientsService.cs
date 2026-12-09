using Domain.Models;
using Domain.ValueObjects;

namespace Domain.Services;

public interface ICorrectRecipientsService
{
    public Task<Recipients> Correct(Recipients recipients, CancellationToken cancellationToken);
}