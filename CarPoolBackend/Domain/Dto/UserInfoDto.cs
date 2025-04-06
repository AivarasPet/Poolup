namespace Carpool.Domain.Dto
{
    public class UserInfoDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? ProfileUrl { get; set; }
        public required DateTime BirthDate { get; set; }
    }
}
