namespace TenantPaaSSystem.Application.DTOs.Contacts
{
    public class CreateContactRequest
    {
        public string Name { get; set; }
     = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string PhoneNumber { get; set; }
            = string.Empty;

        public string? Tags { get; set; }
    }
}
