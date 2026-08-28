using SupportPlatform.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using SupportPlatform.Application.Common.Interfaces;

namespace SupportPlatform.Infrastructure.Identity;

public class CurrentTenantService : ICurrentTenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentTenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid TenantId
    {
        get
        {
            var tenantClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("TenantId")?.Value;
            if (Guid.TryParse(tenantClaim, out var tenantId))
            {
                return tenantId;
            }

            var header = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].ToString();
            if (Guid.TryParse(header, out var headerTenantId))
            {
                return headerTenantId;
            }

            return Guid.Empty;
        }
    }
}
