using FluentValidation;
using CarPool.Api.DTOs.User;

namespace CarPool.Api.Validators
{
    public class FacebookLoginDtoValidator : AbstractValidator<FacebookLoginDto>
    {
        public FacebookLoginDtoValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty()
                .WithMessage("Facebook token is required.")
                .MinimumLength(10)
                .WithMessage("Token appears to be invalid.");
        }
    }
}