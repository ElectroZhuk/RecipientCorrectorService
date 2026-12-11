using Application.Dtos;

namespace Application.Services.Recipients;

public interface ICorrectRecipientsService
{
    public Task<CorrectRecipientsDto> Correct(CorrectRecipientsDto recipients, CancellationToken cancellationToken);
}