using TenantPaaSSystem.Application.DTOs.Campaigns;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface ICampaignService
    {
        Task<long> CreateAsync(
      CreateCampaignRequest request);

        Task RunAsync(long id);

        Task<List<CampaignResponse>>
            GetAllAsync();

        Task<CampaignResponse>
            GetByIdAsync(long id);
    }
}
