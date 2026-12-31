using ClubAccounting.Application.Common;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Departments;

public interface IDepartmentRepository
{
    /// <summary>Searches, counts and pages the departments of the scope only.</summary>
    Task<PagedResult<Department>> ListAsync(
        ListQuery query,
        DepartmentScope scope,
        CancellationToken cancellationToken);

    Task<Department?> FindByIdAsync(long id, CancellationToken cancellationToken);

    Task<Department?> FindByCodeAsync(string code, CancellationToken cancellationToken);

    /// <returns>How many of the distinct ids are departments.</returns>
    Task<int> CountExistingAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken);

    /// <returns>The ids of the departments assigned to each user, by department code.</returns>
    Task<ILookup<long, long>> GetIdsForUsersAsync(
        IReadOnlyCollection<long> userIds,
        CancellationToken cancellationToken);

    Task<bool> IsAssignedAsync(long departmentId, CancellationToken cancellationToken);

    /// <returns><see cref="DepartmentSaveOutcome.Saved"/> or <see cref="DepartmentSaveOutcome.DuplicateCode"/>.</returns>
    Task<DepartmentSaveOutcome> AddAsync(Department department, CancellationToken cancellationToken);

    /// <summary>Saves the changes made to a department returned by this repository.</summary>
    Task<DepartmentSaveOutcome> UpdateAsync(Department department, CancellationToken cancellationToken);

    Task<DepartmentDeleteOutcome> DeleteAsync(long id, CancellationToken cancellationToken);
}
