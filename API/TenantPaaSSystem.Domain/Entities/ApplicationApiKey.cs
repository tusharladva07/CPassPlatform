using static System.Net.Mime.MediaTypeNames;

namespace TenantPaaSSystem.Domain.Entities
{
    public class ApplicationApiKey
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        public Applications Application { get; set; } = null!;

        public string Name { get; set; } = string.Empty;

        public string KeyPrefix { get; set; } = string.Empty;

        public string KeyHash { get; set; } = string.Empty;

        public bool IsRevoked { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? LastUsedAt { get; set; }
    }
}
