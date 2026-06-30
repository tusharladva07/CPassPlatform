namespace TenantPaaSSystem.Application.DTOs.ProviderSettings
{
    public class ProviderSettingDto
    {
        public string Key { get; set; }
       = string.Empty;

        public string Value { get; set; }
            = string.Empty;

        public bool IsSecret { get; set; }
    }
}
