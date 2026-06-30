using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(
             Users user,
             List<string> roles);
        string GenerateRefreshToken();
        string HashRefreshToken(string refreshToken);

        bool VerifyRefreshToken(string plainToken,string hashedToken);
    }
}
