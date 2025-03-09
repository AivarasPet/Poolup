namespace Carpool.Domain.DomainObjects
{
    public class UserInfo
    {
        public int UserId { get; set; } 
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? ProfileUrl { get; set; }
        public required DateTime BirthDate { get; set; }
    }
}
