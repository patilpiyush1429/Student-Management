namespace StudentManagementSystem.Application.Common.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message, string? details = null)
        : base(message, 404, details)
    {
    }
}
