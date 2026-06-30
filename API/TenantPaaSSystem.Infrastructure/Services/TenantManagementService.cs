using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantPaaSSystem.Application.Common;
using TenantPaaSSystem.Application.DTOs.Tenant;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class TenantManagementService: ITenantManagementService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TenantManagementService> _logger;

        public TenantManagementService(
            ApplicationDbContext context,
            ILogger<TenantManagementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<OperationResult<List<TenantResponse>>>
      GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all tenants");

                var tenants = await _context.Tenants
                    .AsNoTracking()
                    .OrderBy(x => x.Name)
                    .Select(x => new TenantResponse
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Domain = x.Domain,
                        IsActive = x.IsActive,
                        CreatedAt = x.CreatedAt
                    })
                    .ToListAsync();

                _logger.LogInformation($"Successfully retrieved {tenants.Count} tenants");
                return OperationResult<List<TenantResponse>>.SuccessResult(tenants, "Tenants retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all tenants");
                return OperationResult<List<TenantResponse>>.Fail(500, "An error occurred while fetching tenants");
            }
        }
        public async Task<OperationResult<TenantResponse>>
    GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation($"Fetching tenant with id {id}");

                var tenant = await _context.Tenants
                    .AsNoTracking()
                    .Where(x => x.Id == id)
                    .Select(x => new TenantResponse
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Domain = x.Domain,
                        IsActive = x.IsActive,
                        CreatedAt = x.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (tenant is null)
                {
                    _logger.LogWarning($"Tenant with id {id} not found");
                    return OperationResult<TenantResponse>.Fail(404, "Tenant not found");
                }

                _logger.LogInformation($"Successfully retrieved tenant with id {id}");
                return OperationResult<TenantResponse>.SuccessResult(tenant, "Tenant retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching tenant with id {id}");
                return OperationResult<TenantResponse>.Fail(500, "An error occurred while fetching the tenant");
            }
        }
        public async Task<OperationResult<int>>
    CreateAsync(
        CreateTenantRequest request)
        {
            try
            {
                _logger.LogInformation($"Creating new tenant with domain: {request.Domain}");

                await using var transaction =
                    await _context.Database
                        .BeginTransactionAsync();

                var exists =
                    await _context.Tenants
                        .AnyAsync(x =>
                            x.Domain == request.Domain);

                if (exists)
                {
                    _logger.LogWarning($"Tenant domain {request.Domain} already exists");
                    return OperationResult<int>.Fail(409, "Tenant domain already exists");
                }

                var tenant = new Tenant
                {
                    Name = request.Name,
                    Domain = request.Domain,
                    IsActive = true
                };

                _context.Tenants.Add(tenant);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Tenant created with id {tenant.Id}");

                var user = new Users
                {
                    TenantId = tenant.Id,
                    Email = request.AdminEmail,
                    PasswordHash =
        BCrypt.Net.BCrypt
            .HashPassword(
                request.AdminPassword),
                    IsActive = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Admin user created for tenant {tenant.Id}");

                var role = await _context.Roles
    .FirstAsync(x =>
        x.Name == "TenantAdmin");

                _context.UserRoles.Add(
                    new UserRoles
                    {
                        UserId = user.Id,
                        RoleId = role.Id
                    });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation($"Tenant {tenant.Id} created successfully with admin user and TenantAdmin role");
                return OperationResult<int>.SuccessResult(tenant.Id, "Tenant created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating tenant");
                return OperationResult<int>.Fail(500, "An error occurred while creating the tenant");
            }
        }
        public async Task<OperationResult> UpdateAsync(int id, UpdateTenantRequest request)
        {
            try
            {
                _logger.LogInformation($"Updating tenant with id {id}");

                var tenant =
                    await _context.Tenants
                        .FirstOrDefaultAsync(x =>
                            x.Id == id);

                if (tenant is null)
                {
                    _logger.LogWarning($"Tenant with id {id} not found for update");
                    return OperationResult.Fail(404, "Tenant not found");
                }

                tenant.Name = request.Name;
                tenant.Domain = request.Domain;
                tenant.IsActive = request.IsActive;
                tenant.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Tenant {id} updated successfully");
                return OperationResult.SuccessResult("Tenant updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating tenant with id {id}");
                return OperationResult.Fail(500, "An error occurred while updating the tenant");
            }
        }
        public async Task<OperationResult> DisableAsync(int id)
        {
            try
            {
                _logger.LogInformation($"Disabling tenant with id {id}");

                var tenant =
                    await _context.Tenants
                        .FirstOrDefaultAsync(x =>
                            x.Id == id);

                if (tenant is null)
                {
                    _logger.LogWarning($"Tenant with id {id} not found for disable");
                    return OperationResult.Fail(404, "Tenant not found");
                }

                tenant.IsActive = false;
                tenant.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Tenant {id} disabled successfully");
                return OperationResult.SuccessResult("Tenant disabled successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error disabling tenant with id {id}");
                return OperationResult.Fail(500, "An error occurred while disabling the tenant");
            }
        }
    }
}
