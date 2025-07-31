using FluentValidation;
using CarPool.Api.DTOs.TripReservation;

namespace CarPool.Api.Validators
{
    public class TripReservationSaveDtoValidator : AbstractValidator<TripReservationSaveDto>
    {
        public TripReservationSaveDtoValidator()
        {
            RuleFor(x => x.TripId)
                .GreaterThan(0)
                .WithMessage("Trip ID must be greater than 0.");

            RuleFor(x => x.Seats)
                .InclusiveBetween(1, 4)
                .WithMessage("Number of seats must be between 1 and 4.");

            RuleFor(x => x.Message)
                .MaximumLength(500)
                .WithMessage("Message cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Message));

            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0)
                .WithMessage("ID cannot be negative.");
        }
    }
}