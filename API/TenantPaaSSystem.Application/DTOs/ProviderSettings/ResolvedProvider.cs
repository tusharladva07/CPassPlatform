using TenantPaaSSystem.Application.Interfaces.Providers;

namespace TenantPaaSSystem.Application.DTOs.ProviderSettings
{
    public class ResolvedProvider
    {
        public int ProviderId { get; set; }

        public IChannelProvider ChannelProvider { get; set; } = null!;
    }
}
