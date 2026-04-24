namespace StudentManagementSystem.Application.DTOs.Students;

public class StudentDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public int Age { get; init; }

    public string? Course { get; init; }

    public DateTime CreatedDate { get; init; }
}
