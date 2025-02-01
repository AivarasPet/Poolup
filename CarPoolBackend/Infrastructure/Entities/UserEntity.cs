using Carpool.Infrastructure.Entities;

namespace Infrastructure.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string PhoneNumber { get; set; }

        public UserPhotoEntity? UserPhoto { get; set; }
    }
}
