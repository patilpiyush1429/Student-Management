using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Infrastructure.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Student");

        builder.HasKey(student => student.Id);

        builder.Property(student => student.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(student => student.Email)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(student => student.Email)
            .IsUnique();

        builder.Property(student => student.Age)
            .IsRequired();

        builder.Property(student => student.Course)
            .HasMaxLength(100);

        builder.Property(student => student.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()");
    }
}
