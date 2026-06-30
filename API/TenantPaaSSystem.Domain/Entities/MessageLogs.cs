using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Domain.Entities
{
    public class MessageLogs
    {
        public long Id { get; set; }

        public long MessageId { get; set; }

        public Message Message { get; set; } = null!;

        public MessageStatus Status { get; set; }

        public string? Description { get; set; }
        public int? UserId { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }
}
