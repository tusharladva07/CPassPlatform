using TenantPaaSSystem.Application.Common;
using TenantPaaSSystem.Application.DTOs.Applications;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IApplicationService
    {
        Task<OperationResult<ApplicationResponse>> CreateAsync(
       CreateApplicationRequest request);

        Task<List<ApplicationListResponse>>
            GetAllAsync();

        Task<ApplicationResponse>
            GetByIdAsync(int id);

        Task<ApplicationResponse>UpdateAsync(int id,UpdateApplicationRequest request);

        Task DeleteAsync(int id);
    }
}
