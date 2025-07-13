namespace Carpool.Application.Interfaces.Services
{
    public interface IFirebaseNotificationService
    {
        Task<bool> SendNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null);
        Task<bool> SendNotificationToUserAsync(int userId, string title, string body, Dictionary<string, string>? data = null);
    }
}