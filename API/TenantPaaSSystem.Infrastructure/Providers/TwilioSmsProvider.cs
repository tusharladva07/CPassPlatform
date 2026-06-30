using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TenantPaaSSystem.Application.Interfaces.Encryption;
using TenantPaaSSystem.Application.Interfaces.Providers;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;
using TenantPaaSSystem.Infrastructure.Services.Encryption;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace TenantPaaSSystem.Infrastructure.Providers
{
    public class TwilioSmsProvider : IChannelProvider
    {
        private readonly ApplicationDbContext _context;
        private readonly IEncryptionService _encryptionService;

        private readonly ILogger<TwilioSmsProvider>
            _logger;

        public TwilioSmsProvider(
            ApplicationDbContext context, IEncryptionService encryptionService,
            ILogger<TwilioSmsProvider> logger)
        {
            _context = context;

            _logger = logger;
            _encryptionService = encryptionService;
        }

        public async Task<string> SendAsync(
     Message message,
     int providerId)
        {
            try
            {
                _logger.LogInformation(
                    "Starting SMS send. MessageId: {MessageId}",
                    message.Id);

                var provider =
                    await _context.Providers
                        .Include(x => x.Settings)
                        .FirstOrDefaultAsync(x =>
                            x.Id == providerId &&
                            x.IsActive);

                if (provider == null)
                {
                    throw new Exception(
                        "SMS provider not found.");
                }

                var settings =
                    provider.Settings
                        .ToDictionary(
                            x => x.Key.ToLower(),
                            x => x.Value);

                ValidateSettings(settings);

                var accountSid =
                    settings["account_sid"];

                var authToken = _encryptionService.Decrypt(
        settings["auth_token"]); ;

                var fromNumber =
                    settings["from_number"];

                TwilioClient.Init(
                    accountSid,
                    authToken);

                var result =
                    await MessageResource
                        .CreateAsync(
                            to: new PhoneNumber(
                                message.Recipient),

                            from: new PhoneNumber(
                                fromNumber),

                            body: message.Content);

                _logger.LogInformation(
                    "SMS sent successfully. Sid: {Sid}",
                    result.Sid);

                return result.Sid;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "SMS send failed. MessageId: {MessageId}",
                    message.Id);

                throw;
            }
        }
        private static void ValidateSettings(Dictionary<string, string> settings)
        {
            var requiredKeys = new[]
            {
        "account_sid",
        "auth_token",
        "from_number"
    };

            foreach (var key in requiredKeys)
            {
                if (!settings.ContainsKey(key) ||
                    string.IsNullOrWhiteSpace(
                        settings[key]))
                {
                    throw new Exception(
                        $"Provider setting '{key}' is missing.");
                }
            }
        }
    }
}
