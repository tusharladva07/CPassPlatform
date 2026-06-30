using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Persistence.Configurations
{
    public class ApplicationConfiguration
        : IEntityTypeConfiguration<Applications>
    {
        public void Configure(
            EntityTypeBuilder<Applications> builder)
        {
            builder.ToTable("applications");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Slug)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Scopes)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasIndex(x =>
                new
                {
                    x.TenantId,
                    x.Name
                })
                .IsUnique();
        }
    }
}
