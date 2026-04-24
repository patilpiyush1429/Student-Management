using StudentManagementSystem.Application.Common.Models;
using StudentManagementSystem.Application.DTOs.Students;

namespace StudentManagementSystem.Application.Interfaces.Services;

public interface IStudentService
{
    Task<PagedResult<StudentDto>> GetAllAsync(StudentQueryParameters queryParameters, CancellationToken cancellationToken = default);

    Task<StudentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<StudentDto> CreateAsync(CreateStudentRequestDto request, CancellationToken cancellationToken = default);

    Task<StudentDto> UpdateAsync(int id, UpdateStudentRequestDto request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
