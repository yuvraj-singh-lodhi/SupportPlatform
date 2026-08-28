using SupportPlatform.Domain.Interfaces;
namespace SupportPlatform.Application.Dtos;

public record CustomerDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string Email,
    string? Phone,
    string? CompanyName,
    string? Notes,
    DateTime CreatedAt
);

public record CreateCustomerRequest(
    string Name,
    string Email,
    string? Phone,
    string? CompanyName,
    string? Notes
);

public record UpdateCustomerRequest(
    string Name,
    string Email,
    string? Phone,
    string? CompanyName,
    string? Notes
);
