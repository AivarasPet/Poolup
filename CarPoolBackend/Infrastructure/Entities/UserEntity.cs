namespace Infrastructure.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }
        public required UserInfoEntity? Info { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }
    }
}
