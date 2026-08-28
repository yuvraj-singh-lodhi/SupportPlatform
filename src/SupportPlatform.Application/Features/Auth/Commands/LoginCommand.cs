using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;
using SupportPlatform.Domain.Interfaces;

namespace SupportPlatform.Application.Features.Auth.Commands;

public record LoginCommand(LoginRequest Request) : IRequest<Result<AuthResponse>>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IRepository<User> _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public LoginCommandHandler(
        IRepository<User> userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var targetEmail = request.Email.Trim().ToLowerInvariant();

        var users = await _userRepository.ListAsync(u => u.IsActive, cancellationToken);
        var user = users.FirstOrDefault(u => u.Email.Equals(targetEmail, StringComparison.OrdinalIgnoreCase));

        if (user == null)
        {
            return Result.Failure<AuthResponse>(new Error("Auth.InvalidCredentials", "User not found"));
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result.Failure<AuthResponse>(new Error("Auth.InvalidCredentials", "Invalid password"));
        }

        var tokenResult = _tokenGenerator.GenerateToken(user);
        user.SetRefreshToken(tokenResult.RefreshToken, tokenResult.RefreshTokenExpiry);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new AuthResponse(
            user.Id,
            user.TenantId,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Role.ToString(),
            tokenResult.AccessToken,
            tokenResult.RefreshToken,
            tokenResult.RefreshTokenExpiry
        );

        return Result.Success(response);
    }
}
