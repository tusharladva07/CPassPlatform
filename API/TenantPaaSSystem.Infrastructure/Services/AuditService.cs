using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Domain.Enums;
using TenantPaaSSystem.Infrastructure.Persistence;


namespace TenantPaaSSystem.Application.Validators
{
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _context;

        private readonly ICurrentUserService _currentUser;

        public AuditService(
            ApplicationDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task LogMessageAsync(
            long messageId,
            MessageStatus status,
            string description)
        {
            var log = new MessageLogs
            {
                MessageId = messageId,

                Status = status,

                Description = description,

                UserId = _currentUser.UserId
            };

            _context.MessageLogs.Add(log);

            await _context.SaveChangesAsync();
        }
    }
}
