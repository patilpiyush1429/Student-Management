using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Application.DTOs.Auth;

public class LoginRequestDto
{
    [Required]
    [StringLength(50)]
    public string Username { get; init; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Password { get; init; } = string.Empty;
}
