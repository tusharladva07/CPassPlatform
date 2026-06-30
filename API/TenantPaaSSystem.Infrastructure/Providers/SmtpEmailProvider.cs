using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MimeKit;
using TenantPaaSSystem.Application.Interfaces.Encryption;
using TenantPaaSSystem.Application.Interfaces.Providers;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Domain.Enums;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Providers
{
    public class SmtpEmailProvider : IChannelProvider
    {
        private readonly ApplicationDbContext _context;

        private readonly ILogger<SmtpEmailProvider> _logger;
        private readonly IEncryptionService _encryptionService;


        public SmtpEmailProvider(IEncryptionService encryptionService,
            ApplicationDbContext context, ILogger<SmtpEmailProvider> logger)
        {
            _context = context;
            _logger = logger;
            _encryptionService = encryptionService; 
        }  
        public async Task<string> SendAsync(Message message,int providerId)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            try
            {
                _logger.LogInformation(
                    "Starting SMTP send. MessageId: {MessageId}, ProviderId: {ProviderId}",
                    message.Id,
                    providerId);

                var provider =
                    await _context.Providers
                        .Include(x => x.Settings)
                        .FirstOrDefaultAsync(x =>
                            x.Id == providerId &&
                            x.IsActive);

                if (provider == null)
                {
                    throw new Exception(
                        $"Provider {providerId} not found or inactive.");
                }

                var settings =
                    provider.Settings
                        .ToDictionary(
                            x => x.Key.ToLower(),
                            x => x.Value);

                ValidateSettings(settings);

                var host = settings["host"];

                var port = int.Parse(settings["port"]);

                var username = settings["username"];

                var password = _encryptionService.Decrypt(settings["password"]); ;

                var fromEmail = settings["from_email"];

                var useSsl = bool.Parse(settings["use_ssl"]);

                var email = new MimeMessage();

                email.From.Add(
                    MailboxAddress.Parse(fromEmail));

                email.To.Add(
                    MailboxAddress.Parse(message.Recipient));

                email.Subject = message.Subject;

                email.Body = new TextPart("html")
                {
                    Text = message.Content
                };

                using var smtp = new SmtpClient();

                _logger.LogInformation(
                    "Connecting to SMTP host {Host}:{Port}",
                    host,
                    port);

                await smtp.ConnectAsync(
                    host,
                    port,
                    useSsl
                        ? SecureSocketOptions.SslOnConnect
                        : SecureSocketOptions.StartTls);

                _logger.LogInformation(
                    "Authenticating SMTP user {User}",
                    username);

                await smtp.AuthenticateAsync(
                    username,
                    password);

                await smtp.SendAsync(email);

                await smtp.DisconnectAsync(true);

                _logger.LogInformation(
                    "Email sent successfully. MessageId: {MessageId}",
                    message.Id);

                return email.MessageId
                       ?? Guid.NewGuid().ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "SMTP send failed. MessageId: {MessageId}, ProviderId: {ProviderId}",
                    message.Id,
                    providerId);

                throw;
            }
        }
        private static void ValidateSettings(
    Dictionary<string, string> settings)
        {
            var requiredKeys = new[]
            {
        "host",
        "port",
        "username",
        "password",
        "from_email",
        "use_ssl"
    };

            foreach (var key in requiredKeys)
            {
                if (!settings.ContainsKey(key) ||
                    string.IsNullOrWhiteSpace(settings[key]))
                {
                    throw new Exception(
                        $"Provider setting '{key}' is missing.");
                }
            }
        }
    }
}
