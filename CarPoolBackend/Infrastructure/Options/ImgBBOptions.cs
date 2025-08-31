namespace Carpool.Infrastructure.Options
{
    public class ImgBBOptions
    {
        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = "https://api.imgbb.com/1/upload";
        public int ExpirationSeconds { get; set; } = 0; // 0 = no expiration
    }
}