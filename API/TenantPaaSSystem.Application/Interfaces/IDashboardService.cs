using TenantPaaSSystem.Application.DTOs.Dashboard;
using TenantPaaSSystem.Application.DTOs.Messages;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardStatsResponse> GetStatsAsync();

        Task<List<ChannelBreakdownResponse>>
            GetChannelBreakdownAsync();

        Task<List<MessagesOverTimeResponse>>
            GetMessagesOverTimeAsync();
    }
}
