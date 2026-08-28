using SupportPlatform.Domain.Common;

namespace SupportPlatform.Domain.Entities;

public class TicketAssignment : TenantEntity
{
    public Guid TicketId { get; private set; }
    public Guid AssignedByUserId { get; private set; }
    public Guid AssignedToUserId { get; private set; }
    public DateTime AssignedAt { get; private set; }
    public string? Reason { get; private set; }

    private TicketAssignment() { }

    public static TicketAssignment Create(Guid tenantId, Guid ticketId, Guid assignedByUserId, Guid assignedToUserId, string? reason)
    {
        var assignment = new TicketAssignment
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            AssignedByUserId = assignedByUserId,
            AssignedToUserId = assignedToUserId,
            AssignedAt = DateTime.UtcNow,
            Reason = reason,
            CreatedAt = DateTime.UtcNow
        };
        assignment.SetTenant(tenantId);
        return assignment;
    }
}
