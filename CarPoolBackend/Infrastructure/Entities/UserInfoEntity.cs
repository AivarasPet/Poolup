using Carpool.Infrastructure.Entities;

namespace Infrastructure.Entities
{
    public class UserInfoEntity
    {
        public int UserId { get; set; }
        public UserEntity? User { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public required string Email { get; set; }
        public string? ProfileUrl { get; set; }
        public DateTime BirthDate { get; set; }
        public UserPhotoEntity? UserPhoto { get; set; }
    }
}
