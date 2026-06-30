using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.ProviderSettings
{
    public class CreateProviderRequest
    {
        public string Name { get; set; }
      = string.Empty;

        public ProviderType Type { get; set; }

        public List<ProviderSettingDto> Settings
        { get; set; }
            = new();
    }
}
