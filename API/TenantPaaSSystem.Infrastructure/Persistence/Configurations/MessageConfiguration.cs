using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Infrastructure.Persistence.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
           
                builder.HasKey(x => x.Id);

                builder.Property(x => x.Recipient)
                    .HasMaxLength(200)
                    .IsRequired();

                builder.Property(x => x.Subject)
                    .HasMaxLength(500);

                builder.Property(x => x.Content)
                    .HasColumnType("text");

                builder.HasOne(x => x.Tenant)
                    .WithMany()
                    .HasForeignKey(x => x.TenantId);

                builder.HasOne(x => x.Application)
                    .WithMany()
                    .HasForeignKey(x => x.ApplicationId);
           
        }
    }
}
