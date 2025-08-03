using System.Runtime.ConstrainedExecution;
using Domain.DomainObjects;
using Carpool.Domain.Enum;

namespace Carpool.Domain.DomainObjects
{
    public class User : BaseDomainObject<int>
    {
        public User()
            : base() { }

        public User(int id)
            : base(id) { }

        public UserInfo? Info { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public decimal Rating { get; set; }
        public int Count { get; set; }
        public string? FacebookId { get; set; }
        public string? DeviceToken { get; set; }
        public DeviceType? DeviceType { get; set; }
        public DateTime? DeviceTokenUpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}
