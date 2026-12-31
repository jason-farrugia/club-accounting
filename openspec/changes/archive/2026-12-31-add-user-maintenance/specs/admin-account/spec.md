# Spec Delta

## ADDED Requirements

### Requirement: The admin account is protected
The `admin` account MUST NOT be deactivated, renamed (including its letter case) or lose the `ADMIN` role, whoever asks. Such a request SHALL get `409` with the title `The admin account cannot be deactivated.`, `The username of the admin account cannot be changed.` or `The admin account always has the ADMIN role.` and change nothing. Its other data SHALL be editable.

#### Scenario: Deactivate, rename or remove the role
- **WHEN** another administrator tries one of these on `admin`
- **THEN** the response is `409` with the matching title and the account is unchanged

#### Scenario: Other fields
- **WHEN** the names, email, password or photo of `admin` are changed
- **THEN** the change is stored, and a restart does not undo it or create another admin
