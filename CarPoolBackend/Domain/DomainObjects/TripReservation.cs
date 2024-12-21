using Carpool.Domain.Enum;
using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class TripReservation : BaseDomainObject<int>
    {
        public TripReservation(int tripId, int seats)
            : base()
        {
            ReservationDate = DateTime.UtcNow;
            TripId = tripId;
            Seats = seats;
        }

        public TripReservation(int id)
            : base(id) { }

        public TripReservation(int id, DateTime creationDate)
            : base(id)
        {
            ReservationDate = creationDate;
        }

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
