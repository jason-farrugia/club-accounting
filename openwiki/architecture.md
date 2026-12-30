---
type: architecture
title: Backend architecture and persistence
description: How the API composes the login use case, maps entities to SQL Server and seeds admin at startup.
tags: [backend, architecture, ef-core, sql-server, seeding]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-30T14:16:43.064Z
sources:
  - id: openwiki-source-aa08deda418eb5f5452cd1b0
    resource: repo://backend/src/ClubAccounting.Api/Program.cs
  - id: openwiki-source-ee98a56c6491895356698ba7
    resource: repo://backend/src/ClubAccounting.Application/ClubAccounting.Application.csproj
  - id: openwiki-source-15e41a3d06ed8a5e801f0156
    resource: repo://backend/src/ClubAccounting.Domain/ClubAccounting.Domain.csproj
  - id: openwiki-source-8c4254052ec3e30079bb6dc9
    resource: repo://backend/src/ClubAccounting.Infrastructure/ClubAccounting.Infrastructure.csproj
  - id: openwiki-source-a9dd7abc6d32fd9bfef1d15d
    resource: repo://backend/src/ClubAccounting.Infrastructure/DependencyInjection.cs
  - id: openwiki-source-15d8ea5c674281160dca4f9c
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/ClubAccountingDbContext.cs
  - id: openwiki-source-7ea745a33355b3be496692ac
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Migrations/20261230140507_Initial.cs
  - id: openwiki-source-2425da598318df9c54f10349
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Seeding/AdminSeeder.cs
generated: { by: "copilot", at: "2026-12-30T14:16:43.064Z" }
---
# Backend architecture and persistence

## Where a change belongs

`ClubAccounting.Api/Program.cs` connects controllers and bearer security to Application and Infrastructure. Keep HTTP decisions in Api and use-case decisions in Application. For example, Application registers a scoped `LoginHandler`; Infrastructure supplies its scoped lookup and refresh store and singleton password and token services. See [Login and bearer authentication](authentication.md) for the request flow.

Application references only Domain. Infrastructure references both Application (to implement its interfaces) and Domain directly (to map its entities). Domain uses guard clauses but has no EF Core or ASP.NET Core dependency. Put new mappings in Infrastructure: `ClubAccountingDbContext` discovers configurations in its own assembly.

## Storage rules

The initial SQL Server migration gives `Users` a unique username index, password hash and audit timestamps. Each `RefreshTokens` row requires a user, a 32-byte hash and an expiry. Deleting a user cascades to their refresh rows.

The context stamps auditable entities in UTC on save, setting creation time only on insert. SQL Server generates `rowversion`; other providers use a concurrency counter incremented by the context. SQLite tests therefore do not exercise SQL Server's native version generation.

## First startup and restarts

[Migrate before starting](quickstart.md). The hosted `AdminSeeder` queries `Users` before choosing a password. An existing `admin` ends the operation immediately, so changing configuration and restarting **does not rotate a password**. Do not reuse a Development database for deployment.

For a new account, Development uses `pass`. All other environments read `Admin:Password`; a missing or empty value logs a warning and skips creation. The seeder hashes the password before saving. If concurrent hosts race to insert, SQL Server duplicate errors 2601 and 2627 are accepted only after a fresh query confirms that `admin` exists.
