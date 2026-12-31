using ClubAccounting.Api.Tests.Infrastructure;
using ClubAccounting.Domain.Entities;
using ClubAccounting.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Api.Tests.Persistence;

public class SchemaTests
{
    [Fact]
    public async Task A_username_differing_only_in_case_is_rejected()
    {
        using var factory = new ApiFactory();

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.QueryAsync(db =>
        {
            db.Users.Add(new User("ADMIN", "hash"));

            return db.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task An_email_differing_only_in_case_is_rejected()
    {
        using var factory = new ApiFactory();

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.QueryAsync(db =>
        {
            db.Users.AddRange(NewUser("first", "a@b.org"), NewUser("second", "A@B.ORG"));

            return db.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task Several_users_can_be_without_an_email()
    {
        using var factory = new ApiFactory();

        var count = await factory.QueryAsync(async db =>
        {
            db.Users.AddRange(new User("first", "hash"), new User("second", "hash"));
            await db.SaveChangesAsync();

            return await db.Users.CountAsync(user => user.NormalizedEmail == null);
        });

        Assert.Equal(3, count);
    }

    [Fact]
    public async Task A_second_photo_of_a_user_is_rejected()
    {
        using var factory = new ApiFactory();
        byte[] image = [0xFF, 0xD8, 0xFF];

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.QueryAsync(async db =>
        {
            var id = (await db.Users.SingleAsync()).Id;
            db.UserPhotos.AddRange(new UserPhoto(id, image), new UserPhoto(id, image));

            return await db.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task Timestamps_are_set_when_saving()
    {
        using var factory = new ApiFactory();

        var user = await factory.QueryAsync(db => db.Users.SingleAsync());

        Assert.InRange(user.CreatedAt, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow);
        Assert.Equal(user.CreatedAt, user.UpdatedAt);
    }

    [Fact]
    public async Task A_role_code_differing_only_in_case_is_rejected()
    {
        using var factory = new ApiFactory();

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.QueryAsync(db =>
        {
            db.Roles.Add(new Role("admin", "Other"));

            return db.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task A_duplicate_assignment_is_rejected()
    {
        using var factory = new ApiFactory();
        var existing = await factory.QueryAsync(db => db.UserRoles.SingleAsync());

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.QueryAsync(db =>
        {
            db.UserRoles.Add(new UserRole(existing.UserId, existing.RoleId));

            return db.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task Users_hold_several_roles_and_roles_several_users()
    {
        using var factory = new ApiFactory();

        var assignments = await factory.QueryAsync(async db =>
        {
            var admin = await db.Users.SingleAsync();
            var adminRole = await db.Roles.SingleAsync(role => role.Code == "ADMIN");
            var user = new User("other", "hash");
            var role = new Role("CHAIR", "Chair");
            db.AddRange(user, role);
            await db.SaveChangesAsync();
            db.AddRange(new UserRole(admin.Id, role.Id), new UserRole(user.Id, adminRole.Id));
            await db.SaveChangesAsync();

            return await db.UserRoles.ToListAsync();
        });

        Assert.Contains(assignments.GroupBy(assignment => assignment.UserId), user => user.Count() == 2);
        Assert.Contains(assignments.GroupBy(assignment => assignment.RoleId), role => role.Count() == 2);
    }

    [Fact]
    public async Task The_database_refuses_to_delete_a_held_role()
    {
        using var factory = new ApiFactory();

        await Assert.ThrowsAsync<SqliteException>(() => factory.QueryAsync(db => db.Roles.ExecuteDeleteAsync()));
    }

    [Fact]
    public async Task A_department_code_differing_only_in_case_is_rejected()
    {
        using var factory = new ApiFactory();

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.QueryAsync(db =>
        {
            db.Departments.AddRange(new Department("juniors", "First"), new Department("JUNIORS", "Second"));

            return db.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task A_duplicate_department_assignment_is_rejected()
    {
        using var factory = new ApiFactory();

        await Assert.ThrowsAsync<DbUpdateException>(() => factory.QueryAsync(async db =>
        {
            var userId = (await db.Users.SingleAsync()).Id;
            var department = new Department("JUNIORS", "Juniors");
            db.Add(department);
            await db.SaveChangesAsync();
            db.AddRange(new UserDepartment(userId, department.Id), new UserDepartment(userId, department.Id));

            return await db.SaveChangesAsync();
        }));
    }

    [Fact]
    public async Task The_database_refuses_to_delete_an_assigned_department()
    {
        using var factory = new ApiFactory();
        await factory.QueryAsync(async db =>
        {
            var userId = (await db.Users.SingleAsync()).Id;
            var department = new Department("JUNIORS", "Juniors");
            db.Add(department);
            await db.SaveChangesAsync();
            db.Add(new UserDepartment(userId, department.Id));

            return await db.SaveChangesAsync();
        });

        await Assert.ThrowsAsync<SqliteException>(() => factory.QueryAsync(db => db.Departments.ExecuteDeleteAsync()));
    }

    [Fact]
    public void The_migrations_match_the_sql_server_model()
    {
        var options = new DbContextOptionsBuilder<ClubAccountingDbContext>().UseSqlServer("Server=unused").Options;

        using var dbContext = new ClubAccountingDbContext(options, new AuditingInterceptor(TimeProvider.System));

        Assert.NotEmpty(dbContext.Database.GetMigrations());
        Assert.False(dbContext.Database.HasPendingModelChanges());
    }

    private static User NewUser(string username, string email)
    {
        var user = new User(username, "hash");
        user.SetEmail(email);

        return user;
    }
}
