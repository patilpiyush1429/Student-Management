using Microsoft.Extensions.Logging.Abstractions;
using StudentManagementSystem.Application.Common.Exceptions;
using StudentManagementSystem.Application.DTOs.Students;
using StudentManagementSystem.Application.Interfaces.Repositories;
using StudentManagementSystem.Application.Services;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Tests;

public class StudentServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreateStudent_WhenEmailIsUnique()
    {
        var repository = new InMemoryStudentRepository();
        var service = CreateService(repository);

        var request = new CreateStudentRequestDto
        {
            Name = "Jane Doe",
            Email = "Jane.Doe@example.com",
            Age = 22,
            Course = "Computer Science"
        };

        var result = await service.CreateAsync(request);

        Assert.Equal(1, result.Id);
        Assert.Equal("jane.doe@example.com", result.Email);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowConflict_WhenEmailAlreadyExists()
    {
        var repository = new InMemoryStudentRepository(new Student
        {
            Id = 1,
            Name = "Existing Student",
            Email = "existing@example.com",
            Age = 20
        });

        var service = CreateService(repository);

        var request = new CreateStudentRequestDto
        {
            Name = "New Student",
            Email = "existing@example.com",
            Age = 23
        };

        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync(request));
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveStudent_WhenStudentExists()
    {
        var repository = new InMemoryStudentRepository(new Student
        {
            Id = 10,
            Name = "Student To Delete",
            Email = "delete@example.com",
            Age = 21
        });

        var service = CreateService(repository);

        await service.DeleteAsync(10);

        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPagedStudents()
    {
        var repository = new InMemoryStudentRepository(
            new Student { Id = 1, Name = "Alpha", Email = "alpha@example.com", Age = 18, CreatedDate = DateTime.UtcNow.AddMinutes(-2) },
            new Student { Id = 2, Name = "Beta", Email = "beta@example.com", Age = 19, CreatedDate = DateTime.UtcNow.AddMinutes(-1) },
            new Student { Id = 3, Name = "Gamma", Email = "gamma@example.com", Age = 20, CreatedDate = DateTime.UtcNow });

        var service = CreateService(repository);

        var result = await service.GetAllAsync(new StudentQueryParameters { PageNumber = 1, PageSize = 2 });

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
    }

    private static StudentService CreateService(IStudentRepository repository)
    {
        return new StudentService(repository, NullLogger<StudentService>.Instance);
    }

    private sealed class InMemoryStudentRepository : IStudentRepository
    {
        private readonly List<Student> _students;
        private int _nextId;

        public InMemoryStudentRepository(params Student[] students)
        {
            _students = students.ToList();
            _nextId = _students.Count == 0 ? 1 : _students.Max(student => student.Id) + 1;
        }

        public IReadOnlyCollection<Student> Items => _students.AsReadOnly();

        public Task<(IReadOnlyList<Student> Students, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var orderedStudents = _students
                .OrderByDescending(student => student.CreatedDate)
                .ThenBy(student => student.Id)
                .ToList();

            var items = orderedStudents
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult(((IReadOnlyList<Student>)items, orderedStudents.Count));
        }

        public Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_students.FirstOrDefault(student => student.Id == id));
        }

        public Task<bool> ExistsByEmailAsync(string email, int? excludedStudentId = null, CancellationToken cancellationToken = default)
        {
            var exists = _students.Any(student =>
                student.Email == email &&
                (!excludedStudentId.HasValue || student.Id != excludedStudentId.Value));

            return Task.FromResult(exists);
        }

        public Task AddAsync(Student student, CancellationToken cancellationToken = default)
        {
            student.Id = _nextId++;
            _students.Add(student);
            return Task.CompletedTask;
        }

        public void Update(Student student)
        {
        }

        public void Remove(Student student)
        {
            _students.Remove(student);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(1);
        }
    }
}
