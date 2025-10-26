using Carpool.Infrastructure.Entities;

namespace Infrastructure.Entities
{
    public class UserInfoEntity
    {
        public int UserId { get; set; }
        public UserEntity? User { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? ProfileUrl { get; set; }
        public DateTime BirthDate { get; set; }
        public bool UserConfirmedInfo { get; set; } = false;
        public bool ProfileUrlOverrideOnLogin { get; set; } = true;
    }
}
