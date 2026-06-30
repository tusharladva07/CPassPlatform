using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.ProviderSettings
{
    public class ApplicationProviderResponse
    {
        public int ProviderId { get; set; }

        public MessageChannel Channel { get; set; }

        public bool IsDefault { get; set; }
    }
}
