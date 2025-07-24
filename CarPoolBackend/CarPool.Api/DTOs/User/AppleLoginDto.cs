namespace CarPool.Api.DTOs.User
{
    public class AppleLoginDto
    {
        public required string IdentityToken { get; set; }
        public string? AuthorizationCode { get; set; }
        public string? User { get; set; }
    }
}