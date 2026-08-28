using SupportPlatform.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.TicketNumber).IsRequired().HasMaxLength(50);
        builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Description).IsRequired();
        builder.Property(t => t.Category).HasMaxLength(100);
        builder.Property(t => t.Sentiment).HasMaxLength(50);

        builder.HasIndex(t => new { t.TenantId, t.TicketNumber }).IsUnique();
        builder.HasIndex(t => t.TenantId);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.Priority);
        builder.HasIndex(t => t.AssignedAgentId);
        builder.HasIndex(t => t.CustomerId);
        builder.HasIndex(t => t.CreatedAt);

        builder.HasMany(t => t.Messages)
               .WithOne()
               .HasForeignKey(m => m.TicketId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Assignments)
               .WithOne()
               .HasForeignKey(a => a.TicketId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Tags)
               .WithOne()
               .HasForeignKey(tg => tg.TicketId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}
