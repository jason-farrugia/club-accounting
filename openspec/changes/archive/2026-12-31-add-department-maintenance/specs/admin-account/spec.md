# Spec Delta

## ADDED Requirements

### Requirement: DEPTACC role exists
On startup in every environment the system SHALL create the role with code `DEPTACC` and description `Department Accountant` when no role with that code, in any letter case, exists. An existing one SHALL NOT be changed. It SHALL NOT be assigned to anyone, and simultaneous startups SHALL NOT fail or create duplicates.

#### Scenario: Database without the role
- **WHEN** the API starts against an empty or existing migrated database without `DEPTACC`
- **THEN** there is exactly one `DEPTACC` role with description `Department Accountant`

#### Scenario: Restart
- **WHEN** the description of `DEPTACC` was edited and the API restarts
- **THEN** the edited description is kept and no role is added

## MODIFIED Requirements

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
