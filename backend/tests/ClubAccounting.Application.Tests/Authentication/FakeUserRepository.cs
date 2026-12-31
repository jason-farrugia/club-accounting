using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Common;
using ClubAccounting.Application.Users;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Tests.Authentication;

internal sealed class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = [];

    /// <summary>Shorthand for a repository that holds one user.</summary>
    public User? User
    {
        get => Users.SingleOrDefault();
        set
        {
            Users.Clear();
            Users.Add(value!);
        }
    }

    public UserSaveOutcome SaveOutcome { get; set; } = UserSaveOutcome.Saved;

    /// <summary>The outcomes of the next saves of the active state, before <see cref="SaveOutcome"/>.</summary>
    public Queue<UserSaveOutcome> NextOutcomes { get; } = new();

    public IReadOnlyCollection<long>? SavedRoleIds { get; private set; }

    public IReadOnlyCollection<long>? SavedDepartmentIds { get; private set; }

    public int Saves { get; private set; }

    public Task<PagedResult<User>> ListAsync(ListQuery query, CancellationToken cancellationToken)
    {
        return Task.FromResult(new PagedResult<User>(Users, Users.Count));
    }

    public Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return Task.FromResult(Users.SingleOrDefault(user => user.NormalizedUsername == Domain.Entities.User.Normalize(username)));
    }

    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return Task.FromResult(Users.SingleOrDefault(user => user.NormalizedEmail == Domain.Entities.User.Normalize(email)));
    }

    public Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Users.SingleOrDefault(user => user.Id == id));
    }

    public Task AddAsync(User user, CancellationToken cancellationToken)
    {
        Users.Add(user);

        return Task.CompletedTask;
    }

    public Task<UserSaveOutcome> AddAsync(
        User user,
        IReadOnlyCollection<long> roleIds,
        IReadOnlyCollection<long> departmentIds,
        CancellationToken cancellationToken)
    {
        if (SaveOutcome == UserSaveOutcome.Saved)
        {
            user.Id = Users.Count == 0 ? 1 : Users.Max(other => other.Id) + 1;
            Users.Add(user);
            SavedRoleIds = roleIds;
            SavedDepartmentIds = departmentIds;
            Saves++;
        }

        return Task.FromResult(SaveOutcome);
    }

    public Task<UserSaveOutcome> UpdateAsync(
        User user,
        IReadOnlyCollection<long> roleIds,
        IReadOnlyCollection<long> departmentIds,
        CancellationToken cancellationToken)
    {
        if (SaveOutcome == UserSaveOutcome.Saved)
        {
            SavedRoleIds = roleIds;
            SavedDepartmentIds = departmentIds;
            Saves++;
        }

        return Task.FromResult(SaveOutcome);
    }

    public Task<UserSaveOutcome> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        var outcome = NextOutcomes.TryDequeue(out var next) ? next : SaveOutcome;

        if (outcome == UserSaveOutcome.Saved)
        {
            Saves++;
        }
        else
        {
            // As a reload from a store in which another request reversed the flag.
            if (user.IsActive)
            {
                user.Deactivate();
            }
            else
            {
                user.Reactivate();
            }
        }

        return Task.FromResult(outcome);
    }
}
