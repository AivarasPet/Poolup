using Carpool.Domain.Enum;
using Carpool.Infrastructure.Entities;

namespace Infrastructure.Entities
{
    public class ArchivedTripReservationEntity
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public int UserId { get; set; }
        public int Seats { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; }
        public long MessageId { get; set; }

        public ArchivedTripEntity Trip { get; set; } = null!;
        public UserEntity User { get; set; } = null!;
    }
}