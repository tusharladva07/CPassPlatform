using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TenantPaaSSystem.Application.Interfaces;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class CurrentUserService:ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        private ClaimsPrincipal? User =>
       _httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated ?? false;

        public int UserId =>
            int.Parse(
                User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? "0");

        public int TenantId =>
            int.Parse(
                User?.FindFirst("tenant_id")?.Value
                ?? "0");

        public string Email =>
            User?.FindFirst(ClaimTypes.Email)?.Value
            ?? string.Empty;

        public List<string> Roles =>
            User?
                .FindAll(ClaimTypes.Role)
                .Select(x => x.Value)
                .ToList()
            ?? new List<string>();
    }
}
