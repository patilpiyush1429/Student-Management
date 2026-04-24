using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using StudentManagementSystem.Application.Common.Exceptions;
using StudentManagementSystem.Application.DTOs.Auth;
using StudentManagementSystem.Application.Interfaces.Repositories;
using StudentManagementSystem.Application.Interfaces.Services;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IAdminUserRepository _adminUserRepository;
    private readonly ILogger<AuthService> _logger;
    private readonly IPasswordHasher<AdminUser> _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IAdminUserRepository adminUserRepository,
        ITokenService tokenService,
        IPasswordHasher<AdminUser> passwordHasher,
        ILogger<AuthService> logger)
    {
        _adminUserRepository = adminUserRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<AdminUserDto> RegisterAdminAsync(RegisterAdminRequestDto request, CancellationToken cancellationToken = default)
    {
        var normalizedUserName = NormalizeUserName(request.UserName);
        var normalizedEmail = NormalizeEmail(request.Email);

        if (await _adminUserRepository.ExistsByUserNameAsync(normalizedUserName, cancellationToken))
        {
            throw new ConflictException($"An admin with username '{normalizedUserName}' already exists.");
        }

        if (await _adminUserRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            throw new ConflictException($"An admin with email '{normalizedEmail}' already exists.");
        }

        var adminUser = new AdminUser
        {
            DisplayName = request.DisplayName.Trim(),
            UserName = normalizedUserName,
            Email = normalizedEmail
        };

        adminUser.PasswordHash = _passwordHasher.HashPassword(adminUser, request.Password);

        await _adminUserRepository.AddAsync(adminUser, cancellationToken);
        await _adminUserRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Admin registered with id {AdminId} and username {UserName}", adminUser.Id, adminUser.UserName);

        return MapToDto(adminUser);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var userName = NormalizeUserName(request.Username);
        var adminUser = await _adminUserRepository.GetByUserNameAsync(userName, cancellationToken);

        if (adminUser is null)
        {
            _logger.LogWarning("Authentication failed for user {UserName}", userName);
            throw new UnauthorizedException("Invalid username or password.");
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(adminUser, adminUser.PasswordHash, request.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Authentication failed for user {UserName}", userName);
            throw new UnauthorizedException("Invalid username or password.");
        }

        _logger.LogInformation("Authentication succeeded for user {UserName}", userName);

        return _tokenService.GenerateToken(adminUser.UserName, adminUser.DisplayName);
    }

    private static AdminUserDto MapToDto(AdminUser adminUser)
    {
        return new AdminUserDto
        {
            Id = adminUser.Id,
            DisplayName = adminUser.DisplayName,
            UserName = adminUser.UserName,
            Email = adminUser.Email,
            CreatedDate = adminUser.CreatedDate
        };
    }

    private static string NormalizeUserName(string userName)
    {
        return userName.Trim().ToLowerInvariant();
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
