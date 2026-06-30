using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Persistence.Configurations
{
    public class ApplicationProviderConfiguration : IEntityTypeConfiguration<ApplicationProvider>
    {
        public void Configure(EntityTypeBuilder<ApplicationProvider> builder)
        {

            builder.HasKey(x => x.Id);

            builder
                .HasOne(x => x.Application)
                .WithMany(x => x.ApplicationProviders)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(x => x.Provider)
                .WithMany()
                .HasForeignKey(x => x.ProviderId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
