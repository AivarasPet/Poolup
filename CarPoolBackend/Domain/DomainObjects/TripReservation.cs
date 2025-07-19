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
        public int UserId { get; set; }
        public int Seats { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; }
        public long MessageId { get; set; }
    }
}
