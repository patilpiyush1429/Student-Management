namespace StudentManagementSystem.Api.Models;

public class ExceptionResponse
{
    public string Message { get; init; } = string.Empty;

    public int StatusCode { get; init; }

    public string? Details { get; init; }
}
