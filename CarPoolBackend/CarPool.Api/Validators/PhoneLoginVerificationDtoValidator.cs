using FluentValidation;
using Carpool.Application.DTOs;

namespace CarPool.Api.Validators
{
    public class PhoneLoginVerificationDtoValidator : AbstractValidator<PhoneLoginVerificationDto>
    {
        public PhoneLoginVerificationDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Verification code is required.")
                .Length(4, 8)
                .WithMessage("Verification code must be between 4 and 8 characters.")
                .Matches(@"^\d+$")
                .WithMessage("Verification code must contain only digits.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .Matches(@"^\+?[1-9]\d{1,14}$")
                .WithMessage("Phone number must be a valid international format.");
        }
    }
}