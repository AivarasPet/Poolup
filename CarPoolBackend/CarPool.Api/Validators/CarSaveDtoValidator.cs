using FluentValidation;
using CarPool.Api.DTOs.Car;

namespace CarPool.Api.Validators
{
    public class CarSaveDtoValidator : AbstractValidator<CarSaveDto>
    {
        public CarSaveDtoValidator()
        {
            RuleFor(x => x.LicenseNumber)
                .NotEmpty()
                .WithMessage("License number is required.")
                .MinimumLength(2)
                .WithMessage("License number must be at least 2 characters.")
                .MaximumLength(20)
                .WithMessage("License number cannot exceed 20 characters.")
                .Matches(@"^[A-Za-z0-9\-\s]+$")
                .WithMessage("License number can only contain letters, numbers, hyphens, and spaces.");

            RuleFor(x => x.Maker)
                .NotEmpty()
                .WithMessage("Car maker is required.")
                .MinimumLength(1)
                .WithMessage("Car maker must be at least 1 character.")
                .MaximumLength(50)
                .WithMessage("Car maker cannot exceed 50 characters.");

            RuleFor(x => x.Model)
                .NotEmpty()
                .WithMessage("Car model is required.")
                .MinimumLength(1)
                .WithMessage("Car model must be at least 1 character.")
                .MaximumLength(50)
                .WithMessage("Car model cannot exceed 50 characters.");

            RuleFor(x => x.Year)
                .GreaterThanOrEqualTo(1900)
                .WithMessage("Year must be 1900 or later.")
                .LessThanOrEqualTo(DateTime.Now.Year + 1)
                .WithMessage($"Year cannot be later than {DateTime.Now.Year + 1}.");

            RuleFor(x => x.Color)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Color must be a non-negative integer.");
        }
    }
}