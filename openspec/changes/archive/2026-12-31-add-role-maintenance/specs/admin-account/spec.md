# Spec Delta

## ADDED Requirements

### Requirement: ADMIN role exists
On startup in every environment the system SHALL create the role with code `ADMIN` and description `Administrator` when no `ADMIN` role exists. No other role is seeded. An existing `ADMIN` role SHALL NOT be changed.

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
- **THEN** there is exactly one role, `ADMIN`, held by the seeded `admin`

#### Scenario: Existing database
- **WHEN** a database that already has `admin` is migrated and the API starts, with or without an admin password configured
- **THEN** `admin` holds `ADMIN` and signs in with the same password as before

#### Scenario: Restart
- **WHEN** the API restarts
- **THEN** no role or assignment is added

#### Scenario: Two instances start together
- **WHEN** two API instances start at once against the same database
- **THEN** both start, with one `ADMIN` role and one assignment to `admin`
