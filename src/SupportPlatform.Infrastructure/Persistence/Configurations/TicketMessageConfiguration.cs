using SupportPlatform.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Infrastructure.Persistence.Configurations;

public class TicketMessageConfiguration : IEntityTypeConfiguration<TicketMessage>
{
    public void Configure(EntityTypeBuilder<TicketMessage> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.SenderEmail).IsRequired().HasMaxLength(256);
        builder.Property(m => m.SenderName).IsRequired().HasMaxLength(150);
        builder.Property(m => m.Body).IsRequired();

        builder.HasIndex(m => m.TicketId);
        builder.HasIndex(m => m.TenantId);

        builder.HasMany(m => m.Attachments)
               .WithOne()
               .HasForeignKey(a => a.TicketMessageId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
