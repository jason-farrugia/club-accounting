# Design

## Context

Only the product Readme and OpenSpec exist. See proposal.md for motivation and the two delta specs for observable behavior. The first database targets SQL Server, but neither builds nor automated tests can assume a server or container runtime.

## Goals / Non-Goals

**Goals:** Isolate the login decision from HTTP and persistence, share one signing configuration between issuance and validation, and exercise the real startup and authentication pipeline in tests.

**Non-Goals:** No automatic schema deployment, full Identity schema, production diagnostic route, refresh-token consumption, UI or accounting logic.

## Structure

`backend/ClubAccounting.slnx` contains the following projects. Paths are relative to `backend/`. Use one responsibility and one public type per named file, file-scoped namespaces and braces. Group code by feature.

| Project | Contents | Project references |
| --- | --- | --- |
| `src/ClubAccounting.Domain` | `Base/`, `Interfaces/`, `Helpers/` for the standard entity, audit and lookup foundations; `Entities/` for User and RefreshToken; `Lookups/` reserved for reference data | None; only Ardalis.GuardClauses for the standard helper, no framework packages |
| `src/ClubAccounting.Application` | `Authentication/` for LoginHandler, input/result and ports for user lookup, password hashing/verification, token issuance and refresh storage; `DependencyInjection.cs` for AddApplication | Domain |
| `src/ClubAccounting.Infrastructure` | `Authentication/` for password and token implementations; `Persistence/` for ClubAccountingDbContext, Configurations, Repositories, Migrations and Seeding; AddInfrastructure registration | Application and explicitly Domain, as required by the proposal for direct mapping of its entities rather than relying on a transitive reference |
| `src/ClubAccounting.Api` | `Authentication/` for controller, request/response contracts and bearer setup; configuration binding and validation; Program only composes services and pipeline | Application and Infrastructure (registration only) |
| `tests/ClubAccounting.Application.Tests` | Login unit tests with fakes | Application, Domain for fixtures |
| `tests/ClubAccounting.Api.Tests` | HTTP, startup and persistence tests, test controller and database fixture | Api, Infrastructure and Domain for setup and inspection |

Keep SDK pin, build and central package props, .NET ignore/style rules, local EF tool manifest and solution README under `backend/`. Use root `Readme.md` for the operator walkthrough. No frontend scaffolding.

## Decisions

### Build and database

Pin the highest installed 11.0.x SDK with latestFeature roll-forward within 11.0 and target net11.0 centrally. Align EF Core SQL Server, design tooling, SQLite and ASP.NET packages with the SDK/runtime rather than letting individual templates pick conflicting versions. Enable nullable, implicit usings, latest analysis and language, enforced style and warnings as errors.

Use explicit EF configurations, not entity annotations. Users have a generated long ID, required bounded username with a unique index, salted password hash and UTC audit timestamps (User derives from AuditableEntity). RefreshToken derives from BaseEntity and has a generated long ID, required user FK, 32-byte digest and UTC expiry. Infrastructure stamps CreatedAt on insert and UpdatedAt on insert/update through tracked properties. Map inherited ulong RowVersion to SQL Server binary rowversion with conversion. Use application-managed concurrency values for SQLite where native rowversion is unavailable. Keep SQL Server-specific mapping out of the portable model where possible.

### Configuration and startup

Use standard configuration providers (environment variables with `__` separators, Development user secrets). Require `ConnectionStrings:ClubAccounting` for SQL Server. Bind `Jwt:SigningKey` as Base64 encoding of at least 32 random bytes; reject malformed or short values. Resolve key material once per host, generating 32 random bytes only on absence in Development. Validate options on start before seeding or serving; report the missing setting by name without its value. Pass shared settings to Infrastructure registration and bearer configuration rather than resolving two independent keys. Do not log credentials, tokens or sensitive EF values.

Register an Infrastructure startup service that opens a scope and checks for `admin` before serving. Return immediately if present. Otherwise select `pass` only in Development; elsewhere use `Admin:Password` verbatim, warning and skipping on null or empty. Hash with PasswordHasher<User> without Identity stores or complexity validation. Insert once; on a competing unique username insert, confirm the winning admin in a fresh query before accepting that conflict. Propagate other database errors. Runtime seeding rather than migration seed data keeps credentials out of source and never rotates existing passwords.

### Login and bearer validation

Use an explicitly anonymous POST controller at `/api/auth/login`. Reject omitted, null or zero-length fields with 400 before calling the handler; do not trim passwords. The plain single-method handler looks up the user and verifies the salted hash. For a missing user, perform equivalent verification against a runtime-generated dummy hash and always reject. Map both failures to the same fixed 403 `application/problem+json` object with status and title `Invalid username or password.` Serialize directly without trace IDs or request-specific metadata rather than using a challenge or automatic ProblemDetails enrichment.

On success Infrastructure uses a standard JWT library and HS256 with a single UTC issuance instant, `sub` (user ID), `name` (username), issuer `ClubAccounting.Api`, audience `ClubAccounting.Client` and a 15-minute lifetime. Generate a fresh 32-byte cryptographically random Base64url refresh value and SHA-256 digest of its encoded UTF-8 text with a 30-day expiry. A fast digest suffices for random high-entropy tokens, not passwords. The handler awaits persistence of only the digest, owner and expiry before returning success. Map to JSON `accessToken`, `refreshToken`, `expiresIn` (integer seconds from the same access lifetime). Never expose entities.

Use JWT bearer as default scheme, validate algorithm, signature, issuer, audience and expiry with zero clock skew, disable inbound claim remapping and set name claim to `name`. Require authenticated users via fallback policy instead of relying on every controller to opt in. Run authentication before authorization. Missing or invalid bearer credentials on protected endpoints therefore challenge with 401, independently of login failures.

### Verification strategy

Use xUnit and WebApplicationFactory with isolated configuration and a held-open in-memory SQLite connection created programmatically, not a committed connection string. Replace SQL Server options and provider registrations before startup; create the SQLite schema from the model with foreign keys enabled before the real seeder runs. Reuse the connection across hosts only for restart tests. Add an unannotated test-only controller via MVC application parts to return caller identity. Use generated keys and passwords, deterministic expired tokens and captured startup logs. SQLite rather than EF InMemory exercises relational constraints. Separately generate SQL from the committed migration offline and check a real SQL Server deployment when available.

## Risks / Trade-offs

- SQLite cannot prove SQL Server DDL, collation or rowversion behavior → inspect generated SQL and run the documented empty-database smoke test separately from `dotnet test`.
- A Development key disappears on restart → document invalidation and require a shared configured key outside Development.
- An existing seed survives environment changes → isolate Development databases; changing seed settings is not password rotation.
- Host startup exceptions can be masked by test-host disposal → assert startup failure and the captured missing-key log, not a particular exception type.

## Migration Plan

Restore local tools, supply external settings, then run `dotnet ef database update --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api` from `backend/` before starting the API. Verify Development login and restart against the same database. To roll back, stop the API and preserve the database for redeployment. Only on a disposable initial installation use the same command targeting migration `0`; it drops both tables and all credentials.
