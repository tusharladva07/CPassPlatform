using System.Data;

namespace TenantPaaSSystem.Domain.Entities
{
    public class UserRoles
    {
        public int UserId { get; set; }

        public Users User { get; set; }

        public int RoleId { get; set; }

        public Roles Role { get; set; }
    }
}
