namespace CarPool.Api.DTOs.TripReservation
{
    public class TripReservationListItemDto
    {
        public int Id { get; set; }
        public required string OriginCity { get; set; }
        public required string DestinationCity { get; set; }
    }
}
