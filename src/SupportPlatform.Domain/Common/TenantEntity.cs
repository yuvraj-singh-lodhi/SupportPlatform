namespace SupportPlatform.Domain.Common;

public abstract class TenantEntity : BaseEntity
{
    public Guid TenantId { get; protected set; }
    public bool IsDeleted { get; protected set; }
    public DateTime? DeletedAt { get; protected set; }

    public void SetTenant(Guid tenantId)
    {
        if (TenantId == Guid.Empty)
        {
            TenantId = tenantId;
        }
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        Touch();
    }
}
