using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Application.Interfaces.Repositories;
using StudentManagementSystem.Domain.Entities;
using StudentManagementSystem.Infrastructure.Data;

namespace StudentManagementSystem.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly ApplicationDbContext _dbContext;

    public StudentRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyList<Student> Students, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Students
            .AsNoTracking()
            .OrderByDescending(student => student.CreatedDate)
            .ThenBy(student => student.Id);

        var totalCount = await query.CountAsync(cancellationToken);
        var students = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (students, totalCount);
    }

    public Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Students.FirstOrDefaultAsync(student => student.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(
        string email,
        int? excludedStudentId = null,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Students.AnyAsync(
            student => student.Email == email && (!excludedStudentId.HasValue || student.Id != excludedStudentId.Value),
            cancellationToken);
    }

    public async Task AddAsync(Student student, CancellationToken cancellationToken = default)
    {
        await _dbContext.Students.AddAsync(student, cancellationToken);
    }

    public void Update(Student student)
    {
        _dbContext.Students.Update(student);
    }

    public void Remove(Student student)
    {
        _dbContext.Students.Remove(student);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
