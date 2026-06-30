namespace TenantPaaSSystem.Domain.Entities
{
    public class ContactList
    {
        public int Id { get; set; }

        public int TenantId { get; set; }

        public string Name { get; set; }
            = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public ICollection<ContactListMember>
            Members
        { get; set; }
            = [];
    }
}
