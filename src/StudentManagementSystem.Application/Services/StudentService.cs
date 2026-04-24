using Microsoft.Extensions.Logging;
using StudentManagementSystem.Application.Common.Exceptions;
using StudentManagementSystem.Application.Common.Models;
using StudentManagementSystem.Application.DTOs.Students;
using StudentManagementSystem.Application.Interfaces.Repositories;
using StudentManagementSystem.Application.Interfaces.Services;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Application.Services;

public class StudentService : IStudentService
{
    private readonly ILogger<StudentService> _logger;
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository, ILogger<StudentService> logger)
    {
        _studentRepository = studentRepository;
        _logger = logger;
    }

    public async Task<PagedResult<StudentDto>> GetAllAsync(StudentQueryParameters queryParameters, CancellationToken cancellationToken = default)
    {
        var (students, totalCount) = await _studentRepository.GetPagedAsync(
            queryParameters.PageNumber,
            queryParameters.PageSize,
            cancellationToken);

        var studentDtos = students.Select(MapToDto).ToArray();

        return new PagedResult<StudentDto>(studentDtos, queryParameters.PageNumber, queryParameters.PageSize, totalCount);
    }

    public async Task<StudentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await GetStudentEntityAsync(id, cancellationToken);
        return MapToDto(student);
    }

    public async Task<StudentDto> CreateAsync(CreateStudentRequestDto request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(request.Email);

        if (await _studentRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken: cancellationToken))
        {
            throw new ConflictException($"A student with email '{normalizedEmail}' already exists.");
        }

        var student = new Student
        {
            Name = request.Name.Trim(),
            Email = normalizedEmail,
            Age = request.Age,
            Course = NormalizeOptionalText(request.Course)
        };

        await _studentRepository.AddAsync(student, cancellationToken);
        await _studentRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Student created with id {StudentId} and email {Email}", student.Id, student.Email);

        return MapToDto(student);
    }

    public async Task<StudentDto> UpdateAsync(int id, UpdateStudentRequestDto request, CancellationToken cancellationToken = default)
    {
        var student = await GetStudentEntityAsync(id, cancellationToken);
        var normalizedEmail = NormalizeEmail(request.Email);

        if (await _studentRepository.ExistsByEmailAsync(normalizedEmail, id, cancellationToken))
        {
            throw new ConflictException($"A student with email '{normalizedEmail}' already exists.");
        }

        student.Name = request.Name.Trim();
        student.Email = normalizedEmail;
        student.Age = request.Age;
        student.Course = NormalizeOptionalText(request.Course);

        _studentRepository.Update(student);
        await _studentRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Student updated with id {StudentId}", student.Id);

        return MapToDto(student);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await GetStudentEntityAsync(id, cancellationToken);

        _studentRepository.Remove(student);
        await _studentRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Student deleted with id {StudentId}", student.Id);
    }

    private async Task<Student> GetStudentEntityAsync(int id, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetByIdAsync(id, cancellationToken);

        return student ?? throw new NotFoundException($"Student with id {id} was not found.");
    }

    private static StudentDto MapToDto(Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Age = student.Age,
            Course = student.Course,
            CreatedDate = student.CreatedDate
        };
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
