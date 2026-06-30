using System.Threading.Channels;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class MessageQueue: IMessageQueue
    {
        private readonly Channel<Message>
          _queue =
              Channel.CreateUnbounded<Message>();

        public async ValueTask QueueAsync(
            Message message)
        {
            await _queue.Writer
                .WriteAsync(message);
        }

        public async ValueTask<Message>
            DequeueAsync(
                CancellationToken cancellationToken)
        {
            return await _queue.Reader
                .ReadAsync(cancellationToken);
        }
    }
}
