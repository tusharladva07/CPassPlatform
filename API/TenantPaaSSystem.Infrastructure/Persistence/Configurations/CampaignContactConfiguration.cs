using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Persistence.Configurations;

public class CampaignContactConfiguration
    : IEntityTypeConfiguration<CampaignContact>
{
    public void Configure(
        EntityTypeBuilder<CampaignContact> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Campaign)
            .WithMany(x => x.CampaignContacts)
            .HasForeignKey(x => x.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Contact)
            .WithMany(x => x.CampaignContacts)
            .HasForeignKey(x => x.ContactId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}