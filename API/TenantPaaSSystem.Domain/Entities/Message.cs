using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Domain.Entities
{
    public class Message
    {
        public long Id { get; set; }

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;

        public int ApplicationId { get; set; }

        public Applications Application { get; set; } = null!;

        public MessageChannel Channel { get; set; }

        public MessageStatus Status { get; set; }

        public string Recipient { get; set; }
            = string.Empty;

        public string Subject { get; set; }
            = string.Empty;

        public string Content { get; set; }
            = string.Empty;

        public string? ProviderMessageId { get; set; }

        public string? FailureReason { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? SentAt { get; set; }
        public ICollection<MessageLogs> Logs { get; set; }= new List<MessageLogs>();

    }
}
