using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Application.Interfaces.Providers;
using TenantPaaSSystem.Domain.Enums;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.BackgroundServices
{
    public class MessageProcessorService : BackgroundService
    {
        private readonly IMessageQueue
           _messageQueue;

        private readonly ILogger<
            MessageProcessorService>
            _logger;
        private readonly IServiceScopeFactory
    _scopeFactory;

        public MessageProcessorService(IServiceScopeFactory scopeFactory,
            IMessageQueue messageQueue,
            ILogger<MessageProcessorService> logger)
        {
            _messageQueue =
                messageQueue;

            _logger =
                logger;
            _scopeFactory = scopeFactory;
        }
        protected override async Task
                 ExecuteAsync(
                     CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Message Processor started.");

            while (!stoppingToken
                       .IsCancellationRequested)
            {
                try
                {
                    var message =
                        await _messageQueue
                            .DequeueAsync(
                                stoppingToken);

                    _logger.LogInformation(
                        "Processing Message {Id}",
                        message.Id);

                    using var scope =
                        _scopeFactory.CreateScope();

                    var context =
                        scope.ServiceProvider
                            .GetRequiredService<ApplicationDbContext>();

                    var providerResolver =
                        scope.ServiceProvider
                            .GetRequiredService<IProviderResolver>();

                    var auditService =
                        scope.ServiceProvider
                            .GetRequiredService<IAuditService>();

                    try
                    {
                        var dbMessage =
                            await context.Messages
                                .FirstAsync(x =>
                                    x.Id == message.Id);

                        dbMessage.Status =
                            MessageStatus.Processing;

                        await context.SaveChangesAsync();

                        await auditService.LogMessageAsync(
                            dbMessage.Id,
                            MessageStatus.Processing,
                            "Background processing started.");

                        var resolvedProvider =
                            await providerResolver.ResolveAsync(
                                dbMessage.ApplicationId,
                                dbMessage.Channel);

                        dbMessage.ProviderMessageId =
                            await resolvedProvider
                                .ChannelProvider
                                .SendAsync(
                                    dbMessage,
                                    resolvedProvider.ProviderId);

                        dbMessage.Status =
                            MessageStatus.Sent;

                        dbMessage.SentAt =
                            DateTime.UtcNow;

                        await context.SaveChangesAsync();

                        await auditService.LogMessageAsync(
                            dbMessage.Id,
                            MessageStatus.Sent,
                            "Message sent successfully.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Background processing failed.");

                        var dbMessage =
                            await context.Messages
                                .FirstOrDefaultAsync(x =>
                                    x.Id == message.Id);

                        if (dbMessage != null)
                        {
                            dbMessage.Status =
                                MessageStatus.Failed;

                            dbMessage.FailureReason =
                                ex.Message;

                            await context.SaveChangesAsync();

                            await auditService.LogMessageAsync(
                                dbMessage.Id,
                                MessageStatus.Failed,
                                ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Background processing failed.");
                }
            }
        }
        }
}
