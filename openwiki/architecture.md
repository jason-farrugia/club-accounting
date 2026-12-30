---
type: architecture
title: Back-end architecture
description: Projects of the ClubAccounting .NET 11 solution, their dependency direction, the composition root and where new code belongs.
tags: [architecture, dotnet, backend]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-30T14:10:58.669Z
sources:
  - id: openwiki-source-ceee6ba5f76e0fe358382a05
    resource: repo://backend/Directory.Build.props
  - id: openwiki-source-427a26124cc464b6ae4139f3
    resource: repo://backend/Directory.Packages.props
  - id: openwiki-source-aa08deda418eb5f5452cd1b0
    resource: repo://backend/src/ClubAccounting.Api/Program.cs
  - id: openwiki-source-0ec02eb03588574dab99402f
    resource: repo://backend/src/ClubAccounting.Application/Authentication/LoginHandler.cs
  - id: openwiki-source-15e41a3d06ed8a5e801f0156
    resource: repo://backend/src/ClubAccounting.Domain/ClubAccounting.Domain.csproj
  - id: openwiki-source-a9dd7abc6d32fd9bfef1d15d
    resource: repo://backend/src/ClubAccounting.Infrastructure/DependencyInjection.cs
generated: { by: "copilot", at: "2026-12-30T14:10:58.669Z" }
---

# Back-end architecture

The back end is one solution, `backend/ClubAccounting.slnx`, holding a club accounting API. So far it only implements [login](authentication.md) and its [storage](persistence.md); there are no accounting features yet.

## Projects and dependency direction

| Project | Responsibility | References |
| --- | --- | --- |
| `ClubAccounting.Domain` | Entities (`User`, `RefreshToken`), base types and lookup helpers | none (only `Ardalis.GuardClauses`) |
| `ClubAccounting.Application` | Use cases (`LoginHandler`) and the interfaces they need | Domain |
| `ClubAccounting.Infrastructure` | EF Core, repositories, migrations, admin seeding, hashing and token issuing | Application, Domain |
| `ClubAccounting.Api` | Minimal API endpoint, request/response contracts, JWT bearer setup, composition root | Application, Infrastructure |

Dependencies point inwards. Application declares `IUserRepository`, `IRefreshTokenRepository`, `IPasswordHasher` and `ITokenIssuer`; Infrastructure implements them.

## Composition

`Program.cs` calls `AddApplication()`, `AddInfrastructure(configuration, isDevelopment)` and `AddApiAuthentication()`, then maps the login endpoint. Each layer registers its own services, and the environment is passed to Infrastructure as a boolean that controls the temporary signing key and admin seeding.

## Domain base types

`BaseEntity` provides a `long Id` and a `RowVersion`; `AuditableEntity` adds `CreatedAt` and `UpdatedAt`, which Infrastructure fills in on save. `LookupEntity` and `LookupHelper` support code/description lookup values, but no entity derives from `LookupEntity` yet and `Lookups/` is empty.

## Build rules

`Directory.Build.props` targets `net11.0` with nullable reference types, warnings as errors and code style enforced in the build. Package versions are managed centrally in `Directory.Packages.props`, so a project's `PackageReference` carries no version.

## Adding a feature

1. Add entities to Domain.
2. Add the use case and its interfaces to Application and register it in `AddApplication`.
3. Implement the interfaces in Infrastructure, add an `IEntityTypeConfiguration` and a migration.
4. Add the endpoint and its contracts in Api. It requires a valid access token unless marked anonymous.
