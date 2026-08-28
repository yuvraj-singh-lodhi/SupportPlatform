using SupportPlatform.Domain.Common;

namespace SupportPlatform.Domain.Entities;

public class TicketMessage : TenantEntity
{
    public Guid TicketId { get; private set; }
    public string SenderEmail { get; private set; } = string.Empty;
    public string SenderName { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public bool IsInternalNote { get; private set; }
    public string? ExternalMessageId { get; private set; }

    private readonly List<TicketAttachment> _attachments = new();
    public IReadOnlyCollection<TicketAttachment> Attachments => _attachments.AsReadOnly();

    private TicketMessage() { }

    public static TicketMessage Create(
        Guid tenantId,
        Guid ticketId,
        string senderEmail,
        string senderName,
        string body,
        bool isInternalNote = false,
        string? externalMessageId = null)
    {
        var message = new TicketMessage
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            SenderEmail = senderEmail,
            SenderName = senderName,
            Body = body,
            IsInternalNote = isInternalNote,
            ExternalMessageId = externalMessageId,
            CreatedAt = DateTime.UtcNow
        };
        message.SetTenant(tenantId);
        return message;
    }

    public void AddAttachment(TicketAttachment attachment)
    {
        _attachments.Add(attachment);
    }
}
