using ClubAccounting.Application.Common;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Roles;

public class CreateRoleHandler(IRoleRepository roles)
{
    public async Task<RoleResult> HandleAsync(string? code, string? description, CancellationToken cancellationToken)
    {
        var input = CodeDescriptionInput.Trimmed(code, description);
        var errors = input.Validate(Role.CodeMaxLength, Role.DescriptionMaxLength);

        if (errors.Count > 0)
        {
            return new RoleResult(RoleStatus.Invalid, Errors: errors);
        }

        if (await roles.FindByCodeAsync(input.Code, cancellationToken) is not null)
        {
            return new RoleResult(RoleStatus.DuplicateCode);
        }

        var role = new Role(input.Code, input.Description);

        return await roles.AddAsync(role, cancellationToken) == RoleSaveOutcome.Saved
            ? new RoleResult(RoleStatus.Success, role)
            : new RoleResult(RoleStatus.DuplicateCode);
    }
}
