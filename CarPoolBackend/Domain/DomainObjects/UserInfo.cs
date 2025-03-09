using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class UserInfo
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public required string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? ProfileUrl { get; set; }
        public DateTime? BirthDate { get; set; }
    }
}
