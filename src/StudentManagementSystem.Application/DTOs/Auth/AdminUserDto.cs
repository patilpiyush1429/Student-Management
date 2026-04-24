namespace StudentManagementSystem.Application.DTOs.Auth;

public class AdminUserDto
{
    public int Id { get; init; }

    public string DisplayName { get; init; } = string.Empty;

    public string UserName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public DateTime CreatedDate { get; init; }
}
