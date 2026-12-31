using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Infrastructure.Persistence;

public class ClubAccountingDbContext(
    DbContextOptions<ClubAccountingDbContext> options,
    AuditingInterceptor auditingInterceptor) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<UserPhoto> UserPhotos => Set<UserPhoto>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(auditingInterceptor);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClubAccountingDbContext).Assembly);
    }
}
