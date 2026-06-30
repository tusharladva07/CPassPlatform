using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.Templates
{
    public class CreateTemplateRequest
    {
        public string Name { get; set; }
      = string.Empty;

        public MessageChannel Channel { get; set; }

        public string Subject { get; set; }
            = string.Empty;

        public string Content { get; set; }
            = string.Empty;
    }
}
