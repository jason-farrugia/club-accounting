# admin-account Specification

## Purpose

Defines how the default administrator account is seeded in each environment, so that a first login is possible without a committed production password.

## Requirements

### Requirement: Default admin in Development

In the Development environment the system SHALL ensure a user `admin` exists, seeded with password `pass`. No password complexity rule SHALL block this password.

#### Scenario: First start on an empty database

- **WHEN** the API is set up and started in Development against an empty database, following the Readme
- **THEN** exactly one `admin` user exists and login with `admin` / `pass` returns `200`

### Requirement: Admin outside Development needs a configured password

In any other environment the system SHALL seed `admin` only with a password supplied through configuration. A blank value counts as not supplied. Without one, it SHALL create no admin, log a warning and continue starting. It MUST NOT fall back to `pass`.

#### Scenario: No password configured

- **WHEN** the API starts outside Development against an empty database with no admin password configured
- **THEN** no admin is created, a warning is logged and `admin` / `pass` is rejected with `403`

#### Scenario: Password configured

- **WHEN** the API starts outside Development against an empty database with an admin password configured
- **THEN** `admin` can log in with that password, and `pass` is rejected unless it is the configured value

### Requirement: Seeding is idempotent

Seeding SHALL never create a second admin and never change an existing admin's password.

#### Scenario: Restart

- **WHEN** the API is restarted
- **THEN** there is still exactly one `admin` user and its password is unchanged

#### Scenario: Configured password changes later

- **WHEN** an admin exists and the API starts with a different admin password configured
- **THEN** the existing password still works and the new value does not

### Requirement: ADMIN role exists
On startup in every environment the system SHALL create the role with code `ADMIN` and description `Administrator` when no `ADMIN` role exists. Apart from `ADMIN` and `DEPTACC`, no role is seeded. An existing `ADMIN` role SHALL NOT be changed.

#### Scenario: Empty database without an admin password
- **WHEN** the API starts outside Development against an empty migrated database with no admin password configured
- **THEN** the `ADMIN` role exists and no user is created

#### Scenario: Description edited earlier
- **WHEN** the description of `ADMIN` was changed and the API restarts
- **THEN** the changed description is kept and there is one `ADMIN` role

### Requirement: The admin user holds the ADMIN role
On startup the system SHALL give the `ADMIN` role to the `admin` user, whether just seeded or already existing, when that user does not hold it. It SHALL NOT change the password. Repeated or simultaneous startups SHALL NOT fail or create duplicates.

#### Scenario: Empty database
- **WHEN** the API starts against an empty migrated database with an admin password available
- **THEN** the roles are `ADMIN` and `DEPTACC`, and the seeded `admin` holds only `ADMIN`

#### Scenario: Existing database
- **WHEN** a database that already has `admin` is migrated and the API starts, with or without an admin password configured
- **THEN** `admin` holds `ADMIN` and signs in with the same password as before

#### Scenario: Restart
- **WHEN** the API restarts
- **THEN** no role or assignment is added

#### Scenario: Two instances start together
- **WHEN** two API instances start at once against the same database
- **THEN** both start, with one `ADMIN` role, one `DEPTACC` role and one assignment to `admin`

### Requirement: The admin account is protected
The `admin` account MUST NOT be deactivated, renamed (including its letter case) or lose the `ADMIN` role, whoever asks. Such a request SHALL get `409` with the title `The admin account cannot be deactivated.`, `The username of the admin account cannot be changed.` or `The admin account always has the ADMIN role.` and change nothing. Its other data SHALL be editable.

#### Scenario: Deactivate, rename or remove the role
- **WHEN** another administrator tries one of these on `admin`
- **THEN** the response is `409` with the matching title and the account is unchanged

#### Scenario: Other fields
- **WHEN** the names, email, password or photo of `admin` are changed
- **THEN** the change is stored, and a restart does not undo it or create another admin

### Requirement: DEPTACC role exists
On startup in every environment the system SHALL create the role with code `DEPTACC` and description `Department Accountant` when no role with that code, in any letter case, exists. An existing one SHALL NOT be changed. It SHALL NOT be assigned to anyone, and simultaneous startups SHALL NOT fail or create duplicates.

#### Scenario: Database without the role
- **WHEN** the API starts against an empty or existing migrated database without `DEPTACC`
- **THEN** there is exactly one `DEPTACC` role with description `Department Accountant`

#### Scenario: Restart
- **WHEN** the description of `DEPTACC` was edited and the API restarts
- **THEN** the edited description is kept and no role is added
