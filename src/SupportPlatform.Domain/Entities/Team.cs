using SupportPlatform.Domain.Common;

namespace SupportPlatform.Domain.Entities;

public class Team : TenantEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    private Team() { }

    public static Team Create(Guid tenantId, string name, string description)
    {
        var team = new Team
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };
        team.SetTenant(tenantId);
        return team;
    }
}
