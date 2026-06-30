using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.ProviderSettings
{
    public class ApplicationProviderRequest
    {
        public int ProviderId { get; set; }

        public MessageChannel Channel { get; set; }

        public bool IsDefault { get; set; }
        public List<ApplicationProviderRequest>Providers
        { get; set; }
    = new();
    }
}
