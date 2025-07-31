using FluentValidation;
using CarPool.Api.DTOs.User;

namespace CarPool.Api.Validators
{
    public class UserInfoSaveDtoValidator : AbstractValidator<UserInfoSaveDto>
    {
        public UserInfoSaveDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("First name is required.")
                .MaximumLength(100)
                .WithMessage("First name cannot exceed 100 characters.")
                .Matches(@"^[a-zA-Z\s\-'\.]+$")
                .WithMessage("First name can only contain letters, spaces, hyphens, apostrophes, and periods.");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Last name is required.")
                .MaximumLength(100)
                .WithMessage("Last name cannot exceed 100 characters.")
                .Matches(@"^[a-zA-Z\s\-'\.]+$")
                .WithMessage("Last name can only contain letters, spaces, hyphens, apostrophes, and periods.");

            RuleFor(x => x.ProfileUrl)
                .Must(BeAValidUrl)
                .WithMessage("Profile URL must be a valid URL.")
                .When(x => !string.IsNullOrEmpty(x.ProfileUrl));

            RuleFor(x => x.BirthDate)
                .NotEmpty()
                .WithMessage("Birth date is required.")
                .LessThan(DateTime.Now.Date.AddYears(-13))
                .WithMessage("User must be at least 13 years old.")
                .GreaterThan(DateTime.Now.Date.AddYears(-120))
                .WithMessage("Birth date cannot be more than 120 years ago.");
        }

        private static bool BeAValidUrl(string? url)
        {
            if (string.IsNullOrEmpty(url))
                return true;

            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}