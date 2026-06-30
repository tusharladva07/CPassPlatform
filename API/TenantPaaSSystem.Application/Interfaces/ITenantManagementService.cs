using TenantPaaSSystem.Application.Common;
using TenantPaaSSystem.Application.DTOs.Tenant;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface ITenantManagementService
    {
        Task<OperationResult<List<TenantResponse>>> GetAllAsync();

        Task<OperationResult<TenantResponse>> GetByIdAsync(int id);

        Task<OperationResult<int>> CreateAsync(CreateTenantRequest request);

        Task<OperationResult> UpdateAsync(int id, UpdateTenantRequest request);

        Task<OperationResult> DisableAsync(int id);
    }
}
