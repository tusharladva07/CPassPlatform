using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.Templates
{
    public class TemplateResponse
    {
        public long Id { get; set; }

        public string Name { get; set; }
            = string.Empty;

        public MessageChannel Channel { get; set; }

        public string Subject { get; set; }
            = string.Empty;

        public string Content { get; set; }
            = string.Empty;

        public bool IsActive { get; set; }
    }
}
