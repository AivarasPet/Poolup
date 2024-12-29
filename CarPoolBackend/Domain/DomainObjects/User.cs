using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class User : BaseDomainObject<int>
    {
        public User()
            : base() { }

        public User(int id)
            : base(id) { }

        public required string Username { get; set; }
        public required string Password { get; set; }   
        public required string PhoneNumber { get; set; }
    }
}
