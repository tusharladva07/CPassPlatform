using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.Campaigns
{
    public class CampaignResponse
    {
        public long Id { get; set; }

        public string Name { get; set; }
            = string.Empty;

        public string TemplateName { get; set; }
            = string.Empty;

        public int TotalContacts { get; set; }

        public CampaignStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
