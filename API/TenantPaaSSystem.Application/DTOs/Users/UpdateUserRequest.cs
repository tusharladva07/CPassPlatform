namespace TenantPaaSSystem.Application.DTOs.Users
{
    public class UpdateUserRequest
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public List<int> RoleIds { get; set; } = new();
    }
}
