namespace Carpool.Application.DTOs.Trips
{
    public record TripViewDto
    {
        public required TripListItemDto Preview { get; init; }
        public required string Description { get; init; }
        public required List<UserPreviewDto> Passengers { get; init; }   
    }
}
