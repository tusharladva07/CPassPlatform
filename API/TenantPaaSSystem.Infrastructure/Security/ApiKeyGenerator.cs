using System.Security.Cryptography;
using System.Text;

namespace TenantPaaSSystem.Infrastructure.Security
{
    public static class ApiKeyGenerator
    {
        public static string Generate()
        {
            var randomBytes =
                RandomNumberGenerator.GetBytes(24);

            return $"pk_live_{Convert.ToBase64String(randomBytes)
                .Replace("/", "")
                .Replace("+", "")
                .Replace("=", "")}";
        }
        public static string Hash(string apiKey)
        {
            using var sha = SHA256.Create();

            var bytes =
                Encoding.UTF8.GetBytes(apiKey);

            var hash =
                sha.ComputeHash(bytes);

            return Convert.ToHexString(hash);
        }
    }
}
