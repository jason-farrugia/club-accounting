---
type: architecture
title: Back-end architecture
description: Projects of the ClubAccounting .NET 11 solution, their dependency direction, the composition root and where new code belongs.
tags: [architecture, dotnet, backend]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T10:26:33.099Z
sources:
  - id: openwiki-source-ceee6ba5f76e0fe358382a05
    resource: repo://backend/Directory.Build.props
  - id: openwiki-source-427a26124cc464b6ae4139f3
    resource: repo://backend/Directory.Packages.props
  - id: openwiki-source-aa08deda418eb5f5452cd1b0
    resource: repo://backend/src/ClubAccounting.Api/Program.cs
  - id: openwiki-source-0ec02eb03588574dab99402f
    resource: repo://backend/src/ClubAccounting.Application/Authentication/LoginHandler.cs
  - id: openwiki-source-8bc381af501ffd36f5eb7c56
    resource: repo://backend/src/ClubAccounting.DbInstaller/ClubAccounting.DbInstaller.csproj
  - id: openwiki-source-64006f13bac8e616f77519a2
    resource: repo://backend/src/ClubAccounting.DbInstaller/DatabaseMigrator.cs
  - id: openwiki-source-e7b4aaf8141873cd89d9626d
    resource: repo://backend/src/ClubAccounting.DbInstaller/Program.cs
  - id: openwiki-source-15e41a3d06ed8a5e801f0156
    resource: repo://backend/src/ClubAccounting.Domain/ClubAccounting.Domain.csproj
  - id: openwiki-source-a9dd7abc6d32fd9bfef1d15d
    resource: repo://backend/src/ClubAccounting.Infrastructure/DependencyInjection.cs
generated: { by: "copilot", at: "2026-12-31T10:26:33.099Z" }
---

# Back-end architecture

The back end is one solution, `backend/ClubAccounting.slnx`, holding a club accounting API and a console database installer. So far it only implements [login](authentication.md) and its [storage](persistence.md); there are no accounting features yet.

## Projects and dependency direction

| Project | Responsibility | References |
| --- | --- | --- |
| `ClubAccounting.Domain` | Entities (`User`, `RefreshToken`), base types and lookup helpers | none (only `Ardalis.GuardClauses`) |
| `ClubAccounting.Application` | Use cases (`LoginHandler`) and the interfaces they need | Domain |
| `ClubAccounting.Infrastructure` | EF Core, repositories, migrations, admin seeding, hashing and token issuing | Application, Domain |
| `ClubAccounting.Api` | Minimal API endpoint, request/response contracts, JWT bearer setup, composition root | Application, Infrastructure |
| `ClubAccounting.DbInstaller` | Console program that creates and migrates the SQL Server database; a second composition root | Infrastructure |

Dependencies point inwards. Application declares `IUserRepository`, `IRefreshTokenRepository`, `IPasswordHasher` and `ITokenIssuer`; Infrastructure implements them.

## Composition

`Program.cs` calls `AddApplication()`, `AddInfrastructure(configuration, isDevelopment)` and `AddApiAuthentication()`, then maps the login endpoint. Each layer registers its own services, and the environment is passed to Infrastructure as a boolean that controls the temporary signing key and admin seeding.

The [database installer](persistence.md) is the second composition root. It does not call `AddInfrastructure`, which also registers JWT settings validated at start and the `AdminSeeder` hosted service, neither of which creating a schema needs. Instead `DatabaseMigrator` builds `ClubAccountingDbContext` itself with `UseSqlServer` and an `AuditingInterceptor`. A change to how the context must be constructed or configured therefore has to be made in both places. The installer does not reference the API.

## Domain base types

`BaseEntity` provides a `long Id` and a `RowVersion`; `AuditableEntity` adds `CreatedAt` and `UpdatedAt`, which Infrastructure fills in on save. `LookupEntity` and `LookupHelper` support code/description lookup values, but no entity derives from `LookupEntity` yet and `Lookups/` is empty.

## Build rules

`Directory.Build.props` targets `net11.0` with nullable reference types, warnings as errors and code style enforced in the build. Package versions are managed centrally in `Directory.Packages.props`, so a project's `PackageReference` carries no version.

## Adding a feature

1. Add entities to Domain.
2. Add the use case and its interfaces to Application and register it in `AddApplication`.
3. Implement the interfaces in Infrastructure, add an `IEntityTypeConfiguration` and a migration.
4. Add the endpoint and its contracts in Api. It requires a valid access token unless marked anonymous.
