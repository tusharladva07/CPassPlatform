using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TenantPaaSSystem.Application.Configurations;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtOptions _options;
        private readonly ILogger<JwtService> _logger;

        public JwtService(JwtOptions jwtOptions, ILogger<JwtService> logger)
        {
            _options = jwtOptions;
            _logger = logger;
        }
        public string GenerateAccessToken(Users user, List<string> roles)
        {
            _logger.LogInformation("Generating access token for User ID {UserId} with {RoleCount} roles", user.Id, roles.Count);

            var key =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_options.SecretKey));

            var creds =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,
                user.Id.ToString()),
            new(ClaimTypes.Email,user.Email),

            new("tenant_id",
                user.TenantId.ToString())
        };

            foreach (var role in roles)
            {
                claims.Add(
                    new Claim(
                        ClaimTypes.Role,
                        role));
            }

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds
            );

            _logger.LogInformation("Access token generated successfully for User ID {UserId}", user.Id);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            _logger.LogInformation("Generating refresh token");
            return Convert.ToBase64String(
                      RandomNumberGenerator.GetBytes(64));
        }

        public string HashRefreshToken(string refreshToken)
        {
            _logger.LogInformation("Hashing refresh token");
            return BCrypt.Net.BCrypt.HashPassword(refreshToken);
        }

        public bool VerifyRefreshToken(string plainToken, string hashedToken)
        {
            return BCrypt.Net.BCrypt.Verify(
                  plainToken,
                  hashedToken);
        }
    }
}
