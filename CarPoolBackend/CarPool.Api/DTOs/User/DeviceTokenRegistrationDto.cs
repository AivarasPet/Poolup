using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.User
{
    public class DeviceTokenRegistrationDto
    {
        public string DeviceToken { get; set; } = string.Empty;
        public DeviceType DeviceType { get; set; } = DeviceType.Android;
    }
}