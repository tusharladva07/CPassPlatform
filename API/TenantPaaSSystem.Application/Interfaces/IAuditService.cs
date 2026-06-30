using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IAuditService
    {
        Task LogMessageAsync(
       long messageId,
       MessageStatus status,
       string description);
    }
}
