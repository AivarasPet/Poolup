namespace CarPool.Api.DTOs.User
{
    public record JwtToken(
        string AccessToken,
        string RefreshToken,
        DateTime AccessTokenExpiresAt,
        DateTime RefreshTokenExpiresAt
    );
}
