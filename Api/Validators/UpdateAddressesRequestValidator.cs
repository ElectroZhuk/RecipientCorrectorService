using Api.Dtos.Rules;
using FluentValidation;

namespace Api.Validators;

public class UpdateAddressesRequestValidator : AbstractValidator<UpdateAddressesRequest>
{
    public UpdateAddressesRequestValidator()
    {
        RuleFor(r => r.Addresses)
            .Must(r => r is not null && r.Any()).WithMessage("Addresses for update not provided");
    }
}