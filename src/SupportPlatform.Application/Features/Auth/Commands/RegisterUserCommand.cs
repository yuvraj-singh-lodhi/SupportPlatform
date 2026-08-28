using SupportPlatform.Domain.Interfaces;
using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;
using SupportPlatform.Domain.Enums;

namespace SupportPlatform.Application.Features.Auth.Commands;

public record RegisterUserCommand(RegisterRequest Request) : IRequest<Result<AuthResponse>>;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<AuthResponse>>
{
    private readonly IRepository<Company> _companyRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(
        IRepository<Company> companyRepository,
        IRepository<User> userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var existingUsers = await _userRepository.ListAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken);
        if (existingUsers.Any())
        {
            return Result.Failure<AuthResponse>(new Error("Auth.DuplicateEmail", "User with this email already exists"));
        }

        var company = Company.Create(request.CompanyName, request.CompanyEmailDomain);
        await _companyRepository.AddAsync(company, cancellationToken);

        var hashedPassword = _passwordHasher.HashPassword(request.Password);
        var user = User.Create(company.Id, request.Email, hashedPassword, request.FirstName, request.LastName, UserRole.Admin);

        var tokenResult = _tokenGenerator.GenerateToken(user);
        user.SetRefreshToken(tokenResult.RefreshToken, tokenResult.RefreshTokenExpiry);

        await _userRepository.AddAsync(user, cancellationToken);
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
