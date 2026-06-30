namespace TenantPaaSSystem.Application.DTOs.ApiKeys
{
    public class ApiKeyListResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string KeyPrefix { get; set; } = string.Empty;

        public bool IsRevoked { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? LastUsedAt { get; set; }
    }
}
