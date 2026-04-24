using StudentManagementSystem.Application.DTOs.Auth;

namespace StudentManagementSystem.Application.Interfaces.Services;

public interface ITokenService
{
    AuthResponseDto GenerateToken(string userName, string displayName);
}
