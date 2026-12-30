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
