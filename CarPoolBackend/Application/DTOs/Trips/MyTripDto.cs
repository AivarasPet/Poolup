namespace Carpool.Application.DTOs.Trips
{
    public record MyTripDto
    {
        public required TripListItemDto Preview { get; init; }
        public int? ReservationId { get; init; } // null if user is driver
    }
}