using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StudentManagementSystem.Domain.Entities;
using StudentManagementSystem.Application.Interfaces.Repositories;
using StudentManagementSystem.Application.Interfaces.Services;
using StudentManagementSystem.Infrastructure.Data;
using StudentManagementSystem.Infrastructure.Repositories;
using StudentManagementSystem.Infrastructure.Services;

namespace StudentManagementSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IAdminUserRepository, AdminUserRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        await dbContext.Database.EnsureCreatedAsync();

        if (dbContext.Database.IsSqlServer())
        {
            const string adminTableScript = """
                IF OBJECT_ID(N'[dbo].[Admin]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Admin]
                    (
                        [Id] INT IDENTITY(1,1) NOT NULL,
                        [DisplayName] NVARCHAR(100) NOT NULL,
                        [UserName] NVARCHAR(50) NOT NULL,
                        [Email] NVARCHAR(150) NOT NULL,
                        [PasswordHash] NVARCHAR(MAX) NOT NULL,
                        [CreatedDate] DATETIME2 NOT NULL CONSTRAINT [DF_Admin_CreatedDate] DEFAULT GETUTCDATE(),
                        CONSTRAINT [PK_Admin] PRIMARY KEY ([Id])
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Admin_UserName' AND object_id = OBJECT_ID(N'[dbo].[Admin]'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_Admin_UserName] ON [dbo].[Admin] ([UserName]);
                END;

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Admin_Email' AND object_id = OBJECT_ID(N'[dbo].[Admin]'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_Admin_Email] ON [dbo].[Admin] ([Email]);
                END;
                """;

            await dbContext.Database.ExecuteSqlRawAsync(adminTableScript);
        }

        logger.LogInformation("Database initialization completed successfully.");
    }
}
