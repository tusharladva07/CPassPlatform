namespace TenantPaaSSystem.Application.DTOs.ApiKeys
{
    public class ApiKeyResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ApiKey { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
