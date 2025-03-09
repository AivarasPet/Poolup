using System.Runtime.ConstrainedExecution;
using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class User : BaseDomainObject<int>
    {
        public User()
            : base() { }

        public User(int id)
            : base(id) { }

        public UserInfo? Info { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }
    }
}
