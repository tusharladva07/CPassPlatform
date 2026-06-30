using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Persistence.Configurations
{
    public class ApplicationApiKeyConfiguration : IEntityTypeConfiguration<ApplicationApiKey>
    {
        public void Configure(EntityTypeBuilder<ApplicationApiKey> builder)
        {
            builder.ToTable("application_api_keys");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x => x.KeyPrefix)
          .HasMaxLength(20)
          .IsRequired();

            builder.Property(x => x.KeyHash)
                .IsRequired();

            builder.HasOne(x => x.Application)
                .WithMany()
                .HasForeignKey(x => x.ApplicationId);
        }
    }
}
