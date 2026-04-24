using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Application.DTOs.Auth;

public class RegisterAdminRequestDto
{
    [Required]
    [StringLength(100)]
    public string DisplayName { get; init; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 4)]
    public string UserName { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$",
        ErrorMessage = "Password must have at least 8 characters, one uppercase, one lowercase, one number, and one special character.")]
    public string Password { get; init; } = string.Empty;

    [Required]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; init; } = string.Empty;
}
