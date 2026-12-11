using Api.Dtos;
using Application.Dtos;

namespace Api.Mapping;

public static class RecipientsMapper
{
    public static CorrectRecipientsDto ToApplication(this CorrectRecipientsRequest source)
    {
        return new()
        {
            To = (source.To ?? "").Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries),
            Copy = (source.Copy ?? "").Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
        };
    }

    public static CorrectRecipientsResponse ToResponse(this CorrectRecipientsDto dto, CorrectRecipientsRequest request)
    {
        return new()
        {
            From = request.From,
            To = string.Join("; ", dto.To) + ";",
            Copy = string.Join("; ", dto.Copy) + ";",
            BlindCopy = request.BlindCopy,
            Title = request.Title,
            Body = request.Body
        };
    }
}