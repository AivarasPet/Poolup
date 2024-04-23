using Carpool.Infrastructure.Entities;

namespace Infrastructure.Entities
{
    public class TripEntity
    {
        public int Id { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime StartDate { get; set; }
        public string? Description { get; set; }
        public int UserId { get; set; }
        public UserEntity? User { get; set; }
        public List<TripPassengerEntity>? TripPassengers { get; set; }
    }
}