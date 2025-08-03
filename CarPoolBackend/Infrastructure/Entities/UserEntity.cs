using System.ComponentModel.DataAnnotations.Schema;
using Carpool.Domain.Enum;

namespace Infrastructure.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }
        public UserInfoEntity? Info { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        [Column(TypeName = "decimal(2,1)")]
        public decimal Rating { get; set; }
        public int RatingCount { get; set; }
        public string? FacebookId { get; set; }
        public string? DeviceToken { get; set; }
        public DeviceType? DeviceType { get; set; }
        public DateTime? DeviceTokenUpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}
