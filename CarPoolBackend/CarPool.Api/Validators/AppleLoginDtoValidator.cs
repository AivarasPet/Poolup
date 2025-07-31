using FluentValidation;
using CarPool.Api.DTOs.User;

namespace CarPool.Api.Validators
{
    public class AppleLoginDtoValidator : AbstractValidator<AppleLoginDto>
    {
        public AppleLoginDtoValidator()
        {
            RuleFor(x => x.IdentityToken)
                .NotEmpty()
                .WithMessage("Apple identity token is required.")
                .MinimumLength(10)
                .WithMessage("Identity token appears to be invalid.");

            RuleFor(x => x.AuthorizationCode)
                .MaximumLength(500)
                .WithMessage("Authorization code cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.AuthorizationCode));

            RuleFor(x => x.User)
                .MaximumLength(1000)
                .WithMessage("User data cannot exceed 1000 characters.")
                .When(x => !string.IsNullOrEmpty(x.User));
        }
    }
}