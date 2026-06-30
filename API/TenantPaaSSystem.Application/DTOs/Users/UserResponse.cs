namespace TenantPaaSSystem.Application.DTOs.Users
{
    public class UserResponse
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public List<int> RoleIds { get; set; } = new();
        public List<string> Roles { get; set; } = new();

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
