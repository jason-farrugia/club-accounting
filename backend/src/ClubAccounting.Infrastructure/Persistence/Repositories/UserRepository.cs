using System.Linq.Expressions;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Common;
using ClubAccounting.Application.Users;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Infrastructure.Persistence.Repositories;

public class UserRepository(ClubAccountingDbContext dbContext) : IUserRepository
{
    public async Task<PagedResult<User>> ListAsync(ListQuery query, CancellationToken cancellationToken)
    {
        var users = dbContext.Users.AsNoTracking();

        if (query.Search is not null)
        {
            // Compares the stored upper-case columns, so letter case is ignored whatever the collation.
            var term = User.Normalize(query.Search);
            users = users.Where(user => user.NormalizedUsername.Contains(term)
                || user.NormalizedFirstName!.Contains(term)
                || user.NormalizedLastName!.Contains(term)
                || user.NormalizedEmail!.Contains(term));
        }

        var totalCount = await users.CountAsync(cancellationToken);
        var descending = query.Direction == SortDirection.Descending;

        var ordered = query.Sort switch
        {
            ListUsersHandler.FirstNameSort => Order(users, user => user.NormalizedFirstName, descending),
            ListUsersHandler.LastNameSort => Order(users, user => user.NormalizedLastName, descending),
            ListUsersHandler.EmailSort => Order(users, user => user.NormalizedEmail, descending),
            // Ascending puts the active users first.
            ListUsersHandler.StatusSort => Order(users, user => user.IsActive, !descending),
            _ => Order(users, user => user.NormalizedUsername, descending),
        };

        var items = await ordered
            .ThenBy(user => user.NormalizedUsername)
            .ThenBy(user => user.Id)
            .Skip(query.Offset)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<User>(items, totalCount);
    }

    public Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        var normalizedUsername = User.Normalize(username);

        return dbContext.Users.SingleOrDefaultAsync(
            user => user.NormalizedUsername == normalizedUsername,
            cancellationToken);
    }

    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = User.Normalize(email);

        return dbContext.Users.SingleOrDefaultAsync(
            user => user.NormalizedEmail == normalizedEmail,
            cancellationToken);
    }

    public Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return dbContext.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserSaveOutcome> AddAsync(
        User user,
        IReadOnlyCollection<long> roleIds,
        IReadOnlyCollection<long> departmentIds,
        CancellationToken cancellationToken)
    {
        try
        {
            // The assignments need the new user's id, so there are two saves in one transaction.
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            await AddAsync(user, cancellationToken);
            dbContext.UserRoles.AddRange(roleIds.Select(roleId => new UserRole(user.Id, roleId)));
            dbContext.UserDepartments.AddRange(
                departmentIds.Select(departmentId => new UserDepartment(user.Id, departmentId)));
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return UserSaveOutcome.Saved;
        }
        catch (DbUpdateException exception)
        {
            // The transaction is rolled back by now.
            return await ExplainAsync(user, roleIds, departmentIds, exception, cancellationToken);
        }
    }

    public async Task<UserSaveOutcome> UpdateAsync(
        User user,
        IReadOnlyCollection<long> roleIds,
        IReadOnlyCollection<long> departmentIds,
        CancellationToken cancellationToken)
    {
        var assignments = await dbContext.UserRoles
            .Where(userRole => userRole.UserId == user.Id)
            .ToListAsync(cancellationToken);

        dbContext.UserRoles.RemoveRange(assignments.Where(userRole => !roleIds.Contains(userRole.RoleId)));
        dbContext.UserRoles.AddRange(roleIds
            .Where(roleId => assignments.All(userRole => userRole.RoleId != roleId))
            .Select(roleId => new UserRole(user.Id, roleId)));

        var departments = await dbContext.UserDepartments
            .Where(userDepartment => userDepartment.UserId == user.Id)
            .ToListAsync(cancellationToken);

        dbContext.UserDepartments.RemoveRange(
            departments.Where(userDepartment => !departmentIds.Contains(userDepartment.DepartmentId)));
        dbContext.UserDepartments.AddRange(departmentIds
            .Where(departmentId => departments.All(userDepartment => userDepartment.DepartmentId != departmentId))
            .Select(departmentId => new UserDepartment(user.Id, departmentId)));

        // So that a change of the roles or departments alone also gives the user a new version.
        dbContext.Entry(user).Property(entity => entity.UpdatedAt).IsModified = true;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);

            return UserSaveOutcome.Saved;
        }
        catch (DbUpdateConcurrencyException)
        {
            return UserSaveOutcome.Stale;
        }
        catch (DbUpdateException exception)
        {
            return await ExplainAsync(user, roleIds, departmentIds, exception, cancellationToken);
        }
    }

    public async Task<UserSaveOutcome> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);

            return UserSaveOutcome.Saved;
        }
        catch (DbUpdateConcurrencyException)
        {
            await dbContext.Entry(user).ReloadAsync(cancellationToken);

            return UserSaveOutcome.Stale;
        }
    }

    private static IOrderedQueryable<User> Order<TKey>(
        IQueryable<User> users,
        Expression<Func<User, TKey>> key,
        bool descending)
    {
        return descending ? users.OrderByDescending(key) : users.OrderBy(key);
    }

    /// <summary>
    /// Another request may have taken a name or deleted a role or department after the use case checked.
    /// </summary>
    private async Task<UserSaveOutcome> ExplainAsync(
        User user,
        IReadOnlyCollection<long> roleIds,
        IReadOnlyCollection<long> departmentIds,
        DbUpdateException exception,
        CancellationToken cancellationToken)
    {
        var others = dbContext.Users.Where(other => other.Id != user.Id);

        if (await others.AnyAsync(other => other.NormalizedUsername == user.NormalizedUsername, cancellationToken))
        {
            return UserSaveOutcome.DuplicateUsername;
        }

        if (await others.AnyAsync(other => other.NormalizedEmail == user.NormalizedEmail, cancellationToken))
        {
            return UserSaveOutcome.DuplicateEmail;
        }

        if (await dbContext.Roles.CountAsync(role => roleIds.Contains(role.Id), cancellationToken) != roleIds.Count)
        {
            return UserSaveOutcome.UnknownRole;
        }

        if (await dbContext.Departments.CountAsync(
            department => departmentIds.Contains(department.Id),
            cancellationToken) != departmentIds.Count)
        {
            return UserSaveOutcome.UnknownDepartment;
        }

        throw new DbUpdateException("The user could not be saved.", exception);
    }
}
