using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Application.Interfaces.Repositories;
using StudentManagementSystem.Domain.Entities;
using StudentManagementSystem.Infrastructure.Data;

namespace StudentManagementSystem.Infrastructure.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly ApplicationDbContext _dbContext;

    public AdminUserRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<AdminUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return _dbContext.AdminUsers.FirstOrDefaultAsync(adminUser => adminUser.UserName == userName, cancellationToken);
    }

    public Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return _dbContext.AdminUsers.AnyAsync(adminUser => adminUser.UserName == userName, cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return _dbContext.AdminUsers.AnyAsync(adminUser => adminUser.Email == email, cancellationToken);
    }

    public Task AddAsync(AdminUser adminUser, CancellationToken cancellationToken = default)
    {
        return _dbContext.AdminUsers.AddAsync(adminUser, cancellationToken).AsTask();
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
