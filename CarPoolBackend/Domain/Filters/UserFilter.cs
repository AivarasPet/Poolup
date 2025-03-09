namespace Carpool.Domain.Filters
{
    public class UserFilter
    {
        public int? Id { get; set; }
        public string? PhoneNumber { get; set; }
        public string? FirstName { get; set; } // Added FirstName filter
        public string? LastName { get; set; } // Added LastName filter
    }
}
