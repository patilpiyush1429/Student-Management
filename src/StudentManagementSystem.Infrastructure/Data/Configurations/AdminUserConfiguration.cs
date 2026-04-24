using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Infrastructure.Data.Configurations;

public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
{
    public void Configure(EntityTypeBuilder<AdminUser> builder)
    {
        builder.ToTable("Admin");

        builder.HasKey(adminUser => adminUser.Id);

        builder.Property(adminUser => adminUser.DisplayName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(adminUser => adminUser.UserName)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(adminUser => adminUser.UserName)
            .IsUnique();

        builder.Property(adminUser => adminUser.Email)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(adminUser => adminUser.Email)
            .IsUnique();

        builder.Property(adminUser => adminUser.PasswordHash)
            .IsRequired();

        builder.Property(adminUser => adminUser.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()");
    }
}
