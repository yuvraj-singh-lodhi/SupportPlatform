using SupportPlatform.Domain.Interfaces;
namespace SupportPlatform.Application.Dtos;

public record RegisterRequest(
    string CompanyName,
    string CompanyEmailDomain,
    string Email,
    string Password,
    string FirstName,
    string LastName
);

public record LoginRequest(
    string Email,
    string Password
);

public record RefreshTokenRequest(
    string RefreshToken
);

public record AuthResponse(
    Guid UserId,
    Guid TenantId,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    string AccessToken,
    string RefreshToken,
    DateTime RefreshTokenExpiry
);
