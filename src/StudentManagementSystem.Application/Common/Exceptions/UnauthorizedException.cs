namespace StudentManagementSystem.Application.Common.Exceptions;

public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(string message, string? details = null)
        : base(message, 401, details)
    {
    }
}
