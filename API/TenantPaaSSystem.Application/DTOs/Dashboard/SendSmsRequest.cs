namespace TenantPaaSSystem.Application.DTOs.Dashboard
{
    public class SendSmsRequest
    {
        public int ApplicationId { get; set; }

        public string To { get; set; }
            = string.Empty;

        public string Message { get; set; }
            = string.Empty;
    }
}
