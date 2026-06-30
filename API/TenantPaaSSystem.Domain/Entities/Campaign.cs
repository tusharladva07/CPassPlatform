using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Domain.Entities
{
    public class Campaign
    {
        public long Id { get; set; }

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;

        public int ApplicationId { get; set; }

        public Applications Application { get; set; } = null!;

        public long TemplateId { get; set; }

        public MessageTemplate Template { get; set; } = null!;

        public MessageChannel Channel { get; set; }

        public string Name { get; set; } = string.Empty;

        public CampaignStatus Status { get; set; }
            = CampaignStatus.Draft;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? ScheduledAt { get; set; }

        public DateTime? CompletedAt { get; set; }
        public ICollection<CampaignContact> CampaignContacts
        { get; set; }
     = new List<CampaignContact>();
    }
}
