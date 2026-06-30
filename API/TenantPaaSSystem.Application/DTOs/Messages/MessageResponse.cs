using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.Messages
{
    public class MessageResponse
    {
        public long Id { get; set; }

        public MessageChannel Channel { get; set; }

        public MessageStatus Status { get; set; }

        public string Recipient { get; set; }
            = string.Empty;

        public string Subject { get; set; }
            = string.Empty;

        public string Content { get; set; }
            = string.Empty;

        public string? Application { get; set; }
        public string? FailureReason { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? SentAt { get; set; }
    }
}
