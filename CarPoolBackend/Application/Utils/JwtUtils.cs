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
    }
}
