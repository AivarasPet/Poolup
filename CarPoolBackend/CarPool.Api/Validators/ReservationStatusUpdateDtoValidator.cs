using CarPool.Api.DTOs.TripReservation;
using Carpool.Domain.Enum;
using FluentValidation;

namespace CarPool.Api.Validators
{
    public class ReservationStatusUpdateDtoValidator : AbstractValidator<ReservationStatusUpdateDto>
    {
        public ReservationStatusUpdateDtoValidator()
        {
            RuleFor(x => x.Status)
                .Must(BeValidReservationStatus)
                .WithMessage("Invalid reservation status. Valid values are: Pending (1), Approved (2), Declined (3), Revoked (4), Expired (5)");
        }

        private bool BeValidReservationStatus(ReservationStatus status)
        {
            return System.Enum.IsDefined(typeof(ReservationStatus), status) && status != ReservationStatus.None;
        }
    }
}