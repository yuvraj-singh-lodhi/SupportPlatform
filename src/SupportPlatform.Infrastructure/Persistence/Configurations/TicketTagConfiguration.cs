using SupportPlatform.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Infrastructure.Persistence.Configurations;

public class TicketTagConfiguration : IEntityTypeConfiguration<TicketTag>
{
    public void Configure(EntityTypeBuilder<TicketTag> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.TagName).IsRequired().HasMaxLength(50);

        builder.HasIndex(t => new { t.TicketId, t.TagName }).IsUnique();
    }
}
