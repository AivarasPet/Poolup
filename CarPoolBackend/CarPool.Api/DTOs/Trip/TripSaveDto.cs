using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Trip
{
    public class TripSaveDto
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public int CarId { get; set; }
        public int TotalSeats { get; set; }
        public required List<Amenities> Amenities { get; set; }
        public required List<int> Locations { get; set; }
    }
}
