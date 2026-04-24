namespace StudentManagementSystem.Application.DTOs.Students;

public class StudentQueryParameters
{
    private const int DefaultPageNumber = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 50;
    private int _pageNumber = DefaultPageNumber;
    private int _pageSize = DefaultPageSize;

    public int PageNumber
    {
        get => _pageNumber;
        init => _pageNumber = value < DefaultPageNumber ? DefaultPageNumber : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init
        {
            if (value < 1)
            {
                _pageSize = DefaultPageSize;
                return;
            }

            _pageSize = Math.Min(value, MaxPageSize);
        }
    }
}
