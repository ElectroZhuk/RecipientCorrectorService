namespace Application.Dtos;

public record CorrectRecipientsDto
{
    public IReadOnlyCollection<string> To { get; set; } = [];
    public IReadOnlyCollection<string> Copy { get; set; } = [];
}