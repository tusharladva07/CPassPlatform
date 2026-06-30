using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Persistence
{
    public class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (context.Roles.Any())
                return;

            // Create Tenant
            var tenant = new Tenant
            {
                Name = "Demo Tenant",
                Domain = "system.local",
                IsActive = true
            };

            // Create Roles
            var superAdminRole = new Roles
            {
                Id=7,
                Name = "SuperAdmin"
            };

            var tenantAdminRole = new Roles
            {
                Id = 8,
                Name = "TenantAdmin"
            };

            var developerRole = new Roles
            {
                Id = 9,
                Name = "Developer"
            };

            // Create User
            var user = new Users
            {
                FirstName = "Admin",
                LastName = "tenant",
                Tenant = tenant,
                Email = "admin@demo.com",
                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword("Admin@123")
            };

            var userRole = new UserRoles
            {
                User = user,
                Role = tenantAdminRole
            };

            context.Tenants.Add(tenant);

            context.Roles.AddRange(
                superAdminRole,
                tenantAdminRole,
                developerRole);

            context.Users.Add(user);

            context.UserRoles.Add(userRole);

            await context.SaveChangesAsync();
        }
    }
}
