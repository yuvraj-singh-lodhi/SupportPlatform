using SupportPlatform.Domain.Interfaces;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Application.Common.Interfaces;

public record JwtTokenResult(string AccessToken, string RefreshToken, DateTime RefreshTokenExpiry);

public interface IJwtTokenGenerator
{
    JwtTokenResult GenerateToken(User user);
}
