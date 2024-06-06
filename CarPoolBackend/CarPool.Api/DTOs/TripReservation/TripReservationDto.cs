using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    public class TripReservationDto
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public int DriverId { get; set; }
        public int UserId { get; set; }
        public int Seats { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; } // Enum for ReservationStatus needs to be defined
        public required string OriginCity { get; set; }
        public required string DestinationCity { get; set; }
        public bool WillPickUpUser { get; set; }
        public bool WillDropOffUser { get; set; }
        public string? UserOriginAddress { get; set; }
        public double UserOriginLatitude { get; set; }
        public double UserOriginLongitude { get; set; }
        public string? UserDestinationAddress { get; set; }
        public double UserDestinationLatitude { get; set; }
        public double UserDestinationLongitude { get; set; }
        public Guid MessageId { get; set; }
    }
}
