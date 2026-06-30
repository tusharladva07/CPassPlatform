namespace TenantPaaSSystem.Application.DTOs.ProviderSettings
{
    public class UpdateProviderRequest
    {
        public string Name { get; set; }
      = string.Empty;

        public bool IsActive { get; set; }

        public List<ProviderSettingDto> Settings
        { get; set; }
            = new();
    }
}
