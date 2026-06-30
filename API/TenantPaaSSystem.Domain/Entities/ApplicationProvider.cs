using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Domain.Entities
{
    public class ApplicationProvider
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        public Applications Application { get; set; }
            = null!;

        public int ProviderId { get; set; }

        public Provider Provider { get; set; }
            = null!;

        public MessageChannel Channel { get; set; }

        public bool IsDefault { get; set; }
    }
}
