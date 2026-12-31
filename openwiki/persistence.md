---
type: data-model
title: Persistence and admin seeding
description: The SQL Server schema through EF Core, how migrations are applied by the database installer or EF Core tools, audit columns, and how the default admin account is seeded.
tags: [persistence, ef-core, sql-server, seeding, installer]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T14:34:16.193Z
sources:
  - id: openwiki-source-acffb18d8256c81af8c849bd
    resource: repo://backend/src/ClubAccounting.Api/appsettings.json
  - id: openwiki-source-fd1519e71675c22f79e6bb20
    resource: repo://backend/src/ClubAccounting.DbInstaller/appsettings.json
  - id: openwiki-source-8bc381af501ffd36f5eb7c56
    resource: repo://backend/src/ClubAccounting.DbInstaller/ClubAccounting.DbInstaller.csproj
  - id: openwiki-source-64006f13bac8e616f77519a2
    resource: repo://backend/src/ClubAccounting.DbInstaller/DatabaseMigrator.cs
  - id: openwiki-source-150c9f7567f69710a1dc9b06
    resource: repo://backend/src/ClubAccounting.DbInstaller/FailureMessage.cs
  - id: openwiki-source-ee844b39bf7b0bf86d85b2c2
    resource: repo://backend/src/ClubAccounting.DbInstaller/InstallerConfiguration.cs
  - id: openwiki-source-e7b4aaf8141873cd89d9626d
    resource: repo://backend/src/ClubAccounting.DbInstaller/Program.cs
  - id: openwiki-source-221eca9cbf13241bf72206b9
    resource: repo://backend/src/ClubAccounting.DbInstaller/TargetDatabase.cs
  - id: openwiki-source-a9dd7abc6d32fd9bfef1d15d
    resource: repo://backend/src/ClubAccounting.Infrastructure/DependencyInjection.cs
  - id: openwiki-source-032b1919f6c9316a393ed8f6
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/AdminSeeder.cs
  - id: openwiki-source-2647c07662e9aaa88f93c2f2
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/AuditingInterceptor.cs
  - id: openwiki-source-ca94e5680ed8e254670f1115
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Migrations/20261230134953_InitialCreate.cs
generated: { by: "copilot", at: "2026-12-31T14:34:16.193Z" }
---

# Persistence and admin seeding

`ClubAccountingDbContext` uses SQL Server. The connection string `ConnectionStrings:ClubAccounting` must be configured; the API's committed `appsettings.json` defaults it to `localhost`, database `ClubAccounting`, with Windows authentication and no credentials. In the API, a missing one throws when the context is first configured. The [database installer](#database-installer) reads the same setting and checks it itself.

## Schema

The `InitialCreate` migration creates:

- **Users:** `Username`, `NormalizedUsername` (unique index), `PasswordHash`. The normalized upper-case form makes usernames case-insensitive.
- **RefreshTokens:** `UserId` (foreign key, cascade delete), `TokenHash`, `ExpiresAt`.

Both have a `bigint` identity `Id`, a `rowversion`, `CreatedAt` and `UpdatedAt`. `AuditingInterceptor` sets the timestamps in UTC when saving, so application code does not.

## Migrations

The API does not apply migrations at startup. The database must be migrated before the API starts, because seeding queries the users table at startup. There are two ways to do it, both from `backend/`: the installer, or the EF Core tools (after `dotnet tool restore`), which use the API's configuration:

    dotnet ef database update --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api

## Database installer

    dotnet run --project src/ClubAccounting.DbInstaller

`ClubAccounting.DbInstaller` takes no arguments. It creates the database if it does not exist and applies pending migrations, or reports that the database is up to date. It never drops a database, seeds no users and needs no signing key or admin password.

### Configuration

It reads only `ConnectionStrings:ClubAccounting`. From highest precedence:

1. environment variable `ConnectionStrings__ClubAccounting`;
2. .NET user secrets, under the API's `UserSecretsId` `club-accounting-api`, so one secret serves both programs. Unlike the API, the installer reads them in every environment;
3. its own `appsettings.json`, loaded from the application folder, not the current directory.

The committed file targets `localhost`, database `ClubAccounting`, with Windows authentication and no credentials. Docker, Linux and LocalDB users need an override. The API does not read this file; it has its own default, so an override or edit must point both at the same server and database.

### Failures

It exits with `0` on success and `1` on failure. A missing, empty or unparsable connection string, or one naming no database, is rejected before connecting with a message that names the setting. A database name is required because tables would otherwise land in the login's default database. Output never includes the connection string: the parser's message is suppressed, SQL Server errors show their own message, and any other exception shows only its type name. A broken settings file therefore appears only as an exception type.

Creating a database, rerunning and upgrading had not been verified against a real SQL Server when the installer was added.

## Admin seeding

The hosted service `AdminSeeder` runs on startup and creates `admin` only if it does not exist:

| Environment | Password used |
| --- | --- |
| Development | `pass`; `Admin:Password` is ignored |
| Other | `Admin:Password`; if blank, no admin is created and a warning is logged |

An existing admin is never changed, so changing configuration does not rotate the password. A database first seeded in Development keeps `admin` / `pass`, so do not reuse it elsewhere. If two instances seed at once, the loser of the unique index tolerates the failure.

## Changing the schema

Add or change the entity and its configuration under `Persistence/Configurations`, then add a migration. A test fails when the model and migrations differ (see [testing](testing.md)).
