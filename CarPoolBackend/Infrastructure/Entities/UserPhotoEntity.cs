using Infrastructure.Entities;

namespace Carpool.Infrastructure.Entities
{
    public class UserPhotoEntity
    {
        public int UserId { get; set; }

        public required byte[] Photo { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        public UserInfoEntity? UserInfo { get; set; }
    }
}
