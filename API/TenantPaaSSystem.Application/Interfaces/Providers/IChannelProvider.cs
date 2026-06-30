using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Application.Interfaces.Providers
{
    public interface IChannelProvider
    {

        Task<string> SendAsync(
           Message message,
           int providerId);
    }
}
