# Proposal

## Why

Creating the application's database takes the EF Core command-line tool and a command that names two projects. It should be as easy as running one program.

## What Changes

- Add a console database installer, `backend/src/ClubAccounting.DbInstaller`, to the backend solution. It uses the existing database model and migrations and adds none.
- `dotnet run --project backend/src/ClubAccounting.DbInstaller`, with no arguments or questions, creates the SQL Server database if needed, applies pending migrations and reports the result with an exit code.
- The target is one connection string, under the API's key `ConnectionStrings:ClubAccounting`. A committed default without credentials (`localhost`, database `ClubAccounting`, Windows authentication, trusted certificate) can be overridden by user secrets and by `ConnectionStrings__ClubAccounting`.
- The installer needs no JWT signing key or admin password and seeds no users.
- `Readme.md` explains how to run and configure it.
- The rule that no connection string is committed is narrowed: the installer's default without credentials is allowed.

Out of scope: user interface or API changes, API configuration changes, new migrations, and dropping or recreating databases. The API still does not migrate at startup.

## Capabilities

### New Capabilities

- `database-installer`: how the database is created and upgraded by running the installer, how its target is configured, what it reports and how it fails.

### Modified Capabilities

- `service-configuration`: "Secrets come from configuration" now allows the installer's committed connection string without credentials.

## Impact

- New console project in the backend solution, depending on the existing Infrastructure project but not on the API, with tests that need no SQL Server or Docker.
- At most a small change to how Infrastructure registers its database access.
- `Readme.md`.

## Assumptions

- The installer shares the API's user secrets store, so a connection string set there once serves both. The installer reads it in every environment; the API still reads it in Development only.
- The only configuration sources are the installer's `appsettings.json`, user secrets and environment variables. Command-line arguments and per-environment settings files have no effect.
- `dotnet ef database update` keeps working and stays documented.
