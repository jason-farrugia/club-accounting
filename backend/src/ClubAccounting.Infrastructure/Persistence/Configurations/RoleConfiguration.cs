using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubAccounting.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.Property(role => role.RowVersion).IsRowVersion();
        builder.Property(role => role.Code).HasMaxLength(Role.CodeMaxLength).IsRequired();
        builder.Property(role => role.NormalizedCode).HasMaxLength(Role.CodeMaxLength).IsRequired();
        builder.Property(role => role.Description).HasMaxLength(Role.DescriptionMaxLength).IsRequired();
        builder.Property(role => role.NormalizedDescription).HasMaxLength(Role.DescriptionMaxLength).IsRequired();
        builder.HasIndex(role => role.NormalizedCode).IsUnique();
    }
}
