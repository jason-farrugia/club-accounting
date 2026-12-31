using ClubAccounting.Application.Common;
using ClubAccounting.Application.Departments;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Departments;

internal sealed class FakeDepartmentRepository : IDepartmentRepository
{
    private long _nextId = 1;

    public List<Department> Departments { get; } = [];

    public List<UserDepartment> Assignments { get; } = [];

    public List<DepartmentScope> Scopes { get; } = [];

    public DepartmentSaveOutcome SaveOutcome { get; set; } = DepartmentSaveOutcome.Saved;

    public DepartmentDeleteOutcome? DeleteOutcome { get; set; }

    public int Saves { get; private set; }

    public Department Add(string code, string description = "Description")
    {
        var department = new Department(code, description) { Id = _nextId++ };
        Departments.Add(department);

        return department;
    }

    public Task<PagedResult<Department>> ListAsync(
        ListQuery query,
        DepartmentScope scope,
        CancellationToken cancellationToken)
    {
        Scopes.Add(scope);
        Department[] visible = [.. Departments.Where(department => scope.Includes(department.Id))];

        return Task.FromResult(new PagedResult<Department>(visible, visible.Length));
    }

    public Task<Department?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Departments.SingleOrDefault(department => department.Id == id));
    }

    public Task<Department?> FindByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Departments.SingleOrDefault(department => department.NormalizedCode == Department.Normalize(code)));
    }

    public Task<int> CountExistingAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken)
    {
        return Task.FromResult(Departments.Count(department => ids.Contains(department.Id)));
    }

    public Task<ILookup<long, long>> GetIdsForUsersAsync(
        IReadOnlyCollection<long> userIds,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(Assignments.Where(assignment => userIds.Contains(assignment.UserId))
            .ToLookup(assignment => assignment.UserId, assignment => assignment.DepartmentId));
    }

    public Task<bool> IsAssignedAsync(long departmentId, CancellationToken cancellationToken)
    {
        return Task.FromResult(Assignments.Any(assignment => assignment.DepartmentId == departmentId));
    }

    public Task<DepartmentSaveOutcome> AddAsync(Department department, CancellationToken cancellationToken)
    {
        if (SaveOutcome == DepartmentSaveOutcome.Saved)
        {
            department.Id = _nextId++;
            Departments.Add(department);
            Saves++;
        }

        return Task.FromResult(SaveOutcome);
    }

    public Task<DepartmentSaveOutcome> UpdateAsync(Department department, CancellationToken cancellationToken)
    {
        if (SaveOutcome == DepartmentSaveOutcome.Saved)
        {
            Saves++;
        }

        return Task.FromResult(SaveOutcome);
    }

    public Task<DepartmentDeleteOutcome> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        if (DeleteOutcome is { } outcome)
        {
            return Task.FromResult(outcome);
        }

        Departments.RemoveAll(department => department.Id == id);

        return Task.FromResult(DepartmentDeleteOutcome.Deleted);
    }
}
