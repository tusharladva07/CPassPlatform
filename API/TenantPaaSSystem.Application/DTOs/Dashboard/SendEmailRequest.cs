namespace TenantPaaSSystem.Application.DTOs.Dashboard
{
    public class SendEmailRequest
    {
        public int ApplicationId { get; set; }

        public string To { get; set; }
            = string.Empty;

        public string Subject { get; set; }
            = string.Empty;

        public string Body { get; set; }
            = string.Empty;
    }
}
