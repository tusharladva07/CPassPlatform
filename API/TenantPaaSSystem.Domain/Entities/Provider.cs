using TenantPaaSSystem.Domain.Enums;

namespace TenantPaaSSystem.Domain.Entities
{
    public class Provider
    {
        public int Id { get; set; }

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;

        public string Name { get; set; }
            = string.Empty;

        public ProviderType Type { get; set; }

        public bool IsActive { get; set; }= true;



        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
        public ICollection<ProviderSetting> Settings
        { get; set; }
       = new List<ProviderSetting>();
    }
}
