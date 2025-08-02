namespace CarPool.Api.DTOs.User
{
    public class DeviceTokenRegistrationDto
    {
        public string DeviceToken { get; set; } = string.Empty;
        public string DeviceType { get; set; } = "android";
    }
}