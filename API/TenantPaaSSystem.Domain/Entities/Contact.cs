namespace TenantPaaSSystem.Domain.Entities
{
    public class Contact
    {
        public long Id { get; set; }

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;

        public string Name { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string PhoneNumber { get; set; }
            = string.Empty;

        public string? Tags { get; set; }

        public bool IsActive { get; set; }
            = true;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<ContactListMember>ContactLists { get; set; }= new List<ContactListMember>();
        public ICollection<CampaignContact> CampaignContacts { get; set; }= new List<CampaignContact>();
    }
}
