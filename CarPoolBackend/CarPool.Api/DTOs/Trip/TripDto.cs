using System.ComponentModel.DataAnnotations;
using Carpool.Application.DTOs.Trips;
using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Trip
{
    public class TripDto
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public DateTime CreationDate { get; set; }
        public int DriverId { get; set; }
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public int CarId { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public TripStatus Status { get; set; }
        public required List<AmenityDto> Amenities { get; set; }
        public required List<TripLocationDto> Locations { get; set; }
    }
}
