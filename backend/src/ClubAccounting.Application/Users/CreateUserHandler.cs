using ClubAccounting.Application.Authentication;
using ClubAccounting.Application.Departments;
using ClubAccounting.Application.Roles;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Users;

public class CreateUserHandler(
    IUserRepository users,
    IRoleRepository roles,
    IDepartmentRepository departments,
    IPasswordHasher passwordHasher)
{
    public async Task<UserResult> HandleAsync(UserData data, CancellationToken cancellationToken)
    {
        var input = UserInput.From(data);
        var errors = input.Validate(passwordRequired: true);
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

        if (errors.Count > 0)
        {
            return new UserResult(UserStatus.Invalid, Errors: errors);
        }

        if (await users.FindByUsernameAsync(input.Username, cancellationToken) is not null)
        {
            return new UserResult(UserStatus.DuplicateUsername);
        }

        if (await users.FindByEmailAsync(input.Email, cancellationToken) is not null)
        {
            return new UserResult(UserStatus.DuplicateEmail);
        }

        var user = new User(input.Username, passwordHasher.Hash(input.Password!));
        user.SetName(input.FirstName, input.LastName);
        user.SetEmail(input.Email);

        return await users.AddAsync(user, input.RoleIds, input.DepartmentIds, cancellationToken) switch
        {
            UserSaveOutcome.Saved => new UserResult(UserStatus.Success, new UserDetails(user, chosen, input.DepartmentIds)),
            UserSaveOutcome.DuplicateUsername => new UserResult(UserStatus.DuplicateUsername),
            UserSaveOutcome.DuplicateEmail => new UserResult(UserStatus.DuplicateEmail),
            UserSaveOutcome.UnknownRole => UserRoleCheck.Unknown(),
            UserSaveOutcome.UnknownDepartment => UserDepartmentCheck.Unknown(),
            var outcome => throw new InvalidOperationException($"Adding a user cannot end as {outcome}."),
        };
    }
}
