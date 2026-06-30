using TenantPaaSSystem.Application.DTOs.ProviderSettings;

namespace TenantPaaSSystem.Application.DTOs.Applications
{
    public class CreateApplicationRequest
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public List<string> Scopes { get; set; }
            = new();
        public List<ApplicationProviderRequest> Providers
        { get; set; }
  = new();
    }
}
