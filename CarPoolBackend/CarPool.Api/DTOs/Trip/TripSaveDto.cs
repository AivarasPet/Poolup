using System.ComponentModel.DataAnnotations;
using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Trip
{
    public class TripSaveDto
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "CarId must be greater than 0.")]
        public int CarId { get; set; }
        [Range(1, 7)]
        public int TotalSeats { get; set; }
        public TripStatus Status { get; set; }
        public required List<AmenityTripSaveDto> Amenities { get; set; }
        public required List<TripLocationSaveDto> Locations { get; set; }
    }
}
