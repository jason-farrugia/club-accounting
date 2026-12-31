using System.Data.Common;
using ClubAccounting.Application.Common;
using ClubAccounting.Application.Roles;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Infrastructure.Persistence.Repositories;

public class RoleRepository(ClubAccountingDbContext dbContext) : IRoleRepository
{
    public async Task<PagedResult<Role>> ListAsync(ListQuery query, CancellationToken cancellationToken)
    {
        var roles = dbContext.Roles.AsNoTracking();

        if (query.Search is not null)
        {
            // Compares the stored upper-case columns, so letter case is ignored whatever the collation.
            var term = Role.Normalize(query.Search);
            roles = roles.Where(role => role.NormalizedCode.Contains(term) || role.NormalizedDescription.Contains(term));
        }

        var totalCount = await roles.CountAsync(cancellationToken);
        var descending = query.Direction == SortDirection.Descending;

        var ordered = query.Sort == ListRolesHandler.DescriptionSort
            ? (descending
                ? roles.OrderByDescending(role => role.NormalizedDescription)
                : roles.OrderBy(role => role.NormalizedDescription))
            : (descending
                ? roles.OrderByDescending(role => role.NormalizedCode)
                : roles.OrderBy(role => role.NormalizedCode));

        var items = await ordered
            .ThenBy(role => role.Id)
            .Skip(query.Offset)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Role>(items, totalCount);
    }

    public Task<Role?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return dbContext.Roles.SingleOrDefaultAsync(role => role.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Role>> FindByIdsAsync(
        IReadOnlyCollection<long> ids,
        CancellationToken cancellationToken)
    {
        return await dbContext.Roles.Where(role => ids.Contains(role.Id))
            .OrderBy(role => role.NormalizedCode)
            .ToListAsync(cancellationToken);
    }

    public async Task<ILookup<long, Role>> GetForUsersAsync(
        IReadOnlyCollection<long> userIds,
        CancellationToken cancellationToken)
    {
        var held = await dbContext.UserRoles
            .Where(userRole => userIds.Contains(userRole.UserId))
            .Join(
                dbContext.Roles,
                userRole => userRole.RoleId,
                role => role.Id,
                (userRole, role) => new { userRole.UserId, Role = role })
            .OrderBy(pair => pair.Role.NormalizedCode)
            .ToListAsync(cancellationToken);

        return held.ToLookup(pair => pair.UserId, pair => pair.Role);
    }

    public Task<Role?> FindByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var normalizedCode = Role.Normalize(code);

        return dbContext.Roles.SingleOrDefaultAsync(role => role.NormalizedCode == normalizedCode, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetCodesForUserAsync(long userId, CancellationToken cancellationToken)
    {
        return await dbContext.UserRoles
            .Where(userRole => userRole.UserId == userId)
            .Join(dbContext.Roles, userRole => userRole.RoleId, role => role.Id, (_, role) => role.Code)
            .OrderBy(code => code)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> IsAssignedAsync(long roleId, CancellationToken cancellationToken)
    {
        return dbContext.UserRoles.AnyAsync(userRole => userRole.RoleId == roleId, cancellationToken);
    }

    public Task<bool> IsAssignedToUserAsync(long userId, long roleId, CancellationToken cancellationToken)
    {
        return dbContext.UserRoles.AnyAsync(
            userRole => userRole.UserId == userId && userRole.RoleId == roleId,
            cancellationToken);
    }

    public Task<RoleSaveOutcome> AddAsync(Role role, CancellationToken cancellationToken)
    {
        dbContext.Roles.Add(role);

        return SaveAsync(role, cancellationToken);
    }

    public Task<RoleSaveOutcome> UpdateAsync(Role role, CancellationToken cancellationToken)
    {
        return SaveAsync(role, cancellationToken);
    }

    public async Task<RoleDeleteOutcome> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        try
        {
            // Without a row version check, so that an edit made in the meantime does not fail the delete.
            var deleted = await dbContext.Roles.Where(role => role.Id == id).ExecuteDeleteAsync(cancellationToken);

            return deleted == 0 ? RoleDeleteOutcome.NotFound : RoleDeleteOutcome.Deleted;
        }
        catch (DbException)
        {
            // The role may have been assigned after the use case checked, and the foreign key refused.
            if (!await IsAssignedAsync(id, cancellationToken))
            {
                throw;
            }

            return RoleDeleteOutcome.InUse;
        }
    }

    public async Task AssignAsync(UserRole userRole, CancellationToken cancellationToken)
    {
        dbContext.UserRoles.Add(userRole);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<RoleSaveOutcome> SaveAsync(Role role, CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);

            return RoleSaveOutcome.Saved;
        }
        catch (DbUpdateConcurrencyException)
        {
            return RoleSaveOutcome.Stale;
        }
        catch (DbUpdateException)
        {
            // Another request may have taken the code after the use case checked.
            var codeTaken = await dbContext.Roles.AnyAsync(
                other => other.NormalizedCode == role.NormalizedCode && other.Id != role.Id,
                cancellationToken);

            if (!codeTaken)
            {
                throw;
            }

            return RoleSaveOutcome.DuplicateCode;
        }
    }
}
