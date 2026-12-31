using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubAccounting.Infrastructure.Persistence.Configurations;

public class UserDepartmentConfiguration : IEntityTypeConfiguration<UserDepartment>
{
    public void Configure(EntityTypeBuilder<UserDepartment> builder)
    {
        builder.ToTable("UserDepartments");
        builder.Property(userDepartment => userDepartment.RowVersion).IsRowVersion();
        builder.HasIndex(userDepartment => new { userDepartment.UserId, userDepartment.DepartmentId }).IsUnique();
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(userDepartment => userDepartment.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict, so the database also refuses to delete a department that is assigned while it is being deleted.
        builder.HasOne<Department>()
            .WithMany()
            .HasForeignKey(userDepartment => userDepartment.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
