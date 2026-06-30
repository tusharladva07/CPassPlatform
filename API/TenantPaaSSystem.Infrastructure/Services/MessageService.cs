using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TenantPaaSSystem.Application.DTOs.Dashboard;
using TenantPaaSSystem.Application.DTOs.Messages;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Application.Interfaces.Providers;
using TenantPaaSSystem.Application.Validators;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Domain.Enums;
using TenantPaaSSystem.Infrastructure.Persistence;
using TenantPaaSSystem.Infrastructure.Providers;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext _context;

        private readonly ITenantContext _tenantContext;
        private readonly IAuditService _auditService;
        private readonly IProviderResolver _providerResolver;
        private readonly ILogger<MessageService> _logger;
        private readonly IMessageQueue _messageQueue;

        public MessageService(
            ApplicationDbContext context,
            ITenantContext tenantContext,
            IAuditService auditService, IProviderFactory providerFactory, IMessageQueue messageQueue,
            IProviderResolver providerResolver, ILogger<MessageService> logger)
        {
            _context = context;
            _tenantContext = tenantContext;
            _auditService = auditService;
            _providerResolver = providerResolver;
            _logger = logger;
            _messageQueue = messageQueue;
        }

        public async Task<List<MessageResponse>>
            GetAllAsync()
        {
            return await _context.Messages.Include(p=>p.Application)
                .AsNoTracking()

                .Where(x =>
                    x.TenantId ==
                    _tenantContext.TenantId)

                .OrderByDescending(x =>
                    x.CreatedAt)

                .Select(x =>
                    new MessageResponse
                    {
                        Id = x.Id,

                        Channel = x.Channel,

                        Status = x.Status,

                        Recipient = x.Recipient,

                        Subject = x.Subject,

                        Content = x.Content,
                        Application = x.Application.Name,
                        FailureReason =
                            x.FailureReason,

                        CreatedAt =
                            x.CreatedAt,

                        SentAt =
                            x.SentAt
                    })
                .ToListAsync();
        }

        public async Task<MessageResponse?>
            GetByIdAsync(long id)
        {
            return await _context.Messages
                .AsNoTracking()

                .Where(x =>
                    x.Id == id &&
                    x.TenantId ==
                    _tenantContext.TenantId)

                .Select(x =>
                    new MessageResponse
                    {
                        Id = x.Id,

                        Channel = x.Channel,

                        Status = x.Status,

                        Recipient = x.Recipient,

                        Subject = x.Subject,

                        Content = x.Content,

                        FailureReason =
                            x.FailureReason,

                        CreatedAt =
                            x.CreatedAt,

                        SentAt =
                            x.SentAt
                    })
                .FirstOrDefaultAsync();
        }

        public async Task<long> SendEmailAsync(
            SendEmailRequest request)
        {
            var message = new Message
            {
                TenantId =
                    _tenantContext.TenantId,

                ApplicationId =
                    request.ApplicationId,

                Channel =
                    MessageChannel.Email,

                Status =
                    MessageStatus.Queued,

                Recipient =
                    request.To,

                Subject =
                    request.Subject,

                Content =
                    request.Body,

                SentAt =
                    DateTime.UtcNow
            };

            _context.Messages.Add(message);

            await _context.SaveChangesAsync();
            message.Status = MessageStatus.Processing;

            //await _context.SaveChangesAsync();

            //try
            //{
            //    var resolvedProvider =
            //        await _providerResolver.ResolveAsync(
            //            request.ApplicationId,
            //            MessageChannel.Email);

            //    message.ProviderMessageId =
            //        await resolvedProvider.ChannelProvider
            //            .SendAsync(
            //                message,
            //                resolvedProvider.ProviderId);

            //    message.Status = MessageStatus.Sent;

            //    message.SentAt = DateTime.UtcNow;

            //    await _auditService.LogMessageAsync(
            //        message.Id,
            //        MessageStatus.Sent,
            //        $"Email sent successfully via provider {resolvedProvider.ProviderId}");
            //}
            //catch (Exception ex)
            //{
            //    message.Status = MessageStatus.Failed;

            //    message.FailureReason = ex.Message;

            //    await _auditService.LogMessageAsync(
            //        message.Id,
            //        MessageStatus.Failed,
            //        ex.Message);

            //    _logger.LogError(
            //        ex,
            //        "Email sending failed. MessageId: {MessageId}",
            //        message.Id);

            //    throw;
            //}
            //finally
            //{
            //    await _context.SaveChangesAsync();
            //}
            //return message.Id;
            await _auditService.LogMessageAsync(
    message.Id,
    MessageStatus.Queued,
    "Email queued for processing.");

            await _messageQueue.QueueAsync(message);

            return message.Id;
        }

        public async Task<long> SendSmsAsync(
      SendSmsRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(
                    nameof(request));
            }

            if (string.IsNullOrWhiteSpace(
                request.To))
            {
                throw new Exception(
                    "Recipient number is required.");
            }

            if (string.IsNullOrWhiteSpace(
                request.Message))
            {
                throw new Exception(
                    "Message content is required.");
            }

            var message = new Message
            {
                TenantId =
                    _tenantContext.TenantId,

                ApplicationId =
                    request.ApplicationId,

                Channel =
                    MessageChannel.Sms,

                Status =
                    MessageStatus.Queued,

                Recipient =
                    request.To,

                Content =
                    request.Message
            };

            _context.Messages.Add(message);

            await _context.SaveChangesAsync();

            await _auditService.LogMessageAsync(
                message.Id,
                MessageStatus.Queued,
                "SMS queued for processing.");

            return message.Id;
        }
        public async Task<List<MessageLogResponse>>GetLogsAsync(long messageId)
        {
            return await _context.MessageLogs
                .AsNoTracking()
                .Where(x => x.MessageId == messageId)
                .OrderBy(x => x.CreatedAt)
                .Select(x => new MessageLogResponse
                {
                    Status = x.Status,

                    Description = x.Description,

                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();
        }
    }
}
