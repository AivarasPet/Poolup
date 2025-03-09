namespace CarPool.Api.DTOs.User
{
    public record UserInfoDto(
        string FirstName,
        string LastName,
        string? PhoneNumber,
        string Email,
        string? ProfileUrl,
        DateTime? BirthDate
    );
}
