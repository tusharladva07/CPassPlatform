using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.DTOs.ProviderSettings;
using TenantPaaSSystem.Application.Interfaces.Providers;
using TenantPaaSSystem.Domain.Enums;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class ProviderResolver : IProviderResolver
    {
        private readonly ApplicationDbContext _context;

        private readonly IProviderFactory _factory;

        public ProviderResolver(
            ApplicationDbContext context,
            IProviderFactory factory)
        {
            _context = context;
            _factory = factory;
        }

        public async Task<ResolvedProvider>
            ResolveAsync(
                int applicationId,
                MessageChannel channel)
        {
            var mapping =
                await _context.ApplicationProviders
                    .Include(x => x.Provider)
                    .FirstOrDefaultAsync(x =>
                        x.ApplicationId == applicationId &&
                        x.Channel == channel &&
                        x.IsDefault);

            if (mapping == null)
            {
                throw new Exception(
                    $"No provider configured for {channel}");
            }

            return new ResolvedProvider
            {
                ProviderId =
                    mapping.ProviderId,

                ChannelProvider =
                    _factory.GetProvider(mapping.Provider)
            };
        }
    }
}
