using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using TenantPaaSSystem.Application.DTOs.ProviderSettings;
using TenantPaaSSystem.Application.Helper;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Application.Interfaces.Encryption;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Domain.Enums;
using TenantPaaSSystem.Infrastructure.Persistence;
using Twilio;
using Twilio.Rest.Api.V2010;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class ProviderService : IProviderService
    {
        private readonly ApplicationDbContext _context;

        private readonly ITenantContext _tenantContext;
        private readonly IEncryptionService _encryptionService;

        public ProviderService(
            ApplicationDbContext context, IEncryptionService encryptionService,
            ITenantContext tenantContext)
        {
            _context = context;
            _tenantContext = tenantContext;
            _encryptionService = encryptionService;
        }

        public async Task<int> CreateAsync(
            CreateProviderRequest request)
        {
            bool exists = await _context.Providers
                .AnyAsync(x =>
                    x.TenantId == _tenantContext.TenantId &&
                    x.Name == request.Name);

            if (exists)
            {
                throw new Exception(
                    "Provider already exists.");
            }

            var provider = new Provider
            {
                TenantId = _tenantContext.TenantId,
                Name = request.Name,
                Type = request.Type,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,

                Settings = request.Settings?
                    .Select(x => new ProviderSetting
                    {
                        Key = x.Key,
                        Value = IsSensitiveKey(x.Key)? _encryptionService.Encrypt(x.Value): x.Value,
                        IsSecret = x.IsSecret
                    })
                    .ToList()
                    ?? []
            };

            _ = _context.Providers.Add(provider);

            _ = await _context.SaveChangesAsync();

            return provider.Id;
        }

        public async Task DeleteAsync(
            int id)
        {
            var provider =
                await _context.Providers
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.TenantId ==
                        _tenantContext.TenantId);

            if (provider is null)
            {
                throw new Exception(
                    "Provider not found.");
            }

            provider.IsActive = false;

            provider.UpdatedAt =
                DateTime.UtcNow;

            _ = await _context.SaveChangesAsync();
        }

        public async Task<List<ProviderResponse>>
            GetAllAsync()
        {
            return await _context.Providers
                .AsNoTracking()

                .Where(x =>
                    x.TenantId ==
                    _tenantContext.TenantId)

                .OrderBy(x => x.Name)

                .Select(x =>
                    new ProviderResponse
                    {
                        Id = x.Id,

                        Name = x.Name,

                        Type = x.Type,

                        IsActive = x.IsActive,

                        CreatedAt = x.CreatedAt
                    })
                .ToListAsync();
        }

        public async Task<ProviderResponse?>
            GetByIdAsync(int id)
        {
            return await _context.Providers.Include(x => x.Settings)
                .AsNoTracking()

                .Where(x =>
                    x.Id == id &&
                    x.TenantId ==
                    _tenantContext.TenantId)

                .Select(x =>
                    new ProviderResponse
                    {
                        Id = x.Id,

                        Name = x.Name,

                        Type = x.Type,

                        IsActive = x.IsActive,

                        CreatedAt = x.CreatedAt,
                        Settings = x.Settings
                            .Select(s => new ProviderSettingDto
                            {
                                Key = s.Key,
                                Value = s.Value,
                                IsSecret = s.IsSecret
                            }).ToList()
                    })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> TestConnectionAsync(int id)
        {
            var provider =
                await _context.Providers
                    .Include(x => x.Settings)
                    .FirstOrDefaultAsync(x =>
                        x.Id == id);

            if (provider == null)
            {
                throw new Exception(
                    "Provider not found.");
            }

            try
            {
                switch (provider.Type)
                {
                    case ProviderType.Email:

                        await TestSmtpConnectionAsync(
                            provider);

                        break;

                    case ProviderType.Sms:

                        await TestTwilioConnectionAsync(
                            provider);

                        break;

                    default:

                        throw new Exception(
                            $"Provider type '{provider.Type}' is not supported.");
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Connection test failed: {ex.Message}",
                    ex);
            }
        }
        private static bool IsSensitiveKey(
    string key)
        {
            var sensitiveKeys =
                new[]
                {
            "password",
            "auth_token",
            "api_key",
            "secret",
            "secret_key"
                };

            return sensitiveKeys
                .Contains(
                    key.ToLower());
        }
        private async Task TestSmtpConnectionAsync(
    Provider provider)
        {
            var settings =
                provider.Settings
                    .ToDictionary(
                        x => x.Key.ToLower(),
                        x => x.Value);

            Helper.ValidateSmtpSettings(settings);

            using var smtp =
                new SmtpClient();

            await smtp.ConnectAsync(
                settings["host"],
                int.Parse(settings["port"]),
                bool.Parse(settings["use_ssl"])
                    ? SecureSocketOptions.SslOnConnect
                    : SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                settings["username"],
                settings["password"]);

            await smtp.DisconnectAsync(true);
        }
        private async Task TestTwilioConnectionAsync(
    Provider provider)
        {
            var settings =
                provider.Settings
                    .ToDictionary(
                        x => x.Key.ToLower(),
                        x => x.Value);

            Helper.ValidateTwilioSettings(settings);

            string accountSid =
                settings["account_sid"];

            string authToken =
                settings["auth_token"];

            TwilioClient.Init(
                accountSid,
                authToken);

            var account =
                await AccountResource.FetchAsync(
                    pathSid: accountSid);

            if (account.Status !=
                AccountResource.StatusEnum.Active)
            {
                throw new Exception(
                    "Twilio account is not active.");
            }
        }


        public async Task UpdateAsync(
     int id,
     UpdateProviderRequest request)
        {
            var provider = await _context.Providers
                .Include(x => x.Settings)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId == _tenantContext.TenantId);

            if (provider is null)
            {
                throw new Exception("Provider not found.");
            }

            // Update provider fields
            provider.Name = request.Name;
            provider.IsActive = request.IsActive;
            provider.UpdatedAt = DateTime.UtcNow;

            // Remove old settings
            _context.ProviderSettings.RemoveRange(
                provider.Settings);

            // Add new settings
            var settings = request.Settings
                .Select(x => new ProviderSetting
                {
                    ProviderId = provider.Id,
                    Key = x.Key,
                    Value = IsSensitiveKey(x.Key) ? _encryptionService.Encrypt(x.Value) : x.Value,
                    IsSecret = x.IsSecret
                })
                .ToList();

            await _context.ProviderSettings.AddRangeAsync(
                settings);

            _ = await _context.SaveChangesAsync();
        }

    }
}
