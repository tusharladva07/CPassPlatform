namespace TenantPaaSSystem.Application.DTOs.ContactList
{
    public class ContactListResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }
            = string.Empty;

        public string? Description { get; set; }

        public int TotalContacts { get; set; }
    }
}
