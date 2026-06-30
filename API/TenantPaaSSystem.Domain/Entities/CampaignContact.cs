namespace TenantPaaSSystem.Domain.Entities
{
    public class CampaignContact
    {
        public long Id { get; set; }

        public long CampaignId { get; set; }

        public Campaign Campaign { get; set; } = null!;

        public long ContactId { get; set; }

        public Contact Contact { get; set; } = null!;

        public bool IsSent { get; set; }

        public DateTime? SentAt { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
