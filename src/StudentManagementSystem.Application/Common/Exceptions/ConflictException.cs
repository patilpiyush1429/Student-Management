namespace StudentManagementSystem.Application.Common.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string message, string? details = null)
        : base(message, 409, details)
    {
    }
}
