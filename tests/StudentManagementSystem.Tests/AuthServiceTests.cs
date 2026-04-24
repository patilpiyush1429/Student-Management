using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using StudentManagementSystem.Application.Common.Exceptions;
using StudentManagementSystem.Application.DTOs.Auth;
using StudentManagementSystem.Application.Interfaces.Repositories;
using StudentManagementSystem.Domain.Entities;
using StudentManagementSystem.Infrastructure.Services;

namespace StudentManagementSystem.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAdminAsync_ShouldCreateAdmin_WhenUsernameAndEmailAreUnique()
    {
        var repository = new InMemoryAdminUserRepository();
        var service = CreateService(repository);

        var request = new RegisterAdminRequestDto
        {
            DisplayName = "System Administrator",
            UserName = "Admin",
            Email = "admin@example.com",
            Password = "Admin@123",
            ConfirmPassword = "Admin@123"
        };

        var result = await service.RegisterAdminAsync(request);

        Assert.Equal(1, result.Id);
        Assert.Equal("admin", result.UserName);
        Assert.Equal("admin@example.com", result.Email);
        Assert.Single(repository.Items);
        Assert.NotEqual("Admin@123", repository.Items.Single().PasswordHash);
    }

    [Fact]
    public async Task RegisterAdminAsync_ShouldThrowConflict_WhenUsernameExists()
    {
        var existingAdmin = new AdminUser
        {
            Id = 1,
            DisplayName = "Existing",
            UserName = "admin",
            Email = "existing@example.com",
            PasswordHash = "hashed"
        };

        var repository = new InMemoryAdminUserRepository(existingAdmin);
        var service = CreateService(repository);

        var request = new RegisterAdminRequestDto
        {
            DisplayName = "New User",
            UserName = "Admin",
            Email = "new@example.com",
            Password = "Admin@123",
            ConfirmPassword = "Admin@123"
        };

        await Assert.ThrowsAsync<ConflictException>(() => service.RegisterAdminAsync(request));
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreValid()
    {
        var passwordHasher = new PasswordHasher<AdminUser>();
        var adminUser = new AdminUser
        {
            Id = 1,
            DisplayName = "System Administrator",
            UserName = "admin",
            Email = "admin@example.com"
        };

        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");

        var repository = new InMemoryAdminUserRepository(adminUser);
        var service = CreateService(repository, passwordHasher);

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Username = "admin",
            Password = "Admin@123"
        });

        Assert.Equal("admin", result.UserName);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowUnauthorized_WhenPasswordIsInvalid()
    {
        var passwordHasher = new PasswordHasher<AdminUser>();
        var adminUser = new AdminUser
        {
            Id = 1,
            DisplayName = "System Administrator",
            UserName = "admin",
            Email = "admin@example.com"
        };

        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");

        var repository = new InMemoryAdminUserRepository(adminUser);
        var service = CreateService(repository, passwordHasher);

        await Assert.ThrowsAsync<UnauthorizedException>(() => service.LoginAsync(new LoginRequestDto
        {
            Username = "admin",
            Password = "WrongPassword"
        }));
    }

    private static AuthService CreateService(
        IAdminUserRepository repository,
        IPasswordHasher<AdminUser>? passwordHasher = null)
    {
        return new AuthService(
            repository,
            new FakeTokenService(),
            passwordHasher ?? new PasswordHasher<AdminUser>(),
            NullLogger<AuthService>.Instance);
    }

    private sealed class FakeTokenService : StudentManagementSystem.Application.Interfaces.Services.ITokenService
    {
        public AuthResponseDto GenerateToken(string userName, string displayName)
        {
            return new AuthResponseDto
            {
                Token = "fake-token",
                UserName = userName,
                DisplayName = displayName,
                ExpiresAtUtc = DateTime.UtcNow.AddHours(1)
            };
        }
    }

    private sealed class InMemoryAdminUserRepository : IAdminUserRepository
    {
        private readonly List<AdminUser> _adminUsers;
        private int _nextId;

        public InMemoryAdminUserRepository(params AdminUser[] adminUsers)
        {
            _adminUsers = adminUsers.ToList();
            _nextId = _adminUsers.Count == 0 ? 1 : _adminUsers.Max(adminUser => adminUser.Id) + 1;
        }

        public IReadOnlyCollection<AdminUser> Items => _adminUsers.AsReadOnly();

        public Task<AdminUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_adminUsers.FirstOrDefault(adminUser => adminUser.UserName == userName));
        }

        public Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_adminUsers.Any(adminUser => adminUser.UserName == userName));
        }

        public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_adminUsers.Any(adminUser => adminUser.Email == email));
        }

        public Task AddAsync(AdminUser adminUser, CancellationToken cancellationToken = default)
        {
            adminUser.Id = _nextId++;
            _adminUsers.Add(adminUser);
            return Task.CompletedTask;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(1);
        }
    }
}
