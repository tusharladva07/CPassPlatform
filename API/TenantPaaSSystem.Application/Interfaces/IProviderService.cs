using TenantPaaSSystem.Application.DTOs.Messages;
using TenantPaaSSystem.Application.DTOs.ProviderSettings;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IProviderService
    {
        Task<List<ProviderResponse>>
       GetAllAsync();

        Task<ProviderResponse?>
            GetByIdAsync(int id);

        Task<int> CreateAsync(
            CreateProviderRequest request);

        Task UpdateAsync(
            int id,
            UpdateProviderRequest request);

        Task DeleteAsync(int id);
        Task<bool> TestConnectionAsync(int id);
    }
}
