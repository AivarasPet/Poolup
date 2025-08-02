namespace Carpool.Application.Queries
{
    public class GetTripReservationsQuery
    {
        public int? TripId { get; set; }
        public int? UserId { get; set; }
    }
}