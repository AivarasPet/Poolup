using Carpool.Domain.Enum;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Entities
{
    public class TripReservationEntity
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public TripEntity? Trip { get; set; }
        public int UserId { get; set; }
        public UserEntity? User { get; set; }
        public int Seats { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; }
        public long MessageId { get; set; }
    }
}
