namespace CarPool.Api.DTOs.Trip
{
    public class TripReservationDto
    {
        public string Id { get; set; }
        public string TripId { get; set; }
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public int Seats { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; } // Enum for ReservationStatus needs to be defined
        public AppLocationDataDto UserOrigin { get; set; } // DTO for AppLocationData needs to be defined
        public string OriginCity { get; set; }
        public AppLocationDataDto UserDestination { get; set; } // DTO for AppLocationData needs to be defined
        public string DestinationCity { get; set; }
        public bool WillPickUpUser { get; set; }
        public bool WillDropOffUser { get; set; }
    }
}
