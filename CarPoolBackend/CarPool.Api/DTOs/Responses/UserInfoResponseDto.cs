namespace CarPool.Api.DTOs.Responses
{
    public class UserInfoResponseDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfileUrl { get; set; }
        public DateTime BirthDate { get; set; }
    }
}