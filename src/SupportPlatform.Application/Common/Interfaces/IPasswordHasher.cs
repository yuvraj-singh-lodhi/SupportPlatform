using SupportPlatform.Domain.Interfaces;
namespace SupportPlatform.Application.Common.Interfaces;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}
