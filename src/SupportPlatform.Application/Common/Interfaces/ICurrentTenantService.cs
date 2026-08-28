using SupportPlatform.Domain.Interfaces;
namespace SupportPlatform.Application.Common.Interfaces;

public interface ICurrentTenantService
{
    Guid TenantId { get; }
}
