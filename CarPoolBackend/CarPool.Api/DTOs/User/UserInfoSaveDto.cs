namespace CarPool.Api.DTOs.User
{
    public class UserInfoSaveDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? ProfileUrl { get; set; }
        public required DateTime BirthDate { get; set; }
        public bool? ProfileUrlOverrideOnLogin { get; set; }
    }
}
