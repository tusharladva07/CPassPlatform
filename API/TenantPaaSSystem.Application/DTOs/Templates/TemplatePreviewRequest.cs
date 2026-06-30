namespace TenantPaaSSystem.Application.DTOs.Templates
{
    public class TemplatePreviewRequest
    {
        public int TemplateId { get; set; }

        public long? ContactId { get; set; }

        public Dictionary<string, string> Variables
        { get; set; } = [];
    }
}
