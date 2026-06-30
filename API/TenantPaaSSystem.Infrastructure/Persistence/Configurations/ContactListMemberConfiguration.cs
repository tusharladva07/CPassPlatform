using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Persistence.Configurations;

public class ContactListMemberConfiguration
    : IEntityTypeConfiguration<ContactListMember>
{
    public void Configure(
        EntityTypeBuilder<ContactListMember> builder)
    {
        builder.HasKey(x =>
            new
            {
                x.ContactListId,
                x.ContactId
            });

        builder.HasOne(x => x.ContactList)
            .WithMany(x => x.Members)
            .HasForeignKey(x => x.ContactListId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Contact)
            .WithMany(x => x.ContactLists)
            .HasForeignKey(x => x.ContactId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}