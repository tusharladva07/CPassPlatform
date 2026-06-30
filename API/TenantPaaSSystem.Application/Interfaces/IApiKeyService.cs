using TenantPaaSSystem.Application.DTOs.ApiKeys;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IApiKeyService
    {
        Task<ApiKeyResponse> GenerateAsync(int applicationId,CreateApiKeyRequest request);
        Task<List<ApiKeyListResponse>>GetByApplicationAsync(int applicationId);
        Task RevokeAsync(int id);
    }
}
