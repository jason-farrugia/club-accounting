using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubAccounting.Infrastructure.Persistence.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments");
        builder.Property(department => department.RowVersion).IsRowVersion();
        builder.Property(department => department.Code).HasMaxLength(Department.CodeMaxLength).IsRequired();
        builder.Property(department => department.NormalizedCode).HasMaxLength(Department.CodeMaxLength).IsRequired();
        builder.Property(department => department.Description)
            .HasMaxLength(Department.DescriptionMaxLength)
            .IsRequired();
        builder.Property(department => department.NormalizedDescription)
            .HasMaxLength(Department.DescriptionMaxLength)
            .IsRequired();
        builder.HasIndex(department => department.NormalizedCode).IsUnique();
    }
}
