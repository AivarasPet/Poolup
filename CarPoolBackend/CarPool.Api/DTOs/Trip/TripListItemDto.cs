namespace CarPool.Api.DTOs.Trip
{
    public class TripListItemDto
    {
        public int Id { get; set; }
        public DateTimeOffset CreationDate { get; set; }
        public string? DriverName { get; set; }
        public double Price { get; set; }
        public required List<TripLocationDto> Locations { get; set; }
        public required List<AmenityDto> Amenities { get; set; }
    }
}
