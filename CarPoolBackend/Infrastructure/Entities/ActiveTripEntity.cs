using Carpool.Domain.Enum;
using Carpool.Infrastructure.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Entities
{
    public class ActiveTripEntity
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public DateTime CreationDate { get; set; }
        public List<ActiveTripLocationEntity> TripLocations { get; set; } = new();
        public List<ActiveTripAmenityEntity> TripAmenities { get; set; } = new();
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public int CarId { get; set; }
        public CarEntity? Car { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public string? Description { get; set; }
        public TripStatus Status { get; set; }

        public UserEntity? Driver { get; set; }
        public List<ActiveTripReservationEntity>? Reservations { get; set; }
    }
}