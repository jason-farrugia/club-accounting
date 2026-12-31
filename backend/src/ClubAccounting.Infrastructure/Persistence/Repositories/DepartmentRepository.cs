using System.Data.Common;
using ClubAccounting.Application.Common;
using ClubAccounting.Application.Departments;
using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubAccounting.Infrastructure.Persistence.Repositories;

public class DepartmentRepository(ClubAccountingDbContext dbContext) : IDepartmentRepository
{
    public async Task<PagedResult<Department>> ListAsync(
        ListQuery query,
        DepartmentScope scope,
        CancellationToken cancellationToken)
    {
        var departments = dbContext.Departments.AsNoTracking();

        if (!scope.IsAll)
        {
            departments = departments.Where(department => scope.Ids.Contains(department.Id));
        }

        if (query.Search is not null)
        {
            // Compares the stored upper-case columns, so letter case is ignored whatever the collation.
            var term = Department.Normalize(query.Search);
            departments = departments.Where(department => department.NormalizedCode.Contains(term)
                || department.NormalizedDescription.Contains(term));
        }

        var totalCount = await departments.CountAsync(cancellationToken);
        var descending = query.Direction == SortDirection.Descending;

        var ordered = query.Sort == ListDepartmentsHandler.DescriptionSort
            ? (descending
                ? departments.OrderByDescending(department => department.NormalizedDescription)
                : departments.OrderBy(department => department.NormalizedDescription))
            : (descending
                ? departments.OrderByDescending(department => department.NormalizedCode)
                : departments.OrderBy(department => department.NormalizedCode));

        var items = await ordered
            .ThenBy(department => department.Id)
            .Skip(query.Offset)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Department>(items, totalCount);
    }

    public Task<Department?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return dbContext.Departments.SingleOrDefaultAsync(department => department.Id == id, cancellationToken);
    }

    public Task<Department?> FindByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var normalizedCode = Department.Normalize(code);

        return dbContext.Departments.SingleOrDefaultAsync(
            department => department.NormalizedCode == normalizedCode,
            cancellationToken);
    }

    public Task<int> CountExistingAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken)
    {
        return dbContext.Departments.CountAsync(department => ids.Contains(department.Id), cancellationToken);
    }

    public async Task<ILookup<long, long>> GetIdsForUsersAsync(
        IReadOnlyCollection<long> userIds,
        CancellationToken cancellationToken)
    {
        var assigned = await dbContext.UserDepartments
            .Where(userDepartment => userIds.Contains(userDepartment.UserId))
            .Join(
                dbContext.Departments,
                userDepartment => userDepartment.DepartmentId,
                department => department.Id,
                (userDepartment, department) => new { userDepartment.UserId, department.Id, department.NormalizedCode })
            .OrderBy(pair => pair.NormalizedCode)
            .ToListAsync(cancellationToken);

        return assigned.ToLookup(pair => pair.UserId, pair => pair.Id);
    }

    public Task<bool> IsAssignedAsync(long departmentId, CancellationToken cancellationToken)
    {
        return dbContext.UserDepartments.AnyAsync(
            userDepartment => userDepartment.DepartmentId == departmentId,
            cancellationToken);
    }

    public Task<DepartmentSaveOutcome> AddAsync(Department department, CancellationToken cancellationToken)
    {
        dbContext.Departments.Add(department);

        return SaveAsync(department, cancellationToken);
    }

    public Task<DepartmentSaveOutcome> UpdateAsync(Department department, CancellationToken cancellationToken)
    {
        return SaveAsync(department, cancellationToken);
    }

    public async Task<DepartmentDeleteOutcome> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        try
        {
            // Without a row version check, so that an edit made in the meantime does not fail the delete.
            var deleted = await dbContext.Departments
                .Where(department => department.Id == id)
                .ExecuteDeleteAsync(cancellationToken);

            return deleted == 0 ? DepartmentDeleteOutcome.NotFound : DepartmentDeleteOutcome.Deleted;
        }
        catch (DbException)
        {
            // The department may have been assigned after the use case checked, and the foreign key refused.
            if (!await IsAssignedAsync(id, cancellationToken))
            {
                throw;
            }

            return DepartmentDeleteOutcome.InUse;
        }
    }

    private async Task<DepartmentSaveOutcome> SaveAsync(Department department, CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);

            return DepartmentSaveOutcome.Saved;
        }
        catch (DbUpdateConcurrencyException)
        {
            return DepartmentSaveOutcome.Stale;
        }
        catch (DbUpdateException)
        {
            // Another request may have taken the code after the use case checked.
            var codeTaken = await dbContext.Departments.AnyAsync(
                other => other.NormalizedCode == department.NormalizedCode && other.Id != department.Id,
                cancellationToken);

            if (!codeTaken)
            {
                throw;
            }

            return DepartmentSaveOutcome.DuplicateCode;
        }
    }
}
