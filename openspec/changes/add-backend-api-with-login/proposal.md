# Proposal

## Why

The repository holds only `Readme.md`: the club accounting tool has no code, database or authentication. A sound backend with a first login method is needed before accounting features can be added, and before the Angular application (backlog item #2) has an API to call.

## What Changes

- A new C# Web API on .NET 11 (SDK 11.0.x) under `backend/`, leaving the repository root free for the frontend.
- SQL Server storage through EF Core, with a committed initial migration for users and refresh tokens.
- A default `admin` account, seeded with password `pass` in Development only, and elsewhere only with a configured password.
- `POST /api/auth/login`, returning a signed access token, an opaque refresh token and the access token lifetime.
- Every endpoint requires a valid access token unless explicitly exempted. `401` is reserved for an invalid access token; bad login credentials get `403`.
- Secrets come from configuration. The only committed credential is the Development default `admin` / `pass`.
- Automated tests that run with `dotnet test` without SQL Server or Docker.
- A .NET `.gitignore`, and `Readme.md` updated with prerequisites and the commands to get a local SQL Server, configure, migrate, run and test the API.

## Capabilities

### New Capabilities

- `user-authentication`: login with username and password, the tokens it issues, how credentials are stored, and how access tokens protect endpoints.
- `admin-account`: seeding of the default administrator account per environment.
- `service-configuration`: where secrets and environment settings come from, and how startup behaves when they are missing.

### Modified Capabilities

None. There are no existing specs.

## Constraints

These come from the request and bind the planning and implementation stages:

- One solution with one responsibility per file, and these projects:
  - `backend/src/ClubAccounting.Api`: HTTP only (endpoints or controllers, request and response contracts, authentication setup, composition root, configuration).
  - `backend/src/ClubAccounting.Application`: the login use case and the interfaces it needs (user lookup, password hashing, token issuing, refresh token storage).
  - `backend/src/ClubAccounting.Domain`: the `User` and refresh token entities, with no framework dependencies.
  - `backend/src/ClubAccounting.Infrastructure`: database context, entity configurations, migrations, seeding, and the hashing and token implementations.
  - `backend/tests/`: automated tests.
- Dependencies point inwards: Domain references nothing, Application references Domain, Infrastructure references Application and Domain, and Api wires them together. Domain references no EF Core or ASP.NET Core packages.
- Full ASP.NET Core Identity is not needed.
- `dotnet build` and `dotnet test` on the solution succeed with .NET 11 with no SQL Server or Docker available. The committed migration targets SQL Server.

## Out of Scope

- A refresh token exchange endpoint, logout and token revocation.
- User management, registration, password change and roles.
- Accounting features (members, fees, income, expenses, reports).
- Any user interface (#2).

## Assumptions

Chosen where the request is silent; change any of them in review.

- Usernames are matched ignoring letter case. Passwords are case-sensitive.
- A username or password made only of whitespace counts as empty.
- Access tokens last 15 minutes and refresh tokens 7 days by default. Both can be configured.
- An access token is rejected as soon as it expires, with no grace period.
- A signing key that is too short to sign securely is treated as a startup error.
- A configured admin password is ignored in Development, where the default is always `pass`.

## Risks

- A database first seeded in Development keeps `admin` / `pass` if it is later used in another environment, because seeding never overwrites a password. Do not reuse a Development database elsewhere.
- Login has no rate limiting or lockout, so passwords can be guessed by repeated attempts. The request does not ask for either.

## Impact

- New code under `backend/`; updated `Readme.md`; new `.gitignore`.
- New HTTP API: `POST /api/auth/login`, which backlog item #2 will consume.
- New dependencies: .NET 11 SDK, SQL Server, EF Core and JWT bearer authentication.
