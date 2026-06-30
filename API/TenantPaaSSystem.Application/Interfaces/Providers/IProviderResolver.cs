using TenantPaaSSystem.Application.DTOs.ProviderSettings;
using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.Interfaces.Providers
{
    public interface IProviderResolver
    {
        Task<ResolvedProvider> ResolveAsync(int applicationId,MessageChannel channel);
    }
}
