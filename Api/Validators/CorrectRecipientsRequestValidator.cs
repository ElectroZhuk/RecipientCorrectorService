using Api.Dtos;
using FluentValidation;

namespace Api.Validators;

public class CorrectRecipientsRequestValidator : AbstractValidator<CorrectRecipientsRequest>
{
    public CorrectRecipientsRequestValidator()
    {
        RuleFor(r => r)
            .Must(r => !string.IsNullOrWhiteSpace(r.To) || !string.IsNullOrWhiteSpace(r.Copy))
            .WithMessage("At least one field of 'To' and 'Copy' must be provided");
    }
}