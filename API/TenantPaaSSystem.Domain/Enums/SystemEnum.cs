namespace TenantPaaSSystem.Domain.Enums
{
    public enum MessageChannel
    {
        Email = 1,
        Sms = 2,
        WhatsApp = 3,
        PushNotification = 4
    }
    public enum MessageStatus
    {
        Queued = 1,
        Processing = 2,
        Sent = 3,
        Failed = 4
    }
    public enum ProviderType
    {
        Email = 1,
        Sms = 2,
        WhatsApp = 3,
        PushNotification = 4
    }
}
