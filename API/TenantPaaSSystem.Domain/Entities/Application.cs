namespace TenantPaaSSystem.Domain.Entities
{
    public class Applications
    {
        public int Id { get; set; }

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Scopes { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public ICollection<Campaign> Campaign { get; set; }
        public ICollection<ApplicationProvider>ApplicationProviders { get; set; }= new List<ApplicationProvider>();
    }
}
