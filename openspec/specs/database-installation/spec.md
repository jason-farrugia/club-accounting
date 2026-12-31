# database-installation Specification

## Purpose

Defines how the application's SQL Server database is created and updated by running a standalone console installer, how it is configured and what it reports.

## Requirements

### Requirement: Create and update the database
Run with no arguments, the installer SHALL create the configured database if it does not exist and apply all pending migrations, without asking questions. It MUST NOT drop or recreate a database.

#### Scenario: Database does not exist
- **WHEN** the installer runs against a SQL Server without the configured database
- **THEN** the database is created with all migrations applied and the exit code is `0`

#### Scenario: Database is up to date
- **WHEN** the installer runs a second time
- **THEN** nothing changes, it reports that the database is up to date and the exit code is `0`

#### Scenario: Older database
- **WHEN** the installer runs against a database that lacks some migrations
- **THEN** only the pending migrations are applied, existing data is kept and the exit code is `0`

### Requirement: Schema only
The installer SHALL create the schema only and MUST NOT add users. It SHALL run without a token signing key or admin password configured. The API keeps seeding the admin as before.

#### Scenario: No API secrets configured
- **WHEN** the installer creates a database with no signing key or admin password configured
- **THEN** it succeeds and the database holds no users

### Requirement: One connection string from three sources
The target SHALL be set only by `ConnectionStrings:ClubAccounting`, taken from, highest first: the environment variable `ConnectionStrings__ClubAccounting`, .NET user secrets with id `club-accounting-api`, then the installer's `appsettings.json`. User secrets SHALL be read with or without an environment name. The value SHALL be used with its options unchanged.

#### Scenario: Settings file only
- **WHEN** the connection string in `appsettings.json` is changed and no user secret or environment variable is set
- **THEN** the installer targets the changed server and database

#### Scenario: User secret set
- **WHEN** a user secret holds the connection string and no environment name or environment variable is set
- **THEN** the user secret is used instead of `appsettings.json`

#### Scenario: Environment variable set
- **WHEN** the environment variable and a user secret both hold a connection string
- **THEN** the environment variable is used

### Requirement: Committed default connection string
The installer SHALL ship an `appsettings.json` holding only `ConnectionStrings:ClubAccounting`, with server `localhost`, database `ClubAccounting`, integrated security and `TrustServerCertificate=True`, and no credentials. It SHALL read the file from its own folder, not the current directory.

#### Scenario: Run from another directory
- **WHEN** the installer is started from a directory other than its project folder
- **THEN** it uses the same settings file and targets the same database

### Requirement: Invalid connection string is rejected
The installer SHALL exit with a non-zero code and an error naming `ConnectionStrings:ClubAccounting` when the value is missing, empty, cannot be parsed or names no database. It MUST NOT then create or change any database.

#### Scenario: Missing or empty value
- **WHEN** the connection string is missing or empty
- **THEN** the error names `ConnectionStrings:ClubAccounting` and the exit code is not `0`

#### Scenario: Unparsable value
- **WHEN** the value is not a valid SQL Server connection string
- **THEN** the error names the setting without repeating any part of the value, and the exit code is not `0`

#### Scenario: No database named
- **WHEN** the value names a server but no database
- **THEN** the error names the setting, the exit code is not `0` and no tables are created in any default database

### Requirement: Result and failures are reported
On success the installer SHALL print the server name, the database name and whether migrations were applied or the database was already up to date, and exit with `0`. On any failure it SHALL print a short, readable message without a stack trace and exit with a non-zero code.

#### Scenario: Migrations applied
- **WHEN** the installer applies one or more migrations
- **THEN** it prints the server, the database and that migrations were applied

#### Scenario: Server unreachable or sign-in refused
- **WHEN** the server cannot be reached or refuses the sign-in
- **THEN** a short message is printed without a stack trace and the exit code is not `0`

#### Scenario: Migration fails
- **WHEN** applying a migration fails
- **THEN** a short message is printed without a stack trace and the exit code is not `0`

### Requirement: Secrets are never printed
No output of the installer, including error messages, SHALL contain the password or the full connection string.

#### Scenario: Failed sign-in with a SQL login
- **WHEN** a connection string with a password is refused by the server
- **THEN** the output contains neither the password nor the connection string

### Requirement: Documented installer
`Readme.md` SHALL explain how to run the installer, change its connection string, override it with a SQL login through user secrets or `ConnectionStrings__ClubAccounting`, and that the API must be pointed at the same server and database. It SHALL note that LocalDB and Docker users need an override.

#### Scenario: Following the Readme with Docker
- **WHEN** a developer using SQL Server in Docker follows the Readme
- **THEN** they can supply a SQL login, run the installer and point the API at the same database
