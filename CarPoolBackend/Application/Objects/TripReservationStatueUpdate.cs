using Carpool.Domain.Enum;

namespace Carpool.Application.Objects
{
    public class TripReservationStatueUpdate
    {
        public int TripReservationId { get; set; }
        public ReservationStatus ReservationStatus { get; set; }
    }
}
