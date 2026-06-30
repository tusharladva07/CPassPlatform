namespace TenantPaaSSystem.Domain.Entities
{
    public class Users
    {
        public int Id { get; set; }

        public int TenantId { get; set; }
        public Tenant Tenant { get; set; } = null!;
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public int FailedLoginAttempts { get; set; }

        public DateTime? LockedUntil { get; set; }
        public DateTime CreatedAt { get; set; }
         = DateTime.UtcNow;
        public bool IsDeleted { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public ICollection<UserRoles> UserRoles { get; set; }
            = new List<UserRoles>();

        public ICollection<RefreshTokens> RefreshTokens { get; set; }
            = new List<RefreshTokens>();
    }
}
