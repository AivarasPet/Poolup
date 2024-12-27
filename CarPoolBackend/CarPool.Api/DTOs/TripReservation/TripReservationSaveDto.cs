namespace CarPool.Api.DTOs.TripReservation
{
    public class TripReservationSaveDto
    {
        public int? Id { get; set; }
        public int TripId { get; set; }
        public int Seats { get; set; }
        public required AppLocationDataDto UserOrigin { get; set; } // DTO for AppLocationData needs to be defined
        public required string OriginCity { get; set; }
        public required AppLocationDataDto UserDestination { get; set; } // DTO for AppLocationData needs to be defined
        public required string DestinationCity { get; set; }
        public bool WillPickUpUser { get; set; }
        public bool WillDropOffUser { get; set; }
    }
}
