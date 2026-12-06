using Auth.Domain.Entities;
using Auth.Domain.Ports.Out;
using Auth.Domain.Enums;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Auth.Infrastructure.Security
{
    public class JwtService : IJwtService
    {

        public string GenerateAccessToken(User user, Guid? sessionId = null)
        {
            var key = Environment.GetEnvironmentVariable("JWT_KEY")
                ?? throw new InvalidOperationException("Jwt no configurado");
            if (Encoding.UTF8.GetByteCount(key) < 32)
                throw new InvalidOperationException("JWT_KEY debe tener al menos 32 bytes.");
            var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
                ?? throw new InvalidOperationException("Falta configuración JWT_ISSUER.");
            var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
                ?? throw new InvalidOperationException("Falta configuración JWT_AUDIENCE.");
            var expiresMinutes =
                int.TryParse(Environment.GetEnvironmentVariable("JWT_EXPIRYMINUTES"),
                    out var minutes)
                ? minutes
                : 15;
            if (expiresMinutes is < 1 or > 60)
                throw new InvalidOperationException("JWT_EXPIRYMINUTES debe estar entre 1 y 60.");

            var claims = new List<Claim> {
                new(
                    JwtRegisteredClaimNames.Sub,
                    user.Id.ToString()
                ),
                new("name", user.Name ?? string.Empty),
                new("username", user.Username!),
                new(
                    JwtRegisteredClaimNames.Email,
                    user.Email
                ),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(
                    ClaimTypes.Role,
                    GetRoleName(user.RoleId)
                )
            };

            if (sessionId.HasValue)
                claims.Add(new Claim("sid", sessionId.Value.ToString()));

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }

        public string GenerateToken(User user)
        {
            return GenerateAccessToken(user);
        }

        private static string GetRoleName(int roleId) => RoleNames.FromId(roleId);
    }
}
