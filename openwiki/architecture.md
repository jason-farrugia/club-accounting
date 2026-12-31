---
type: architecture
title: Back-end architecture
description: Projects of the ClubAccounting .NET 11 solution, their dependency direction, the composition root and where new code belongs.
tags: [architecture, dotnet, backend, users]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T16:45:27.116Z
sources:
  - id: openwiki-source-ceee6ba5f76e0fe358382a05
    resource: repo://backend/Directory.Build.props
  - id: openwiki-source-427a26124cc464b6ae4139f3
    resource: repo://backend/Directory.Packages.props
  - id: openwiki-source-aa08deda418eb5f5452cd1b0
    resource: repo://backend/src/ClubAccounting.Api/Program.cs
  - id: openwiki-source-57755a1bd666011ffaaab7b8
    resource: repo://backend/src/ClubAccounting.Api/Roles/RoleEndpoints.cs
  - id: openwiki-source-4cfaa3fa7037d4c04182c86d
    resource: repo://backend/src/ClubAccounting.Api/Roles/RoleProblems.cs
  - id: openwiki-source-492eeda996e3bf28f4835236
    resource: repo://backend/src/ClubAccounting.Api/Users/UserEndpoints.cs
  - id: openwiki-source-69c19d0b0ce7dda12989df32
    resource: repo://backend/src/ClubAccounting.Api/Users/UserPhotoEndpoints.cs
  - id: openwiki-source-0ec02eb03588574dab99402f
    resource: repo://backend/src/ClubAccounting.Application/Authentication/LoginHandler.cs
  - id: openwiki-source-00a00dae7537081ea373017b
    resource: repo://backend/src/ClubAccounting.Application/Common/ListQuery.cs
  - id: openwiki-source-1e1ffef65187739ad65b8f12
    resource: repo://backend/src/ClubAccounting.Application/Roles/DeleteRoleHandler.cs
  - id: openwiki-source-797290e50152944fa66548fd
    resource: repo://backend/src/ClubAccounting.Application/Roles/UpdateRoleHandler.cs
  - id: openwiki-source-d7e1cdd131df67d0826d4219
    resource: repo://backend/src/ClubAccounting.Application/Users/DeactivateUserHandler.cs
  - id: openwiki-source-68e8b99fda98e757e50445e1
    resource: repo://backend/src/ClubAccounting.Application/Users/UpdateUserHandler.cs
  - id: openwiki-source-358b5789099ba3b6b094a979
    resource: repo://backend/src/ClubAccounting.Application/Users/UserInput.cs
  - id: openwiki-source-8bc381af501ffd36f5eb7c56
    resource: repo://backend/src/ClubAccounting.DbInstaller/ClubAccounting.DbInstaller.csproj
  - id: openwiki-source-64006f13bac8e616f77519a2
    resource: repo://backend/src/ClubAccounting.DbInstaller/DatabaseMigrator.cs
  - id: openwiki-source-e7b4aaf8141873cd89d9626d
    resource: repo://backend/src/ClubAccounting.DbInstaller/Program.cs
  - id: openwiki-source-15e41a3d06ed8a5e801f0156
    resource: repo://backend/src/ClubAccounting.Domain/ClubAccounting.Domain.csproj
  - id: openwiki-source-51e86a6389cd56f23a4c372b
    resource: repo://backend/src/ClubAccounting.Domain/Entities/UserPhoto.cs
  - id: openwiki-source-a9dd7abc6d32fd9bfef1d15d
    resource: repo://backend/src/ClubAccounting.Infrastructure/DependencyInjection.cs
generated: { by: "copilot", at: "2026-12-31T16:45:27.116Z" }
---

# Back-end architecture

The back end is one solution, `backend/ClubAccounting.slnx`, holding a club accounting API and a console database installer. It implements [login and access control](authentication.md), role maintenance, [user maintenance](#user-maintenance) with profile photos, and their [storage](persistence.md); there are no accounting features yet.

## Projects and dependency direction

| Project | Responsibility | References |
| --- | --- | --- |
| `ClubAccounting.Domain` | Entities (`User`, `UserPhoto`, `RefreshToken`, `Role`, `UserRole`), base types and lookup helpers | none (only `Ardalis.GuardClauses`) |
| `ClubAccounting.Application` | Use cases (login, signed-in and active-user checks, one handler per role, user and photo action), shared list types and the interfaces they need | Domain |
| `ClubAccounting.Infrastructure` | EF Core, repositories, migrations, admin seeding, hashing and token issuing | Application, Domain |
| `ClubAccounting.Api` | Minimal API endpoints, request/response contracts, JWT bearer setup, authorization, composition root | Application, Infrastructure |
| `ClubAccounting.DbInstaller` | Console program that creates and migrates the SQL Server database; a second composition root | Infrastructure |

Dependencies point inwards. Application declares `IUserRepository`, `IUserPhotoRepository`, `IRefreshTokenRepository`, `IRoleRepository`, `IPasswordHasher` and `ITokenIssuer`; Infrastructure implements them.

## Composition

`Program.cs` calls `AddApplication()`, `AddInfrastructure(configuration, isDevelopment)` and `AddApiAuthentication()`, then maps `MapLogin()`, `MapCurrentUser()`, `MapRoles()`, `MapUsers()` and `MapUserPhotos()`. Each layer registers its own services, and the environment is passed to Infrastructure as a boolean that controls the temporary signing key and admin seeding.

The [database installer](persistence.md) is the second composition root. It does not call `AddInfrastructure`, which also registers JWT settings validated at start and the `AdminSeeder` hosted service, neither of which creating a schema needs. Instead `DatabaseMigrator` builds `ClubAccountingDbContext` itself with `UseSqlServer` and an `AuditingInterceptor`. A change to how the context must be constructed or configured therefore has to be made in both places. The installer does not reference the API.

## Role feature

`RoleEndpoints` maps `/api/roles` as one group that requires the `Administrator` [policy](authentication.md), so only holders of the ADMIN role reach any role endpoint.

| Request | Success | Other answers |
| --- | --- | --- |
| `GET /api/roles` | `200` page of roles | `400` for bad list parameters |
| `GET /api/roles/{id}` | `200` | `404` |
| `POST /api/roles` `{code, description}` | `201` | `400`, `409` duplicate code |
| `PUT /api/roles/{id}` `{code, description, version}` | `200` | `400`, `404`, `409` duplicate code, ADMIN code change or stale version |
| `DELETE /api/roles/{id}` | `204` | `404`, `409` for ADMIN or a role that a user has |

Each action has its own handler in `Application/Roles`, which returns a `RoleStatus`; the endpoints translate it to HTTP. The `409` titles come from `RoleProblems` and are shown on screen, and the duplicate-code answer also carries `field: "code"`.

Rules: code and description are trimmed and required, at most 10 and 100 characters. Codes are unique ignoring letter case. The ADMIN role cannot be deleted or have its code changed, but its description can be edited. A role that any user has cannot be deleted. The handlers check first, and the repository also turns a unique-index or foreign-key refusal into the same outcome, which covers concurrent requests.

A role is returned with its row version as a string (a JSON number would lose precision). An update must send it back; a different stored version is refused as stale.

Roles are assigned to users through [user maintenance](#user-maintenance).

## User maintenance

`UserEndpoints` maps `/api/users` as a group under the `Administrator` [policy](authentication.md). `UserPhotoEndpoints` maps `/api/users/{id}/photo`.

| Request | Success | Other answers |
| --- | --- | --- |
| `GET /api/users` | `200` page of users | `400` for bad list parameters |
| `GET /api/users/{id}` | `200` | `404` |
| `POST /api/users` `{username, firstName, lastName, email, password, roleIds}` | `201` | `400`, `409` duplicate username or email |
| `PUT /api/users/{id}` (same fields and `version`) | `200` | `400`, `404`, `409` duplicate, stale version or protected case |
| `POST /api/users/{id}/deactivate`, `/reactivate` | `204` | `404`, `409` |
| `PUT /api/users/{id}/photo` (the image as the raw body) | `204` | `400` wrong type or over 2 MB, `404` |
| `DELETE /api/users/{id}/photo` | `204` | `404` for an unknown user |
| `GET /api/users/{id}/photo` | `200` image, `no-store` and `nosniff` | `404` without a photo |

Reading a photo uses the `AdministratorOrSelf` policy; every other request is for administrators only. A `UserResponse` carries names, email, `isActive`, roles and `version`, and never a password or hash.

**Validation.** `UserInput` trims username, names and email and requires them (at most 256, 100, 100 and 256 characters). The email needs a domain with a dot. `PasswordRule` requires at least 8 characters with upper case, lower case, a digit and a symbol (any character that is not a letter or digit); passwords are not trimmed. A password is required on create, and a blank one on update keeps the stored one. Username and email are unique ignoring case, and role ids must exist.

**Deactivation instead of deletion.** There is no user delete. Deactivating keeps the record, roles and photo, so the username and email stay taken. Both state changes can be repeated, and if an edit lands in between, the change is applied once more to the stored user.

**Protected cases.** The `admin` account cannot be deactivated, renamed or lose the ADMIN role. A caller cannot deactivate themselves or remove their own ADMIN role. The `409` titles are in `UserProblems`; duplicates also carry `field` (`username` or `email`).

**Saving.** Creating a user and assigning roles happen in one transaction. An update replaces the roles and marks the user changed even when only roles differ, so the version moves. A change of photo does not change the user's version.

**Photos.** `UserPhoto.Accepts` decides the type from the file's leading bytes (JPEG or PNG), not from the request's content type. The upload is the raw body rather than a multipart form; a declared length over the limit is refused unread, and otherwise at most one byte over it is read.

## Lists and paging

`ListRequest` holds the raw query values (`page`, `pageSize`, `search`, `sort`, `direction`) and `ListQuery.Create` validates them against the record type's allowed sort fields, the first being the default. Page defaults to 1 and page size to 10 (maximum 100); direction is `asc` or `desc`. A repository returns `PagedResult<T>` (the page items and the total match count), and the API sends it as `PagedResponse<T>`. Roles sort by `code` or `description`, and search matches either, ignoring letter case through upper-case columns. Users sort by `username`, `firstName`, `lastName`, `email` or `status` (ascending puts active users first), and search matches username, first name, last name or email. Reuse these types for a new list.

## Domain base types

`BaseEntity` provides a `long Id` and a `RowVersion`; `AuditableEntity` adds `CreatedAt` and `UpdatedAt`, which Infrastructure fills in on save. `LookupEntity` and `LookupHelper` support code/description lookup values, but no entity derives from `LookupEntity` yet and `Lookups/` is empty.

## Build rules

`Directory.Build.props` targets `net11.0` with nullable reference types, warnings as errors and code style enforced in the build. Package versions are managed centrally in `Directory.Packages.props`, so a project's `PackageReference` carries no version.

## Adding a feature

1. Add entities to Domain.
2. Add the use case and its interfaces to Application and register it in `AddApplication`.
3. Implement the interfaces in Infrastructure, add an `IEntityTypeConfiguration` and a migration.
4. Add the endpoint and its contracts in Api and map it in `Program.cs`. It requires a valid access token unless marked anonymous; add `RequireAuthorization(AuthorizationPolicies.Administrator)` for admin-only work.

The screens follow the same pattern on the [web side](web-app.md).
