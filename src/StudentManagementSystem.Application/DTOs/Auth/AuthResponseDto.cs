namespace StudentManagementSystem.Application.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; init; } = string.Empty;

    public string UserName { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public DateTime ExpiresAtUtc { get; init; }
}
