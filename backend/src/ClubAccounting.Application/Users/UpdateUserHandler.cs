using System.Globalization;
using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Departments;
using ClubAccounting.Application.Roles;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

public class UpdateUserHandler(
    IUserRepository users,
    IRoleRepository roles,
    IDepartmentRepository departments,
    IPasswordHasher passwordHasher)
{
    /// <param name="callerId">The signed-in user, who must keep their own ADMIN role.</param>
    /// <param name="version">The row version that was read, as a decimal number.</param>
    public async Task<UserResult> HandleAsync(
        long callerId,
        long id,
        UserData data,
        string? version,
        CancellationToken cancellationToken)
    {
        var input = UserInput.From(data);
        var errors = input.Validate(passwordRequired: false);
        var chosen = await roles.FindByIdsAsync(input.RoleIds, cancellationToken);

        if (chosen.Count != input.RoleIds.Count)
        {
            errors[UserRoleCheck.Field] = [UserRoleCheck.Message];
        }

        if (await UserDepartmentCheck.FindProblemAsync(input.DepartmentIds, chosen, departments, cancellationToken)
            is { } departmentProblem)
        {
            errors[UserDepartmentCheck.Field] = [departmentProblem];
        }

        if (!ulong.TryParse(version, NumberStyles.None, CultureInfo.InvariantCulture, out var readVersion))
        {
            errors["version"] = ["The version that was read is required."];
        }

        if (errors.Count > 0)
        {
            return new UserResult(UserStatus.Invalid, Errors: errors);
        }

        var user = await users.FindByIdAsync(id, cancellationToken);

        if (user is null)
        {
            return new UserResult(UserStatus.NotFound);
        }

        if (user.RowVersion != readVersion)
        {
            return new UserResult(UserStatus.Stale);
        }

        if (Refusal(callerId, user, input, chosen) is { } refusal)
        {
            return new UserResult(refusal);
        }

        var sameUsername = await users.FindByUsernameAsync(input.Username, cancellationToken);

        if (sameUsername is not null && sameUsername.Id != user.Id)
        {
            return new UserResult(UserStatus.DuplicateUsername);
        }

        var sameEmail = await users.FindByEmailAsync(input.Email, cancellationToken);

        if (sameEmail is not null && sameEmail.Id != user.Id)
        {
            return new UserResult(UserStatus.DuplicateEmail);
        }

        user.SetUsername(input.Username);
        user.SetName(input.FirstName, input.LastName);
        user.SetEmail(input.Email);

        if (input.Password is not null)
        {
            user.SetPasswordHash(passwordHasher.Hash(input.Password));
        }

        return await users.UpdateAsync(user, input.RoleIds, input.DepartmentIds, cancellationToken) switch
        {
            UserSaveOutcome.Saved => new UserResult(UserStatus.Success, new UserDetails(user, chosen, input.DepartmentIds)),
            UserSaveOutcome.DuplicateUsername => new UserResult(UserStatus.DuplicateUsername),
            UserSaveOutcome.DuplicateEmail => new UserResult(UserStatus.DuplicateEmail),
            UserSaveOutcome.UnknownRole => UserRoleCheck.Unknown(),
            UserSaveOutcome.UnknownDepartment => UserDepartmentCheck.Unknown(),
            _ => new UserResult(UserStatus.Stale),
        };
    }

    /// <summary>The admin account's protections come first, so their message wins on one's own account.</summary>
    private static UserStatus? Refusal(long callerId, User user, UserInput input, IReadOnlyList<Role> chosen)
    {
        var keepsAdministratorRole = chosen.Any(role => role.IsAdministrator);

        if (user.IsAdministratorAccount && !string.Equals(input.Username, user.Username, StringComparison.Ordinal))
        {
            return UserStatus.AdministratorRename;
        }

        if (user.IsAdministratorAccount && !keepsAdministratorRole)
        {
            return UserStatus.AdministratorRoleRemoval;
        }

        return user.Id == callerId && !keepsAdministratorRole ? UserStatus.OwnAdministratorRoleRemoval : null;
    }
}
