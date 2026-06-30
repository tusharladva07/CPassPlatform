using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Domain.Entities
{
    public class MessageTemplate
    {
        public long Id { get; set; }

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;

        public string Name { get; set; }
            = string.Empty;

        public MessageChannel Channel { get; set; }

        public string Subject { get; set; }
            = string.Empty;

        public string Content { get; set; }
            = string.Empty;

        public bool IsActive { get; set; }
            = true;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
