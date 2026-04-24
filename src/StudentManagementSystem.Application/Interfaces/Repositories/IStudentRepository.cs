using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Application.Interfaces.Repositories;

public interface IStudentRepository
{
    Task<(IReadOnlyList<Student> Students, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(
        string email,
        int? excludedStudentId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(Student student, CancellationToken cancellationToken = default);

    void Update(Student student);

    void Remove(Student student);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
