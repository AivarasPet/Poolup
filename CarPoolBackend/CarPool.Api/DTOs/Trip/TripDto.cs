using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Trip
{
    public class TripDto
    {
        public int? Id { get; set; }
        public int? DriverId { get; set; }
        public required string OriginCity { get; set; }
        public required string DestinationCity { get; set; }
        public AppLocationDataDto? Origin { get; set; }
        public AppLocationDataDto? Destination { get; set; }
        public DateTime DepartureTime { get; set; }
        public double Price { get; set; }
        public int? CarId { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        //public List<AmenityDto> Amenities { get; set; }
        public int PickupRadius { get; set; }
        public string? Description { get; set; }
        public TripStatus Status { get; set; }
    }
}