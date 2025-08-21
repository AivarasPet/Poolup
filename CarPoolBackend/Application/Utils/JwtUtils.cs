using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CarPool.Api.DTOs.User;
using Microsoft.IdentityModel.Tokens;

namespace Application.Utils
{
    public class JwtUtils
    {
        public static JwtToken GenerateJwtToken(string id, string jwtSecretKey)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(jwtSecretKey);

            var accessTokenExpiresAt = DateTime.UtcNow.AddDays(30);
            var accessTokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity([new Claim("userId", id)]),
                Expires = accessTokenExpiresAt,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                ),
            };

            var accessToken = tokenHandler.WriteToken(
                tokenHandler.CreateToken(accessTokenDescriptor)
            );

            var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(30 * 3);
            var refreshTokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity([new Claim("userId", id)]),
                Expires = refreshTokenExpiresAt,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                ),
            };

            var refreshToken = tokenHandler.WriteToken(
                tokenHandler.CreateToken(refreshTokenDescriptor)
            );

            return new JwtToken(
                AccessToken: accessToken,
                RefreshToken: refreshToken,
                AccessTokenExpiresAt: accessTokenExpiresAt,
                RefreshTokenExpiresAt: refreshTokenExpiresAt
            );
        }

        public static string? ValidateRefreshToken(string refreshToken, string jwtSecretKey)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(jwtSecretKey);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                SecurityToken validatedToken;
                var principal = tokenHandler.ValidateToken(refreshToken, validationParameters, out validatedToken);

                var userIdClaim = principal.FindFirst("userId");
                return userIdClaim?.Value;
            }
            catch
            {
                return null;
            }
        }

        public static JwtToken RefreshAccessToken(string userId, string existingRefreshToken, string jwtSecretKey)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(jwtSecretKey);

            var accessTokenExpiresAt = DateTime.UtcNow.AddDays(30);
            var accessTokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity([new Claim("userId", userId)]),
                Expires = accessTokenExpiresAt,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                ),
            };

            var accessToken = tokenHandler.WriteToken(
                tokenHandler.CreateToken(accessTokenDescriptor)
            );

            // Parse the existing refresh token to get its expiration date
            var refreshTokenJwt = tokenHandler.ReadJwtToken(existingRefreshToken);
            var refreshTokenExpiresAt = refreshTokenJwt.ValidTo;

            return new JwtToken(
                AccessToken: accessToken,
                RefreshToken: existingRefreshToken, // Return the same refresh token
                AccessTokenExpiresAt: accessTokenExpiresAt,
                RefreshTokenExpiresAt: refreshTokenExpiresAt
            );
        }
    }
}
