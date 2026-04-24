namespace StudentManagementSystem.Application.Common.Models;

public class ApiResponse<T>
{
    public bool Success { get; init; }

    public T? Data { get; init; }

    public string Message { get; init; } = string.Empty;

    public static ApiResponse<T> CreateSuccess(T? data, string message)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }
}
