namespace TenantPaaSSystem.Application.DTOs.Tenant
{
    public class TenantResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Domain { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
