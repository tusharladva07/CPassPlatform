namespace TenantPaaSSystem.Application.Interfaces
{
    public interface ICurrentUserService
    {
        int UserId { get; }

        int TenantId { get; }

        string Email { get; }

        List<string> Roles { get; }

        bool IsAuthenticated { get; }
    }
}
