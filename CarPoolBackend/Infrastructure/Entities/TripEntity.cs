using Carpool.Domain.Enum;
using Carpool.Infrastructure.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Entities
{
    public class TripEntity
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        // TODO: remove millis
        public DateTime CreationDate { get; set; }
        // Many-to-many: Locations (Stops in the trip)
        public List<TripLocationEntity> TripLocations { get; set; } = new();

        // Many-to-many: Amenities
        public List<TripAmenityEntity> TripAmenities { get; set; } = new();
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public int CarId { get; set; }
        public CarEntity? Car { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public string? Description { get; set; }
        public TripStatus Status { get; set; }

        public UserEntity? Driver { get; set; }
        public List<TripReservationEntity>? Reservations { get; set; }
    }
}
