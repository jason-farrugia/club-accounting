# Design

## Context

The repository has no solution, projects or database — only `Readme.md` and this OpenSpec change. See proposal.md for why a backend is needed. Requirements live in `specs/user-authentication/spec.md`.

The solution and domain layout are fixed by the `dotnet-new-solution` and `dotnet-new-domain-project` conventions. The highest installed SDK is `11.0.101` (stable; `10.0.116` is also present), so the solution pins that SDK and targets `net11.0`.

## Goals / Non-Goals

**Goals:**

- A buildable `Club.Accounting` solution whose API can connect to a local SQL Server database as SQL login `admin` / `pass` and can issue an access token for the seeded administrator.
- Password checks that do not distinguish an unknown username from a wrong password, and that reject a missing username or password before any token is issued.

**Non-Goals:**

- Registration, password change, logout, refresh tokens, and any member, fee, income, expense or report endpoint.
- Production hosting, secret management beyond local configuration, or a token that authorises anything other than proving login succeeded.
- Changing the domain project's rule that it references no EF Core package.

## Decisions

### 1. Solution and project layout

Create the solution at the repository root (not in a nested folder) so the existing `Readme.md` is replaced by the solution README rather than leaving two product descriptions.

| Project | Role |
|---|---|
| `Club.Accounting.Domain` | `User` entity and the domain base types. No EF Core reference. |
| `Club.Accounting.Infrastructure` | EF Core `DbContext`, SQL Server provider, user mapping, password hashing, and the development seed. |
| `Club.Accounting.Api` | ASP.NET Core web API: login endpoint, JWT bearer authentication, connection and token settings. |
| `Club.Accounting.Api.Tests` | Integration tests for login success and each rejection scenario. |
| `Club.Accounting.Infrastructure.Tests` | Tests that the API's connection settings target SQL login `admin` / `pass`. |

`Directory.Build.props` sets `TargetFramework`, nullable, implicit usings, `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild`. New projects omit those properties and inherit them. Package versions live only in `Directory.Packages.props`.

**Alternative:** A single web project with the `DbContext` inside the API. Rejected because the domain convention forbids EF Core in the domain project and puts the context, mapping and audit timestamps in a separate infrastructure project.

### 2. Database access and the `admin` / `pass` login

The API stores data in a database named `ClubAccounting` on the local default SQL Server instance. It connects with SQL authentication:

`Server=localhost;Database=ClubAccounting;User ID=admin;Password=pass;TrustServerCertificate=True;Encrypt=True`

That connection string is the development value in `src/Club.Accounting.Api/appsettings.Development.json`. `appsettings.json` holds the same shape with empty server, database, user and password so a non-development environment does not embed the local password. The API reads the string only from configuration (`ConnectionStrings:ClubAccounting`).

A SQL script `db/create-database.sql` is the way the local environment is prepared:

- `CREATE LOGIN [admin] WITH PASSWORD = 'pass', CHECK_POLICY = OFF` (so the short development password is accepted).
- Create database `ClubAccounting`, map user `admin` to that login, and add it to `db_owner`.

The API does not create the server login. On startup in Development it calls `MigrateAsync()` (which creates the database when the login can already connect to `master` and the database is missing) and then ensures the administrator row exists. Applying the script once is what makes the login exist; the task list includes running it when a local instance is reachable.

**Alternative:** LocalDB. Rejected because the spec asks for SQL Server reached as login `admin` / `pass`, and LocalDB is often Windows-auth only. Docker SQL Server was considered and rejected as a required dependency; the script works against any local instance that allows a sysadmin to create a SQL login.

### 3. Administrator account is a row, not the SQL login

The SQL login is only how the API connects. The account a caller signs in with is a `User` row:

- Entity `Club.Accounting.Domain.Entities.User`, inheriting `AuditableEntity` (`long Id`, `ulong RowVersion`, `CreatedAt`, `UpdatedAt`).
- `Username` (required, unique, stored as submitted; comparison is ordinal case-sensitive) and `PasswordHash` (required).
- No EF Core attributes on the entity. Mapping is `IEntityTypeConfiguration<User>` in Infrastructure: unique index on `Username`, required columns, `RowVersion` as a SQL Server `rowversion` concurrency token with a `ulong`/`byte[8]` conversion, and `CreatedAt`/`UpdatedAt` set in `SaveChanges` when the change tracker inserts or updates an auditable entity.

The seed inserts username `admin` with a hash of `pass` only when that username is absent, so restarting the API does not duplicate or reset it.

### 4. Password hashing

Hash with ASP.NET Core `PasswordHasher<User>` (PBKDF2). Verification uses `VerifyHashedPassword`. The plaintext password is never stored and never logged.

A dummy hash of a fixed value is verified whenever the username is not found, so the two failure paths take similar time. Both paths, and a hash mismatch, return the same result.

**Alternative:** SHA-256 of the password. Rejected because it is not a password hash. BCrypt would add a package `PasswordHasher` makes unnecessary.

### 5. Login contract and token

`POST /auth/login` accepts a JSON body `{ "username": string, "password": string }`.

- Success (`200`): `{ "accessToken": "<jwt>", "tokenType": "Bearer", "expiresIn": 3600 }`. The token is a signed JWT (HMAC-SHA256) whose `sub` is the username, `iss` is `Club.Accounting`, `aud` is `Club.Accounting`, and whose lifetime is one hour. The signing key comes from configuration `Authentication:SigningKey` (development value only in `appsettings.Development.json`; at least 32 bytes).
- Unknown username or wrong password (`401`): problem-details body with title `Invalid username or password` and no token. The two cases share one code path and one message.
- Missing username, missing password, or either value empty or whitespace (`400`): problem-details validation response and no token. This is decided before the database is queried.

The API registers JWT bearer authentication so the token can be validated later, but no endpoint requires it in this change.

**Alternative:** An opaque random token stored in the database. Rejected because validating it would need a new table and a logout/expiry story this change explicitly excludes. A reference token also cannot be checked without storage, whereas a signed JWT only proves login succeeded.

### 6. Tests

Integration tests use `WebApplicationFactory<Program>` and replace the database with EF Core InMemory (Infrastructure exposes the context registration so tests can swap the provider). They cover:

- `admin` / `pass` returns `200` and a non-empty `accessToken` that validates with the test signing key.
- An unknown username and a wrong password both return `401` with the same body and no `accessToken`.
- A body with no username, and a body with no password, each return `400` and no `accessToken`.

A separate infrastructure test loads the Development configuration and asserts the connection string contains `User ID=admin` and `Password=pass`. Tests do not require a running SQL Server.

## Risks / Trade-offs

- [Local password `pass` and a development signing key in source] → Accepted only because the proposal limits these credentials to a local development database. The base `appsettings.json` leaves both secrets empty; production must supply them outside this change.
- [`CHECK_POLICY = OFF` on the SQL login] → Required for a password this short. The script is for local setup only and says so at the top.
- [InMemory tests do not execute the SQL Server provider] → The connection-string test guards the login the spec requires. Schema compatibility depends on the SQL Server provider and `MigrateAsync()` at startup, not on the InMemory tests.
- [`ulong` row version needs a converter] → Mapped explicitly to `rowversion` (`byte[8]`) so EF Core does not guess a numeric column.
- [Highest installed SDK is .NET 11, which is still new] → `global.json` pins `11.0.101` with `latestFeature` roll-forward. .NET 10 is installed but is not selected, because the solution convention uses the highest installed SDK.

## Migration Plan

There is no production database to migrate. First-time local setup is: install the .NET SDK pinned by `global.json`, run `db/create-database.sql` as a sysadmin against the local instance, then `dotnet run --project src/Club.Accounting.Api`. Startup applies EF Core migrations and seeds `admin`. Rollback is dropping database `ClubAccounting` and login `admin`, and reverting the commit.

## Open Questions

None. Endpoint shape, token format and project split are settled above and do not change the specs.
