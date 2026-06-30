using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TenantPaasSSystem.Api.Middleware;
using TenantPaaSSystem.Application.Common;
using TenantPaaSSystem.Application.DTOs.Applications;
using TenantPaaSSystem.Application.DTOs.ProviderSettings;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<ApplicationService> _logger;

        public ApplicationService(
            ApplicationDbContext context,
            ITenantContext tenantContext,
            ILogger<ApplicationService> logger)
        {
            _context = context;
            _tenantContext = tenantContext;
            _logger = logger;
        }
        public async Task<OperationResult<ApplicationResponse>> CreateAsync(CreateApplicationRequest request)
        {
            _logger.LogInformation("Creating new application with name {ApplicationName} for Tenant ID {TenantId}", request.Name, _tenantContext.TenantId);

            var exists = await _context.Applications.AnyAsync(x => x.Name == request.Name);

            if (exists)
            {
                _logger.LogWarning("Application creation failed - duplicate name {ApplicationName}", request.Name);
                return OperationResult<ApplicationResponse>.Fail(400, "Application name already exists.");
            }

            // 3. Generate slug
            var slug = request.Name
                .ToLower()
                .Replace(" ", "-");

            // 4. Create entity
            var application = new Applications
            {
                TenantId = _tenantContext.TenantId,
                Name = request.Name,
                Description = request.Description,
                Slug = slug,
                Scopes = string.Join(",", request.Scopes),
                CreatedAt = DateTime.UtcNow
            };

            _context.Applications.Add(application);

            await _context.SaveChangesAsync();
            foreach (var item in request.Providers)
            {
                _context.ApplicationProviders.Add(
                    new ApplicationProvider
                    {
                        ApplicationId = application.Id,

                        ProviderId = item.ProviderId,

                        Channel = item.Channel,

                        IsDefault = item.IsDefault
                    });
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Application created successfully with ID {ApplicationId} and slug {Slug}", application.Id, application.Slug);

            // 5. Return DTO
            var dto = new ApplicationResponse
            {
                Id = application.Id,
                Name = application.Name,
                Slug = application.Slug,
                Scopes = request.Scopes,
                CreatedAt = application.CreatedAt
            };

            return OperationResult<ApplicationResponse>.SuccessResult(dto);
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("Starting application deletion for ID {ApplicationId}", id);

            var application = await _context.Applications
                 .FirstOrDefaultAsync(x => x.Id == id);

            if (application == null)
            {
                _logger.LogWarning("Application deletion failed - not found for ID {ApplicationId}", id);
                throw new NotFoundException("Application not found.");
            }

            application.IsDeleted = true;
            application.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Application deleted successfully - ID {ApplicationId}", id);
        }

        public async Task<List<ApplicationListResponse>> GetAllAsync()
        {
            _logger.LogInformation("Retrieving all applications");

            return await _context.Applications
                  .Select(x => new ApplicationListResponse
                  {
                      Id = x.Id,
                      Name = x.Name,
                      Slug = x.Slug,
                      CreatedAt = x.CreatedAt
                  })
                  .ToListAsync();
        }

        public async Task<ApplicationResponse> GetByIdAsync(int id)
        {
            _logger.LogInformation("Retrieving application for ID {ApplicationId}", id);

            var application = await _context.Applications.Include(x => x.ApplicationProviders)
                  .FirstOrDefaultAsync(x => x.Id == id);


            if (application == null)
            {
                _logger.LogWarning("Application not found for ID {ApplicationId}", id);
                throw new NotFoundException("Application not found.");
            }

            return new ApplicationResponse
            {
                Id = application.Id,
                Name = application.Name,
                Description = application.Description,
                Slug = application.Slug,
                Scopes = application.Scopes.Split(',').ToList(),
                CreatedAt = application.CreatedAt,
                Providers =application.ApplicationProviders
                .Select(p =>
                    new ApplicationProviderResponse
                    {
                        ProviderId =
                            p.ProviderId,

                        Channel =
                            p.Channel,

                        IsDefault =
                            p.IsDefault
            })
        .ToList()
            };
        }

        public async Task<ApplicationResponse> UpdateAsync(int id, UpdateApplicationRequest request)
        {
            _logger.LogInformation("Starting application update for ID {ApplicationId} with name {ApplicationName}", id, request.Name);

            var application = await _context.Applications
                  .FirstOrDefaultAsync(x => x.Id == id);

            if (application == null)
            {
                _logger.LogWarning("Application update failed - not found for ID {ApplicationId}", id);
                throw new NotFoundException("Application not found.");
            }

            var duplicateExists = await _context.Applications
                .AnyAsync(x =>
                    x.Id != id &&
                    x.Name == request.Name);

            if (duplicateExists)
            {
                _logger.LogWarning("Application update failed - duplicate name {ApplicationName} for ID {ApplicationId}", request.Name, id);
                throw new BadRequestException(
                    "Application name already exists.");
            }

            application.Name = request.Name;
            application.Description = request.Description;
            application.Scopes = string.Join(",", request.Scopes);
            application.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            var existingMappings =
    _context.ApplicationProviders
        .Where(x =>
            x.ApplicationId == id);

            _context.ApplicationProviders
                .RemoveRange(existingMappings);
            foreach (var item in request.Providers)
            {
                _context.ApplicationProviders.Add(
                    new ApplicationProvider
                    {
                        ApplicationId = id,

                        ProviderId = item.ProviderId,

                        Channel = item.Channel,

                        IsDefault = item.IsDefault
                    });
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Application updated successfully for ID {ApplicationId}", id);

            return await GetByIdAsync(id);
        }
    }
}
