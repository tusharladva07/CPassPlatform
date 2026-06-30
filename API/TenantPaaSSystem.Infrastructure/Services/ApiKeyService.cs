using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TenantPaasSSystem.Api.Middleware;
using TenantPaaSSystem.Application.DTOs.ApiKeys;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;
using TenantPaaSSystem.Infrastructure.Security;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class ApiKeyService : IApiKeyService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ApiKeyService> _logger;

        public ApiKeyService(ApplicationDbContext context, ILogger<ApiKeyService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<ApiKeyResponse> GenerateAsync(int applicationId, CreateApiKeyRequest request)
        {
            _logger.LogInformation("Starting API key generation for Application ID {ApplicationId} with name {Name}", applicationId, request.Name);

            var application = await _context.Applications
                       .FirstOrDefaultAsync(x => x.Id == applicationId);

            if (application == null)
            {
                _logger.LogWarning("Application not found for ID {ApplicationId}", applicationId);
                throw new NotFoundException("Application not found.");
            }

            var apiKey = ApiKeyGenerator.Generate();

            var entity = new ApplicationApiKey
            {
                ApplicationId = applicationId,
                Name = request.Name,
                KeyPrefix = apiKey[..20],
                KeyHash = ApiKeyGenerator.Hash(apiKey),
                CreatedAt = DateTime.UtcNow
            };

            _context.ApplicationApiKeys.Add(entity);

            await _context.SaveChangesAsync();

            _logger.LogInformation("API key generated successfully with ID {ApiKeyId} for Application ID {ApplicationId}", entity.Id, applicationId);

            return new ApiKeyResponse
            {
                Id = entity.Id,
                Name = entity.Name,
                ApiKey = apiKey, // Returned ONLY ONCE
                CreatedAt = entity.CreatedAt
            };

        }

        public async Task<List<ApiKeyListResponse>> GetByApplicationAsync(int applicationId)
        {
            _logger.LogInformation("Retrieving API keys for Application ID {ApplicationId}", applicationId);

            return await _context.ApplicationApiKeys
                   .Where(x => x.ApplicationId == applicationId)
                   .Select(x => new ApiKeyListResponse
                   {
                       Id = x.Id,
                       Name = x.Name,
                       KeyPrefix = x.KeyPrefix + "****",
                       IsRevoked = x.IsRevoked,
                       CreatedAt = x.CreatedAt,
                       LastUsedAt = x.LastUsedAt
                   })
                   .ToListAsync();
        }

        public async Task RevokeAsync(int id)
        {
            _logger.LogInformation("Starting API key revocation for ID {ApiKeyId}", id);

            var apiKey = await _context.ApplicationApiKeys
                   .FirstOrDefaultAsync(x => x.Id == id);

            if (apiKey == null)
            {
                _logger.LogWarning("API key not found for revocation - ID {ApiKeyId}", id);
                throw new NotFoundException("API key not found.");
            }

            apiKey.IsRevoked = true;

            await _context.SaveChangesAsync();

            _logger.LogInformation("API key revoked successfully - ID {ApiKeyId}", id);
        }
    }
}
