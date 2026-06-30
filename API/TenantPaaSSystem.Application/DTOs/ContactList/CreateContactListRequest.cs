namespace TenantPaaSSystem.Application.DTOs.ContactList
{
    public class CreateContactListRequest
    {
        public string Name { get; set; }
            = string.Empty;

        public string? Description { get; set; }

        public List<int> ContactIds { get; set; }
            = [];
    }
}
