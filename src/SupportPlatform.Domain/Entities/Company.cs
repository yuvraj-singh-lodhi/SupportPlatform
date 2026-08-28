using SupportPlatform.Domain.Common;

namespace SupportPlatform.Domain.Entities;

public class Company : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string EmailDomain { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    private Company() { }

    public static Company Create(string name, string emailDomain)
    {
        return new Company
        {
            Id = Guid.NewGuid(),
            Name = name,
            EmailDomain = emailDomain,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string emailDomain, bool isActive)
    {
        Name = name;
        EmailDomain = emailDomain;
        IsActive = isActive;
        Touch();
    }
}
