namespace TenantPaaSSystem.Domain.Entities
{
    public class ContactListMember
    {
        public int ContactListId { get; set; }

        public ContactList ContactList { get; set; }
            = null!;

        public long ContactId { get; set; }

        public Contact Contact { get; set; }
            = null!;
    }
}
