namespace CarPool.Api.DTOs.User
{
    public class DeviceTokenRegistrationDto
    {
        public string UserId { get; set; } = string.Empty;
        public string DeviceToken { get; set; } = string.Empty;
        public string DeviceType { get; set; } = "android";
    }
}