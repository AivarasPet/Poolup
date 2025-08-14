using FluentValidation;
using CarPool.Api.DTOs.Car;

namespace CarPool.Api.Validators
{
    public class CarUpdateDtoValidator : AbstractValidator<CarUpdateDto>
    {
        public CarUpdateDtoValidator()
        {
            RuleFor(x => x.Color)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Color must be a non-negative integer.");
        }
    }
}