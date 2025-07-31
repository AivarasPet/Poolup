using FluentValidation;
using CarPool.Api.DTOs.Trip;

namespace CarPool.Api.Validators
{
    public class TripSaveDtoValidator : AbstractValidator<TripSaveDto>
    {
        public TripSaveDtoValidator()
        {
            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Description cannot exceed 500 characters.");

            RuleFor(x => x.DepartureDate)
                .GreaterThan(DateTime.Now)
                .WithMessage("Departure date must be in the future.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Price must be non-negative.");

            RuleFor(x => x.CarId)
                .GreaterThan(0)
                .WithMessage("CarId must be greater than 0.");

            RuleFor(x => x.TotalSeats)
                .InclusiveBetween(1, 7)
                .WithMessage("Total seats must be between 1 and 7.");

            RuleFor(x => x.AmenityValueIds)
                .NotNull()
                .WithMessage("Amenity values list is required.")
                .NotEmpty()
                .WithMessage("At least one amenity value must be specified.")
                .Must(x => x.All(id => id > 0))
                .WithMessage("All amenity value IDs must be greater than 0.");

            RuleFor(x => x.Locations)
                .NotNull()
                .WithMessage("Locations list is required.")
                .Must(x => x != null && x.Count >= 2)
                .WithMessage("At least two locations (origin and destination) must be specified.")
                .Must(x => x.All(id => id > 0))
                .WithMessage("All location IDs must be greater than 0.");
        }
    }
}