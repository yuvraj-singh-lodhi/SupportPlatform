using SupportPlatform.Domain.Common;

namespace SupportPlatform.Domain.Entities;

public class TicketAttachment : TenantEntity
{
    public Guid TicketMessageId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string FileUrl { get; private set; } = string.Empty;
    public long FileSizeBytes { get; private set; }
    public string ContentType { get; private set; } = string.Empty;

    private TicketAttachment() { }

    public static TicketAttachment Create(Guid tenantId, Guid messageId, string fileName, string fileUrl, long fileSizeBytes, string contentType)
    {
        var attachment = new TicketAttachment
        {
            Id = Guid.NewGuid(),
            TicketMessageId = messageId,
            FileName = fileName,
            FileUrl = fileUrl,
            FileSizeBytes = fileSizeBytes,
            ContentType = contentType,
            CreatedAt = DateTime.UtcNow
        };
        attachment.SetTenant(tenantId);
        return attachment;
    }
}
