---
type: data-model
title: Persistence and admin seeding
description: The SQL Server schema through EF Core, how migrations are applied, audit columns, and how the default admin account is seeded.
tags: [persistence, ef-core, sql-server, seeding]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-30T14:10:58.669Z
sources:
  - id: openwiki-source-a9dd7abc6d32fd9bfef1d15d
    resource: repo://backend/src/ClubAccounting.Infrastructure/DependencyInjection.cs
  - id: openwiki-source-032b1919f6c9316a393ed8f6
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/AdminSeeder.cs
  - id: openwiki-source-2647c07662e9aaa88f93c2f2
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/AuditingInterceptor.cs
  - id: openwiki-source-ca94e5680ed8e254670f1115
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Migrations/20261230134953_InitialCreate.cs
generated: { by: "copilot", at: "2026-12-30T14:10:58.669Z" }
---

# Persistence and admin seeding

`ClubAccountingDbContext` uses SQL Server. The connection string `ConnectionStrings:ClubAccounting` must be configured; a missing one throws when the context is first configured.

## Schema

The `InitialCreate` migration creates:

- **Users:** `Username`, `NormalizedUsername` (unique index), `PasswordHash`. The normalized upper-case form makes usernames case-insensitive.
- **RefreshTokens:** `UserId` (foreign key, cascade delete), `TokenHash`, `ExpiresAt`.

Both have a `bigint` identity `Id`, a `rowversion`, `CreatedAt` and `UpdatedAt`. `AuditingInterceptor` sets the timestamps in UTC when saving, so application code does not.

## Migrations

The API does not apply migrations at startup. Run, from `backend/` after `dotnet tool restore`:

    dotnet ef database update --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api

The database must be migrated before the API starts, because seeding queries the users table at startup.

## Admin seeding

The hosted service `AdminSeeder` runs on startup and creates `admin` only if it does not exist:

| Environment | Password used |
| --- | --- |
| Development | `pass`; `Admin:Password` is ignored |
| Other | `Admin:Password`; if blank, no admin is created and a warning is logged |

An existing admin is never changed, so changing configuration does not rotate the password. A database first seeded in Development keeps `admin` / `pass`, so do not reuse it elsewhere. If two instances seed at once, the loser of the unique index tolerates the failure.

## Changing the schema

Add or change the entity and its configuration under `Persistence/Configurations`, then add a migration. A test fails when the model and migrations differ (see [testing](testing.md)).
