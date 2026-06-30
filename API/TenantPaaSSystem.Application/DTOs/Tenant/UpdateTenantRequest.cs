namespace TenantPaaSSystem.Application.DTOs.Tenant
{
    public class UpdateTenantRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Domain { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
