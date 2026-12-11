using Api.Dtos.Rules;
using FluentValidation;

namespace Api.Validators;

public class CreateRuleRequestValidator : AbstractValidator<CreateRuleRequest>
{
    public CreateRuleRequestValidator()
    {
        RuleFor(r => r.Domain)
            .NotEmpty().WithMessage("Domain must be provided")
            .Matches(@"^[a-zA-Z0-9-]+(\.[a-zA-Z0-9-]+)+$").WithMessage("Domain has incorrect format")
            .Must(d => d.Length <= 255).WithMessage("Domain is too large");

        RuleFor(r => r)
            .Must(r => (r.ExcludeAddresses is not null && r.ExcludeAddresses.Count > 0) || (r.IncludeAddresses is not null && r.IncludeAddresses.Count > 0))
            .WithMessage("At least one list of email addresses must be provided");
    }
}