namespace Carpool.Infrastructure.Options
{
    public class AppleAuthOptions
    {
        public required string TeamId { get; set; }
        public required string KeyId { get; set; }
        public required string BundleId { get; set; }
        public required string PrivateKey { get; set; }
        public string? Audience { get; set; } = "https://appleid.apple.com";
        public string? Issuer { get; set; } = "https://appleid.apple.com";
    }
}