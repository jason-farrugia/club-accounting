namespace ClubAccounting.Application.Users;

public enum UserStatus
{
    Success,
    Invalid,
    NotFound,
    Stale,
    DuplicateUsername,
    DuplicateEmail,
    AdministratorDeactivation,
    AdministratorRename,
    AdministratorRoleRemoval,
    OwnDeactivation,
    OwnAdministratorRoleRemoval,
}
