namespace StudentManagementSystem.Application.Common.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode, string? details = null)
        : base(message)
    {
        StatusCode = statusCode;
        Details = details;
    }

    public int StatusCode { get; }

    public string? Details { get; }
}
