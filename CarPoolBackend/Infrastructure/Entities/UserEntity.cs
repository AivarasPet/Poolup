namespace Infrastructure.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }
        public UserInfoEntity? Info { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }
}
