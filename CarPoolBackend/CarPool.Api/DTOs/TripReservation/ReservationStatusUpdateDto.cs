using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    public class ReservationStatusUpdateDto
    {
        public int Id { get; set; }
        public ReservationStatus Status { get; set; }
    }
}
