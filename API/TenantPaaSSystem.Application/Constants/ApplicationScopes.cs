namespace TenantPaaSSystem.Application.Constants
{
    public static class ApplicationScopes
    {
        public const string SmsSend = "sms:send";

        public const string EmailSend = "email:send";

        public const string WhatsappSend = "whatsapp:send";

        public const string ReportsRead = "reports:read";

        public const string ApiKeysManage = "apikeys:manage";

        public static readonly HashSet<string> All =
   [
       SmsSend,
        EmailSend,
        WhatsappSend,
        ReportsRead,
        ApiKeysManage
   ];
    }
}
