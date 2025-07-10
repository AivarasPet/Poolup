using Carpool.Domain.Dto.Trips;
using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    public class MostRecentValidReservationDto
    {
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public List<TripLocationDto> Locations { get; set; } = new();
        public int TripId { get; set; }
        public int Seats { get; set; }
        public ReservationStatus Status { get; set; }
    }
}