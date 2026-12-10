using Application.Dtos;
using Domain.Models;

namespace Application.Services;

public interface ICorrectRecipientsService
{
    public Task<CorrectRecipientsDto> Correct(CorrectRecipientsDto recipients, CancellationToken cancellationToken);
}