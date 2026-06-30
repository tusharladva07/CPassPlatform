using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.Campaigns
{
    public class CreateCampaignRequest
    {
        public string Name { get; set; }
            = string.Empty;

        public int ApplicationId { get; set; }

        public long TemplateId { get; set; }

        public MessageChannel Channel { get; set; }

        public List<long> ContactIds { get; set; }
            = new();
    }
}
