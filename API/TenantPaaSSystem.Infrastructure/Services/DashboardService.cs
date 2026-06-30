using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.DTOs.Dashboard;
using TenantPaaSSystem.Application.DTOs.Messages;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Enums;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        private readonly ITenantContext _tenantContext;

        public DashboardService(
            ApplicationDbContext context,
            ITenantContext tenantContext)
        {
            _context = context;
            _tenantContext = tenantContext;
        }

        public async Task<
            List<ChannelBreakdownResponse>>
            GetChannelBreakdownAsync()
        {
            return await _context.Messages
                .Where(x =>
                    x.TenantId ==
                    _tenantContext.TenantId)

                .GroupBy(x => x.Channel)

                .Select(x =>
                    new ChannelBreakdownResponse
                    {
                        Channel =
                            x.Key.ToString(),

                        Count =
                            x.Count()
                    })
                .ToListAsync();
        }

        public async Task<
            List<MessagesOverTimeResponse>>
            GetMessagesOverTimeAsync()
        {
            var startDate =
                DateTime.UtcNow.Date
                    .AddDays(-6);

            return await _context.Messages
                .Where(x =>
                    x.TenantId ==
                    _tenantContext.TenantId &&

                    x.CreatedAt >= startDate)

                .GroupBy(x =>
                    x.CreatedAt.Date)

                .OrderBy(x =>
                    x.Key)

                .Select(x =>
                    new MessagesOverTimeResponse
                    {
                        Date =
                            x.Key.ToString(
                                "dd MMM"),

                        Count =
                            x.Count()
                    })
                .ToListAsync();
        }

        public async Task<DashboardStatsResponse>
            GetStatsAsync()
        {
            var tenantId =
                _tenantContext.TenantId;

            var totalMessages =
                await _context.Messages
                    .CountAsync(x =>
                        x.TenantId == tenantId);

            var messagesToday =
                await _context.Messages
                    .CountAsync(x =>
                        x.TenantId == tenantId &&
                        x.CreatedAt.Date ==
                        DateTime.UtcNow.Date);

            var sentMessages =
                await _context.Messages
                    .CountAsync(x =>
                        x.TenantId == tenantId &&
                        x.Status ==
                        MessageStatus.Sent);

            var failedMessages =
                await _context.Messages
                    .CountAsync(x =>
                        x.TenantId == tenantId &&
                        x.Status ==
                        MessageStatus.Failed);

            var activeApplications =
                await _context.Applications
                    .CountAsync(x =>
                        x.TenantId == tenantId);

            var deliveryRate =
                totalMessages == 0
                    ? 0
                    : (double)sentMessages
                      / totalMessages * 100;

            return new DashboardStatsResponse
            {
                TotalMessages =
                    totalMessages,

                MessagesToday =
                    messagesToday,

                SentMessages =
                    sentMessages,

                FailedMessages =
                    failedMessages,

                DeliveryRate =
                    Math.Round(deliveryRate, 2),

                ActiveApplications =
                    activeApplications
            };
        }
    }
}
