namespace Carpool.Application.DTOs.Trips
{
    public record MyUpcomingTripsDto
    {
        public required List<TripListItemDto> AsDriver { get; init; }
        public required List<TripListItemDto> AsPassenger { get; init; }
    }
}