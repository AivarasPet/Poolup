using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    public class TripReservationDto
    {
        public int Id { get; set; }
        public int Seats { get; set; }
        public ReservationStatus Status { get; set; }
    }
}
