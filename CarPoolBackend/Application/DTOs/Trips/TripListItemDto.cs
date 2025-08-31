using Carpool.Domain.Enum;

namespace Carpool.Application.DTOs.Trips
{
    public record TripListItemDto
    {
        public int Id { get; set; }
        public DateTime DepartureDate { get; set; }
        public UserPreviewDto? Driver { get; set; }
        public double Price { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public required TripCarDto Car { get; set; }
        public required List<TripLocationDto> Locations { get; init; }
        public required List<Amenities> Amenities { get; init; }
        public required bool IsMine { get; set; }
    }
}
