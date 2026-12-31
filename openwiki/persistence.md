---
type: data-model
title: Persistence, departments, roles and seeding
description: The SQL Server schema through EF Core, how migrations are applied by the database installer or EF Core tools, audit columns, the user, photo, role and department tables, user deactivation, and how the ADMIN and DEPTACC roles and default admin account are seeded.
tags: [persistence, ef-core, sql-server, seeding, installer, roles, users, departments]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T17:48:42.725Z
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
  - id: openwiki-source-5c11b95dc38ddfb1cd55c924
    resource: repo://backend/src/ClubAccounting.Domain/Entities/User.cs
  - id: openwiki-source-a9dd7abc6d32fd9bfef1d15d
    resource: repo://backend/src/ClubAccounting.Infrastructure/DependencyInjection.cs
  - id: openwiki-source-032b1919f6c9316a393ed8f6
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/AdminSeeder.cs
  - id: openwiki-source-2647c07662e9aaa88f93c2f2
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/AuditingInterceptor.cs
  - id: openwiki-source-ca94e5680ed8e254670f1115
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Migrations/20261230134953_InitialCreate.cs
  - id: openwiki-source-1f162ba7e57226743b0b2d30
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Migrations/20261231151014_AddRoles.cs
  - id: openwiki-source-e3fdb4aff9e1aa471fd77be4
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Migrations/20261231162117_AddUserMaintenance.cs
  - id: openwiki-source-ac7a554edc779e97303b88b3
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Migrations/20261231172733_AddDepartments.cs
generated: { by: "copilot", at: "2026-12-31T17:48:42.725Z" }
---

# Persistence, departments, roles and seeding

`ClubAccountingDbContext` uses SQL Server. The connection string `ConnectionStrings:ClubAccounting` must be configured; the API's committed `appsettings.json` defaults it to `localhost`, database `ClubAccounting`, with Windows authentication and no credentials. In the API, a missing one throws when the context is first configured. The [database installer](#database-installer) reads the same setting and checks it itself.

## Schema

The `InitialCreate` migration creates:

- **Users:** `Username`, `NormalizedUsername` (unique index), `PasswordHash`. The normalized upper-case form makes usernames case-insensitive.
- **RefreshTokens:** `UserId` (foreign key, cascade delete), `TokenHash`, `ExpiresAt`.

The `AddRoles` migration adds:

- **Roles:** `Code` (at most 10 characters), `NormalizedCode` (unique index), `Description` (at most 100) and `NormalizedDescription`. The upper-case columns make uniqueness, search and sorting ignore letter case whatever the collation.
- **UserRoles:** `UserId` and `RoleId`, unique as a pair, so a user can hold several roles. Deleting a user cascades; deleting a role that is assigned is refused by the database (`Restrict`).

The `AddUserMaintenance` migration adds:

- **Users columns:** `FirstName`, `LastName` (at most 100), `Email` (at most 256), a normalized upper-case form of each, and `IsActive`. The name and email columns are nullable, so users stored before them stay valid; the fields become mandatory when the user is next saved through the API. `NormalizedEmail` has a unique index filtered to non-null values.
- **UserPhotos:** `UserId` (unique foreign key, cascade delete), `ContentType` and `Content` (`varbinary(max)`). Photos sit apart from `Users`, so login and lists load no image bytes.

`IsActive` has a database default of true, edited into the migration by hand so existing users stay active. Keep that edit if the migration is ever regenerated. Users are never deleted: [deactivation](architecture.md#user-maintenance) clears `IsActive` and keeps the row, roles and photo.

The `AddDepartments` migration adds:

- **Departments:** the same shape as `Roles`: `Code` (at most 10), `NormalizedCode` (unique index), `Description` (at most 100) and `NormalizedDescription`.
- **UserDepartments:** `UserId` and `DepartmentId`, unique as a pair. Deleting a user cascades; deleting an assigned department is refused by the database (`Restrict`).

All tables have a `bigint` identity `Id`, a `rowversion`, `CreatedAt` and `UpdatedAt`. `AuditingInterceptor` sets the timestamps in UTC when saving, so application code does not.

User, role and department updates rely on the `rowversion` to refuse stale saves (see [architecture](architecture.md)). Role and department deletion use `ExecuteDeleteAsync`, without a row version check, so an edit made meanwhile does not fail it.

## Migrations

The API does not apply migrations at startup. The database must be migrated before the API starts, because seeding queries the role and user tables at startup. An existing database therefore needs `AddRoles`, `AddUserMaintenance` and `AddDepartments` applied before the new API starts. There are two ways to do it, both from `backend/`: the installer, or the EF Core tools (after `dotnet tool restore`), which use the API's configuration:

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

## Role and admin seeding

`AddDepartments` had not been applied to a real SQL Server when department maintenance was added; the tests use SQLite.

The hosted service `AdminSeeder` runs on startup, in every environment, and does four things in order, each only when missing:

1. creates the role `ADMIN` with description `Administrator`;
2. creates the role `DEPTACC` with description `Department Accountant`;
3. creates the user `admin`;
4. gives the user `admin`, if there is one, the `ADMIN` role.

| Environment | Password used to create `admin` |
| --- | --- |
| Development | `pass`; `Admin:Password` is ignored |
| Other | `Admin:Password`; if blank, no admin is created and a warning is logged (the roles are still created) |

An existing role or account is never changed, so an edited role description survives, an existing role coded `DEPTACC` in any letter case is kept and treated as the system role, changing configuration does not rotate the password, and a database that already had `admin` gets the role without a password change. Because the assignment is its own step, it is also restored on the next start if it was removed. A database first seeded in Development keeps `admin` / `pass`, so do not reuse it elsewhere. If two instances seed at once, a failed insert is tolerated when the record then exists.

The seeded `admin` has no name, email or photo, and the password rule for [user maintenance](architecture.md#user-maintenance) does not apply to the seeded password.

The database installer seeds nothing.

## Changing the schema

Add or change the entity and its configuration under `Persistence/Configurations`, then add a migration. A test fails when the model and migrations differ (see [testing](testing.md)).
