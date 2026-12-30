# backend-setup Specification

## Purpose

Developers can build and test without a database server, and operators can prepare a persistent database and start the API with environment-specific credentials.

## Requirements

### Requirement: Reproducible backend setup
The backend SHALL support building and testing with the .NET 11 SDK (11.0.x) without SQL Server or Docker. Readme.md SHALL document prerequisites and commands to obtain local SQL Server, configure secrets, migrate, run and test the API.

#### Scenario: Build and test without services
- **WHEN** a developer runs `dotnet build` and `dotnet test` in `backend/` with neither SQL Server nor Docker available
- **THEN** both commands succeed for the solution, including the automated authentication tests

#### Scenario: Start a local instance
- **WHEN** a developer follows the documented Development setup starting with an empty SQL Server database
- **THEN** the API runs and accepts the documented Development login

### Requirement: Persistent authentication data
The committed initial migration SHALL prepare SQL Server to store users with an ID, unique username, salted password hash and creation timestamp, and refresh token hashes with an owning user and expiry.

#### Scenario: Prepare an empty database
- **WHEN** the migration is applied to an empty SQL Server database
- **THEN** the database supports both user and refresh token records and rejects duplicate usernames and refresh tokens referencing nonexistent users

### Requirement: External configuration
The API SHALL accept the database connection string, JWT signing key and non-Development admin password through environment variables or user secrets. The repository MUST NOT contain any connection string, signing key or credential other than the Development default `admin` / `pass`.

#### Scenario: Configured deployment
- **WHEN** an operator supplies the connection string and signing key externally and starts the API against a migrated database
- **THEN** the API uses that database and signs access tokens with the supplied key without requiring edits to tracked files

### Requirement: Missing signing key
The API SHALL require a configured signing key outside Development. Only Development SHALL allow startup using a generated temporary key instead.

#### Scenario: Development without a signing key
- **WHEN** an otherwise configured Development instance starts without a signing key
- **THEN** it can issue and validate tokens using a temporary key for that run

#### Scenario: Missing key in any other environment
- **WHEN** the API starts outside Development without a signing key
- **THEN** startup fails before serving requests with a message identifying the missing JWT signing key

### Requirement: Initial administrator
On startup with no existing `admin`, the API SHALL create `admin` with password `pass` in Development and only with an explicitly configured password in any other environment.

#### Scenario: Development seed
- **WHEN** the API starts in Development against a migrated empty database
- **THEN** exactly one `admin` exists and can log in with `pass` despite its length or complexity

#### Scenario: No password outside Development
- **WHEN** the API starts outside Development with a signing key but no admin password or an empty one and no existing admin
- **THEN** startup continues, logs a warning and creates no admin

#### Scenario: Explicit password outside Development
- **WHEN** the API starts outside Development with a signing key, a configured nonempty admin password and no existing admin
- **THEN** exactly one `admin` is created and can log in with that password
- **AND** `pass` fails unless it was explicitly configured

### Requirement: Preserve existing administrator
Startup SHALL neither duplicate `admin` nor overwrite its password hash, regardless of the current seed settings.

#### Scenario: Repeated startup
- **WHEN** the API restarts with an existing `admin`, including after a change to the configured seed password
- **THEN** exactly one `admin` remains with the original ID and password hash, and the original password still works
