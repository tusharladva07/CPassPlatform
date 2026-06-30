using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.Messages
{
    public class MessageLogResponse
    {
        public MessageStatus Status { get; set; }

        public string Description { get; set; }
            = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
