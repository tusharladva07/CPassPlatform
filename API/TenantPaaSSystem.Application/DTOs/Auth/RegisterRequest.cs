namespace TenantPaaSSystem.Application.DTOs.Auth
{
    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public int TenantId { get; set; }

        public int RoleId { get; set; }
    }
}
