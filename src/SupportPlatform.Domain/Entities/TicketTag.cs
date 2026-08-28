using SupportPlatform.Domain.Common;

namespace SupportPlatform.Domain.Entities;

public class TicketTag : TenantEntity
{
    public Guid TicketId { get; private set; }
    public string TagName { get; private set; } = string.Empty;

    private TicketTag() { }

    public static TicketTag Create(Guid tenantId, Guid ticketId, string tagName)
    {
        var tag = new TicketTag
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            TagName = tagName.Trim().ToLowerInvariant(),
            CreatedAt = DateTime.UtcNow
        };
        tag.SetTenant(tenantId);
        return tag;
    }
}
