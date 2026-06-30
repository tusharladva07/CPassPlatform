namespace TenantPaaSSystem.Domain.Entities
{
    public class ProviderSetting
    {

        public int Id { get; set; }

        public int ProviderId { get; set; }

        public Provider Provider { get; set; } = null!;

        public string Key { get; set; }
            = string.Empty;

        public string Value { get; set; }
            = string.Empty;

        public bool IsSecret { get; set; }
    }
}
