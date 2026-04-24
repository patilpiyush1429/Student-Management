using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Application.Interfaces.Repositories;

public interface IAdminUserRepository
{
    Task<AdminUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);

    Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task AddAsync(AdminUser adminUser, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
