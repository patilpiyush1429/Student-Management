using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Application.DTOs.Students;

public class CreateStudentRequestDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; init; } = string.Empty;

    [Range(1, 120)]
    public int Age { get; init; }

    [StringLength(100)]
    public string? Course { get; init; }
}
