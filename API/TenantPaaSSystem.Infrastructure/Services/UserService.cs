using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.DTOs.Users;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITenantContext _tenantContext;

        public UserService(
            ApplicationDbContext context,
            ITenantContext tenantContext)
        {
            _context = context;
            _tenantContext = tenantContext;
        }

        public async Task<List<UserResponse>> GetAllAsync()
        {
            return await _context.Users
                .AsNoTracking()

                .Where(x =>
                    x.TenantId == _tenantContext.TenantId &&
                    !x.IsDeleted)

                .Select(x => new UserResponse
                {
                    Id = x.Id,

                    FirstName = x.FirstName,

                    LastName = x.LastName,

                    Email = x.Email,

                    IsActive = x.IsActive,

                    CreatedAt = x.CreatedAt,

                    Roles = x.UserRoles
                        .Select(r => r.Role.Name)
                        .ToList()
                })
                .ToListAsync();
        }
        public async Task<UserResponse?> GetByIdAsync(
    int id)
        {
            return await _context.Users
                .AsNoTracking()

                .Where(x =>
                    x.Id == id &&
                    x.TenantId == _tenantContext.TenantId &&
                    !x.IsDeleted)

                .Select(x => new UserResponse
                {
                    Id = x.Id,

                    FirstName = x.FirstName,

                    LastName = x.LastName,

                    Email = x.Email,

                    IsActive = x.IsActive,

                    CreatedAt = x.CreatedAt,
                    RoleIds = x.UserRoles
                        .Select(r => r.Role.Id)
                        .ToList(),
                    Roles = x.UserRoles
                        .Select(r => r.Role.Name)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<int> CreateAsync(
            CreateUserRequest request)
        {
            var exists = await _context.Users
                .AnyAsync(x =>
                    x.Email == request.Email &&
                    !x.IsDeleted);

            if (exists)
            {
                throw new Exception(
                    "User already exists.");
            }

            var user = new Users
            {
                TenantId = _tenantContext.TenantId,

                FirstName = request.FirstName,

                LastName = request.LastName,

                Email = request.Email,

                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(
                        request.Password),

                IsActive = true,

                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            foreach (var roleId in request.RoleIds)
            {
                _context.UserRoles.Add(
                    new UserRoles
                    {
                        UserId = user.Id,
                        RoleId = roleId
                    });
            }

            await _context.SaveChangesAsync();

            return user.Id;
        }
        public async Task UpdateAsync(
    int id,
    UpdateUserRequest request)
        {
            var user = await _context.Users
                .Include(x => x.UserRoles)

                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId == _tenantContext.TenantId &&
                    !x.IsDeleted);

            if (user is null)
            {
                throw new Exception(
                    "User not found.");
            }

            user.FirstName = request.FirstName;

            user.LastName = request.LastName;

            user.UpdatedAt = DateTime.UtcNow;

            _context.UserRoles.RemoveRange(
                user.UserRoles);

            foreach (var roleId in request.RoleIds)
            {
                user.UserRoles.Add(
                    new UserRoles
                    {
                        RoleId = roleId
                    });
            }

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(
    int id)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId == _tenantContext.TenantId &&
                    !x.IsDeleted);

            if (user is null)
            {
                throw new Exception(
                    "User not found.");
            }

            user.IsDeleted = true;

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
        public async Task<List<RoleResponse>> GetRolesAsync()
        {
            return await _context.Roles
                .AsNoTracking()
                .Select(x => new RoleResponse
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync();
        }
    }
}
