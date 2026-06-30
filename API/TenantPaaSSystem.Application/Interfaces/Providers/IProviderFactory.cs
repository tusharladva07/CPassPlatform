using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Application.Interfaces.Providers
{
    public interface IProviderFactory
    {
        IChannelProvider GetProvider(Provider channel);
    }
}
