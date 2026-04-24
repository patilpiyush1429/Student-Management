namespace StudentManagementSystem.Application.Common.Models;

public class ApiErrorResponse
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public IReadOnlyCollection<string> Errors { get; init; } = Array.Empty<string>();

    public static ApiErrorResponse Create(string message, IEnumerable<string>? errors = null)
    {
        return new ApiErrorResponse
        {
            Success = false,
            Message = message,
            Errors = errors?.Where(static error => !string.IsNullOrWhiteSpace(error)).ToArray() ?? Array.Empty<string>()
        };
    }
}
