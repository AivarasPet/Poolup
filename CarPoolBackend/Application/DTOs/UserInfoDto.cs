namespace Carpool.Application.DTOs
{
    public record class UserInfoDto(
        string FirstName,
        string LastName,
        string? ProfileUrl,
        DateTime BirthDate
    )
    {
        public static UserInfoDto NonExistant() =>
            new("Unknown", "User", null, DateTime.UtcNow.AddYears(-25));
    }
}
