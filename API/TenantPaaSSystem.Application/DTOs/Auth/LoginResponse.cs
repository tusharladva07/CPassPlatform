namespace TenantPaaSSystem.Application.DTOs.Auth
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }

        public int ExpiresIn { get; set; }

        public UserDto User { get; set; }
    }
}
