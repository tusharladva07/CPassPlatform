using Microsoft.EntityFrameworkCore;
using TenantPaaSSystem.Application.Interfaces.Providers;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Infrastructure.Providers
{
    public class ProviderFactory : IProviderFactory
    {
        private readonly SmtpEmailProvider
     _emailProvider;

        private readonly TwilioSmsProvider
            _smsProvider;

        public ProviderFactory(
            SmtpEmailProvider emailProvider,
            TwilioSmsProvider smsProvider)
        {
            _emailProvider =
                emailProvider;

            _smsProvider =
                smsProvider;
        }

        public IChannelProvider GetProvider(
                Provider provider)
        {
            return provider.Type switch
            {
                ProviderType.Email =>
                    _emailProvider,

                ProviderType.Sms =>
                    _smsProvider,

                _ => throw new NotSupportedException()
            };

        }

 
    }
}
