using SupportPlatform.Domain.Common;

namespace SupportPlatform.Domain.Entities;

public class Customer : TenantEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? CompanyName { get; private set; }
    public string? Notes { get; private set; }

    private Customer() { }

    public static Customer Create(Guid tenantId, string name, string email, string? phone = null, string? companyName = null, string? notes = null)
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = email.ToLowerInvariant(),
            Phone = phone,
            CompanyName = companyName,
            Notes = notes,
            CreatedAt = DateTime.UtcNow
        };
        customer.SetTenant(tenantId);
        return customer;
    }

    public void Update(string name, string email, string? phone, string? companyName, string? notes)
    {
        Name = name;
        Email = email.ToLowerInvariant();
        Phone = phone;
        CompanyName = companyName;
        Notes = notes;
        Touch();
    }
}
