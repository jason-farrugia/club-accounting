using System.Globalization;
using ClubAccounting.Application.Common;
using ClubAccounting.Domain.Entities;

namespace ClubAccounting.Application.Roles;

public class UpdateRoleHandler(IRoleRepository roles)
{
    /// <param name="version">The row version that was read, as a decimal number.</param>
    public async Task<RoleResult> HandleAsync(
        long id,
        string? code,
        string? description,
        string? version,
        CancellationToken cancellationToken)
    {
        var input = CodeDescriptionInput.Trimmed(code, description);
        var errors = input.Validate(Role.CodeMaxLength, Role.DescriptionMaxLength);

        if (!ulong.TryParse(version, NumberStyles.None, CultureInfo.InvariantCulture, out var readVersion))
        {
            errors["version"] = ["The version that was read is required."];
        }

        if (errors.Count > 0)
        {
            return new RoleResult(RoleStatus.Invalid, Errors: errors);
        }

        var role = await roles.FindByIdAsync(id, cancellationToken);

        if (role is null)
        {
            return new RoleResult(RoleStatus.NotFound);
        }

        if (role.RowVersion != readVersion)
        {
            return new RoleResult(RoleStatus.Stale);
        }

        if (role.IsSystem && !string.Equals(input.Code, role.Code, StringComparison.Ordinal))
        {
            return new RoleResult(RoleStatus.ProtectedRole, role);
        }

        var sameCode = await roles.FindByCodeAsync(input.Code, cancellationToken);

        if (sameCode is not null && sameCode.Id != role.Id)
        {
            return new RoleResult(RoleStatus.DuplicateCode);
        }

        role.SetCode(input.Code);
        role.SetDescription(input.Description);

        return await roles.UpdateAsync(role, cancellationToken) switch
        {
            RoleSaveOutcome.Saved => new RoleResult(RoleStatus.Success, role),
            RoleSaveOutcome.DuplicateCode => new RoleResult(RoleStatus.DuplicateCode),
            _ => new RoleResult(RoleStatus.Stale),
        };
    }
}
