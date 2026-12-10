using Application.Dtos;
using Domain.Models;
using Domain.ValueObjects;

namespace Application.Mapping;

public static class RecipientsMapper
{
    public static Recipients ToDomain(this CorrectRecipientsDto dto) =>
        new(
            dto.To.Select(a => new EmailAddress(a)).ToArray(),
            dto.Copy.Select(a => new EmailAddress(a)).ToArray());

    public static CorrectRecipientsDto ToResponse(this Recipients recipients) =>
        new()
        {
            To = [.. recipients.To.Select(e => e.Value)],
            Copy = [.. recipients.Copy.Select(e => e.Value)]
        };
}