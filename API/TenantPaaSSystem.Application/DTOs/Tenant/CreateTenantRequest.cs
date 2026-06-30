namespace TenantPaaSSystem.Application.DTOs.Tenant
{
    public class CreateTenantRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Domain { get; set; } = string.Empty;

        public string AdminEmail { get; set; } = string.Empty;

        public string AdminPassword { get; set; } = string.Empty;
    }
}
