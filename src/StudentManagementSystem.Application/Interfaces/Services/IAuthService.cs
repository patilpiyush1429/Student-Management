using StudentManagementSystem.Application.DTOs.Auth;

namespace StudentManagementSystem.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AdminUserDto> RegisterAdminAsync(RegisterAdminRequestDto request, CancellationToken cancellationToken = default);

    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
