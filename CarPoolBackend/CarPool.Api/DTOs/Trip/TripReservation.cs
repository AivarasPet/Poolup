using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Trip
{
    public class TripReservationDto
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public int Seats { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; } 
        public AppLocationDataDto UserOrigin { get; set; }
        public string OriginCity { get; set; }
        public AppLocationDataDto UserDestination { get; set; }
        public string DestinationCity { get; set; }
        public bool WillPickUpUser { get; set; }
        public bool WillDropOffUser { get; set; }
    }
}
