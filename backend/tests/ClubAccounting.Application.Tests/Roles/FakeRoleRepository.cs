using ClubAccounting.Application.Common;
using ClubAccounting.Application.Roles;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Roles;

internal sealed class FakeRoleRepository : IRoleRepository
{
    private long _nextId = 1;

    public List<Role> Roles { get; } = [];

    public List<UserRole> Assignments { get; } = [];

    public List<ListQuery> Queries { get; } = [];

    public RoleSaveOutcome SaveOutcome { get; set; } = RoleSaveOutcome.Saved;

    public RoleDeleteOutcome? DeleteOutcome { get; set; }

    public int Saves { get; private set; }

    public Role Add(string code, string description = "Description")
    {
        var role = new Role(code, description) { Id = _nextId++ };
        Roles.Add(role);

        return role;
    }

    public Task<PagedResult<Role>> ListAsync(ListQuery query, CancellationToken cancellationToken)
    {
        Queries.Add(query);

        return Task.FromResult(new PagedResult<Role>(Roles, Roles.Count));
    }

    public Task<Role?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Roles.SingleOrDefault(role => role.Id == id));
    }

    public Task<IReadOnlyList<Role>> FindByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken)
    {
        IReadOnlyList<Role> found = [.. Roles.Where(role => ids.Contains(role.Id))];

        return Task.FromResult(found);
    }

    public Task<ILookup<long, Role>> GetForUsersAsync(
        IReadOnlyCollection<long> userIds,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(Assignments.Where(assignment => userIds.Contains(assignment.UserId))
            .ToLookup(assignment => assignment.UserId, assignment => Roles.Single(role => role.Id == assignment.RoleId)));
    }

    public Task<Role?> FindByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return Task.FromResult(Roles.SingleOrDefault(role => role.NormalizedCode == Role.Normalize(code)));
    }

    public Task<IReadOnlyList<string>> GetCodesForUserAsync(long userId, CancellationToken cancellationToken)
    {
        IReadOnlyList<string> codes =
        [
            .. Assignments.Where(assignment => assignment.UserId == userId)
                .Select(assignment => Roles.Single(role => role.Id == assignment.RoleId).Code),
        ];

        return Task.FromResult(codes);
    }

    public Task<bool> IsAssignedAsync(long roleId, CancellationToken cancellationToken)
    {
        return Task.FromResult(Assignments.Any(assignment => assignment.RoleId == roleId));
    }

    public Task<bool> IsAssignedToUserAsync(long userId, long roleId, CancellationToken cancellationToken)
    {
        return Task.FromResult(Assignments.Any(assignment => assignment.UserId == userId && assignment.RoleId == roleId));
    }

    public Task<RoleSaveOutcome> AddAsync(Role role, CancellationToken cancellationToken)
    {
        if (SaveOutcome == RoleSaveOutcome.Saved)
        {
            role.Id = _nextId++;
            Roles.Add(role);
            Saves++;
        }

        return Task.FromResult(SaveOutcome);
    }

    public Task<RoleSaveOutcome> UpdateAsync(Role role, CancellationToken cancellationToken)
    {
        if (SaveOutcome == RoleSaveOutcome.Saved)
        {
            Saves++;
        }

        return Task.FromResult(SaveOutcome);
    }

    public Task<RoleDeleteOutcome> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        if (DeleteOutcome is { } outcome)
        {
            return Task.FromResult(outcome);
        }

        Roles.RemoveAll(role => role.Id == id);

        return Task.FromResult(RoleDeleteOutcome.Deleted);
    }

    public Task AssignAsync(UserRole userRole, CancellationToken cancellationToken)
    {
        Assignments.Add(userRole);

        return Task.CompletedTask;
    }
}
