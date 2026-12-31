# Spec Delta

## Purpose

Lets a developer or operator create or upgrade the application's SQL Server database by running one program, configured by a single connection string.

## ADDED Requirements

### Requirement: One command creates or upgrades the database

Running the database installer with no arguments SHALL create the target database if it does not exist and apply all pending migrations. It SHALL ask no questions and, on success, exit with code `0`. It SHALL NOT drop or recreate a database.

#### Scenario: Database does not exist

- **WHEN** `dotnet run --project backend/src/ClubAccounting.DbInstaller` runs against a SQL Server without the target database
- **THEN** the database is created with all migrations applied and the exit code is `0`

#### Scenario: Older database

- **WHEN** the installer runs against a database that lacks some migrations
- **THEN** only the pending migrations are applied, existing data is kept and the exit code is `0`

#### Scenario: Up-to-date database

- **WHEN** the installer runs a second time against the same database
- **THEN** nothing changes, it reports that the database is up to date and the exit code is `0`

### Requirement: The installer creates the schema only

The installer SHALL seed no users or other application accounts, and SHALL NOT need an access token signing key or an admin password.

#### Scenario: No API settings

- **WHEN** the installer runs against an empty server with no signing key or admin password configured
- **THEN** it succeeds and the new database holds no users

### Requirement: One connection string sets the target

The target SHALL be set by the single setting `ConnectionStrings:ClubAccounting`, the same key the API uses. The installer SHALL use its value as written, without changing any option. There SHALL be no separate server, database, user or password settings.

#### Scenario: Changed settings file

- **WHEN** the connection string in the installer's `appsettings.json` is changed to name another server or database
- **THEN** the next run targets that server and database

#### Scenario: Run from another directory

- **WHEN** the installer is started from a directory other than its own
- **THEN** it reads the `appsettings.json` beside the application and targets the same database

### Requirement: Committed default connection string

The installer SHALL ship with a committed `appsettings.json` whose connection string names server `localhost` and database `ClubAccounting`, uses Windows (integrated) authentication and trusts the server certificate. It SHALL contain no user name or password.

#### Scenario: Default local installation

- **WHEN** the installer runs without any override on Windows with a default local SQL Server that accepts the current Windows user
- **THEN** it creates or upgrades the database `ClubAccounting` there

### Requirement: Connection string overrides

User secrets SHALL override `appsettings.json`, and the environment variable `ConnectionStrings__ClubAccounting` SHALL override both. User secrets SHALL be read however the installer is started, whether or not an environment name is set.

#### Scenario: User secrets

- **WHEN** a connection string is set in user secrets and no environment variable or environment name is set
- **THEN** the installer uses the value from user secrets

#### Scenario: Environment variable

- **WHEN** the environment variable is set and user secrets and `appsettings.json` hold other values
- **THEN** the installer uses the value of the environment variable

### Requirement: Unusable configuration is rejected

The installer SHALL stop with a non-zero exit code and a message naming `ConnectionStrings:ClubAccounting`, without contacting a server, when the connection string is missing, empty, cannot be parsed or names no database.

#### Scenario: Missing or empty

- **WHEN** the effective connection string is absent, empty or only whitespace
- **THEN** the installer reports an error naming the setting and exits with a non-zero code

#### Scenario: Cannot be parsed

- **WHEN** the connection string is malformed or has an unknown option
- **THEN** the installer reports an error naming the setting and exits with a non-zero code

#### Scenario: No database name

- **WHEN** the connection string names a server but no database
- **THEN** the installer reports an error naming the setting and creates no tables in any database

### Requirement: The result is reported

On success the installer SHALL print the server name, the database name and whether migrations were applied or the database was already up to date.

#### Scenario: Migrations applied

- **WHEN** a run applies one or more migrations
- **THEN** the output names the server and database and says that migrations were applied

#### Scenario: Nothing to apply

- **WHEN** a run finds no pending migration
- **THEN** the output names the server and database and says that the database is up to date

### Requirement: Failures are readable

When the server is unreachable, sign-in is refused or a migration fails, the installer SHALL print a short, readable message and exit with a non-zero code.

#### Scenario: Server unreachable

- **WHEN** no SQL Server answers at the configured address
- **THEN** a readable message is printed and the exit code is not `0`

#### Scenario: Sign-in refused

- **WHEN** the server rejects the sign-in
- **THEN** a readable message is printed and the exit code is not `0`

#### Scenario: Migration error

- **WHEN** applying a migration fails
- **THEN** a readable message is printed and the exit code is not `0`

### Requirement: Secrets are never printed

No output of the installer, including log lines and error messages, SHALL contain the password or the full connection string.

#### Scenario: Successful run with a SQL login

- **WHEN** the installer succeeds using a connection string with a password
- **THEN** no output contains the password or the full connection string

#### Scenario: Failed run

- **WHEN** a run fails, including because the connection string cannot be parsed
- **THEN** no output contains the password or the full connection string

### Requirement: Documented use of the installer

`Readme.md` SHALL explain how to run the installer, change its connection string and override it with a SQL login through user secrets or the environment variable, and that the API must point to the same server and database.

#### Scenario: SQL Server in Docker or on Linux

- **WHEN** a developer without Windows authentication follows the Readme to supply a SQL login
- **THEN** the installer creates the database that the API is then configured to use
