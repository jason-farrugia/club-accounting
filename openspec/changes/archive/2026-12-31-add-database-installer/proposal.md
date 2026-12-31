# Proposal

## Why

Creating the application's database takes the .NET tool restore and a two-project `dotnet ef` command today. It should be as easy as running one program.

## What Changes

- Add a console database installer, `ClubAccounting.DbInstaller`, that creates the database if needed and applies the pending migrations to SQL Server, with no arguments or questions.
- The target is one connection string, `ConnectionStrings:ClubAccounting`, taken from the environment variable, user secrets (shared with the API) or the installer's own committed `appsettings.json`, in that order.
- The committed default holds no credentials: server `localhost`, database `ClubAccounting`, integrated security, `TrustServerCertificate=True`. This relaxes the current rule that no connection string is committed.
- The installer reports the server, the database and the outcome, signals failure with a non-zero exit code, and never prints the password or the full connection string.
- `Readme.md` explains how to run and configure the installer.
- Out of scope: seeding users, new or changed migrations, any API or user interface change, and automated tests for the installer (the requester's choice). Existing ways to migrate keep working.

## Capabilities

### New Capabilities
- `database-installation`: creating and updating the application's database with a standalone installer, including its configuration, output, exit codes and documentation.

### Modified Capabilities
- `service-configuration`: "Secrets come from configuration" now allows one committed connection string without credentials, the installer's default.

## Impact

- New console project `backend/src/ClubAccounting.DbInstaller` in `backend/ClubAccounting.slnx`, using the database model and migrations of `ClubAccounting.Infrastructure`; it does not depend on the API.
- Central package versions in `backend/Directory.Packages.props`, only if the build needs new references.
- `Readme.md`.
- No change to the API, Infrastructure or the database schema. Building and testing still need no SQL Server or Docker.
- A developer's existing user secret for the API also applies to the installer.
- Creating a real database and the second run cannot be verified in the factory environment unless SQL Server credentials are supplied.
