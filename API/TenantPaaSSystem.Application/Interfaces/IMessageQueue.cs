using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Application.Interfaces
{
        public interface IMessageQueue
        {
            ValueTask QueueAsync(
                Message message);

            ValueTask<Message> DequeueAsync(
                CancellationToken cancellationToken);
        }
}
