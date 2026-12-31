using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubAccounting.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.Property(user => user.RowVersion).IsRowVersion();
        builder.Property(user => user.Username).HasMaxLength(User.UsernameMaxLength).IsRequired();
        builder.Property(user => user.NormalizedUsername).HasMaxLength(User.UsernameMaxLength).IsRequired();
        builder.Property(user => user.PasswordHash).HasMaxLength(512).IsRequired();
        builder.Property(user => user.FirstName).HasMaxLength(User.NameMaxLength);
        builder.Property(user => user.NormalizedFirstName).HasMaxLength(User.NameMaxLength);
        builder.Property(user => user.LastName).HasMaxLength(User.NameMaxLength);
        builder.Property(user => user.NormalizedLastName).HasMaxLength(User.NameMaxLength);
        builder.Property(user => user.Email).HasMaxLength(User.EmailMaxLength);
        builder.Property(user => user.NormalizedEmail).HasMaxLength(User.EmailMaxLength);
        builder.HasIndex(user => user.NormalizedUsername).IsUnique();

        // SQL Server filters out the rows without an email, so users from before emails existed do not clash.
        builder.HasIndex(user => user.NormalizedEmail).IsUnique();
    }
}
