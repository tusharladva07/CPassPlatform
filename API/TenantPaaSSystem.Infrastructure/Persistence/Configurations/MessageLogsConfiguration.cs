using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantPaaSSystem.Domain.Entities;

namespace CPaaS.Infrastructure.Persistence.Configurations;

public class MessageLogsConfiguration: IEntityTypeConfiguration<MessageLogs>
{
    public void Configure(EntityTypeBuilder<MessageLogs> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.HasOne(x => x.Message)
            .WithMany(x => x.Logs)
            .HasForeignKey(x => x.MessageId);
    }
}