namespace Carpool.Application.DTOs.Trips
{
    public record MyUpcomingTripsDto
    {
        public required List<MyTripDto> AsDriver { get; init; }
        public required List<MyTripDto> AsPassenger { get; init; }
    }
}