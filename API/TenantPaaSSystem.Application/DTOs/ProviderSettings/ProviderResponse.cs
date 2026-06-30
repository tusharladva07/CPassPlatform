using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Application.DTOs.ProviderSettings
{
    public class ProviderResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }
            = string.Empty;

        public ProviderType Type { get; set; }

        public bool IsActive { get; set; }

        public List<ProviderSettingDto> Settings
        { get; set; }
            = new();

        public DateTime CreatedAt { get; set; }
    }
}
