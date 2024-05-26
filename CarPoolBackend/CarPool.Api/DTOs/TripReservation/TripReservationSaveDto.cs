namespace CarPool.Api.DTOs.TripReservation
{
    public class TripReservationSaveDto
    {
        public int? Id { get; set; }
        public int TripId { get; set; }
        public int Seats { get; set; }
        public AppLocationDataDto UserOrigin { get; set; } // DTO for AppLocationData needs to be defined
        public string OriginCity { get; set; }
        public AppLocationDataDto UserDestination { get; set; } // DTO for AppLocationData needs to be defined
        public string DestinationCity { get; set; }
        public bool WillPickUpUser { get; set; }
        public bool WillDropOffUser { get; set; }
    }
}
