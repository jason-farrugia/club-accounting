namespace ClubAccounting.Application.Users;

public enum UserSaveOutcome
{
    Saved,
    DuplicateUsername,
    DuplicateEmail,
    UnknownRole,
    Stale,
}
