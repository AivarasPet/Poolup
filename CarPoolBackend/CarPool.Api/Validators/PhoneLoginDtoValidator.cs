using FluentValidation;
using Carpool.Application.DTOs;

namespace CarPool.Api.Validators
{
    public class PhoneLoginDtoValidator : AbstractValidator<PhoneLoginDto>
    {
        public PhoneLoginDtoValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .Matches(@"^\+?[1-9]\d{1,14}$")
                .WithMessage("Phone number must be a valid international format.");
        }
    }
}