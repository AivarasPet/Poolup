using Carpool.Application.DTOs.Trips;
using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    public class MostRecentValidReservationDto
    {
        public int Id { get; set; }
        public TripInfoDto Trip { get; set; } = new();
        public int Seats { get; set; }
        public string? Message { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PendingReservationsListDto
    {
        public List<MostRecentValidReservationDto> Reservations { get; set; } = new();
    }

    public class TripInfoDto
    {
        public int Id { get; set; }
        public double Price { get; set; }
        public List<TripLocationDto> Locations { get; set; } = new();
        public DateTime DepartureTime { get; set; }
    }
}