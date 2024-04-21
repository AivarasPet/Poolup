using Infrastructure.Entities;

namespace Carpool.Infrastructure.Entities
{
    public class TripPassengerEntity
    {
        public int Id { get; set; }
        public int UserId {  get; set; }
        public UserEntity? User { get; set; }
    }
}
