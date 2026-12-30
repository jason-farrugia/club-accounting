# Design

## Context

The repository holds only `Readme.md` and `openspec/`, so there is no existing structure to follow; the attached .NET skills apply. SDK 11.0.101 is installed and stable 11.0.x packages are on NuGet. No SQL Server or Docker is available to build and test. See proposal.md for motivation and the three delta specs for behaviour.

## Goals / Non-Goals

**Goals:**
- A layered solution that later accounting features can extend without moving code.
- All login behaviour testable offline, while SQL Server stays the only production provider.

**Non-Goals:**
- CORS, HTTPS/hosting setup, health checks and OpenAPI documents. #2 can add what it needs.
- Applying migrations at startup. It is an explicit command in the Readme.

## Structure

Everything is new. `backend/` is the solution root: `ClubAccounting.slnx`, `global.json` (11.0.101, `latestFeature`), `Directory.Build.props` (`net11.0`, nullable, warnings as errors), `Directory.Packages.props` (central package management), `.editorconfig`, `.gitignore` and a local tool manifest with `dotnet-ef`.

```
backend/
├── src/
│   ├── ClubAccounting.Domain/
│   │   ├── Base/  Helpers/  Interfaces/     as the dotnet-new-domain-project skill gives them
│   │   ├── Entities/                        User.cs, RefreshToken.cs
│   │   └── Lookups/                         .gitkeep
│   ├── ClubAccounting.Application/
│   │   ├── Authentication/                  LoginHandler, LoginResult, JwtSettings, AccessToken,
│   │   │                                    NewRefreshToken, IUserRepository, IRefreshTokenRepository,
│   │   │                                    IPasswordHasher, ITokenIssuer
│   │   └── DependencyInjection.cs
│   ├── ClubAccounting.Infrastructure/
│   │   ├── Authentication/                  PasswordHasherAdapter, JwtTokenIssuer, JwtSettingsSetup,
│   │   │                                    JwtSettingsValidator
│   │   ├── Persistence/                     ClubAccountingDbContext, AuditingInterceptor,
│   │   │   │                                AdminSeeder
│   │   │   ├── Configurations/              UserConfiguration, RefreshTokenConfiguration
│   │   │   ├── Migrations/
│   │   │   └── Repositories/                UserRepository, RefreshTokenRepository
│   │   └── DependencyInjection.cs
│   └── ClubAccounting.Api/
│       ├── Authentication/                  LoginEndpoint, LoginRequest, LoginResponse,
│       │                                    JwtBearerSetup, AuthenticationRegistration
│       ├── Properties/launchSettings.json
│       ├── appsettings.json                 no secrets
│       └── Program.cs
└── tests/
    ├── ClubAccounting.Application.Tests/    LoginHandler with hand-written fakes
    └── ClubAccounting.Api.Tests/            HTTP, seeding, startup and schema tests
```

References: Domain → none; Application → Domain; Infrastructure → Application, Domain; Api → Application, and Infrastructure to register its services. Application.Tests → Application; Api.Tests → Api (and, through it, Infrastructure to arrange and read back data).

Deviations from the skills, each because of the request:
- No `backend/README.md`: the request puts the documentation in the root `Readme.md`.
- `.gitignore` sits in `backend/`, so it does not govern the frontend of #2.
- No `.gitkeep` in `src/` and `tests/`, which hold projects from the start.

`ClubAccounting.Domain` has one package, `Ardalis.GuardClauses`, which the domain project skill requires. It is neither an EF Core nor an ASP.NET Core package and adds no project reference.

## Decisions

### Entities
`User` and `RefreshToken` derive from `AuditableEntity` (domain skill): `long Id`, `ulong RowVersion`, `CreatedAt`, `UpdatedAt`. `User` adds `Username`, `NormalizedUsername`, `PasswordHash`; `RefreshToken` adds `UserId`, `TokenHash`, `ExpiresAt`. `AuditingInterceptor` sets the timestamps in UTC from `TimeProvider`. `RowVersion` is mapped with `IsRowVersion()`; the generated column must be `rowversion` (add a `byte[]` conversion if the provider does not do it).

### Case-insensitive usernames: a normalized column
`NormalizedUsername` (upper invariant, set by `User`) has the unique index and is what lookups use. Alternative: rely on SQL Server's case-insensitive collation. Rejected because SQLite differs, so tests would not prove the behaviour, and a server can be set up case-sensitive.

### Minimal API endpoint and error bodies
One `LoginEndpoint` maps `POST /api/auth/login` with `AllowAnonymous()`, validates the two fields (`400` validation problem when null or whitespace), calls `LoginHandler` and maps a null result to `TypedResults.Problem` with status `403` and the title from the spec. It must not use `Forbid()`, which goes through the bearer handler. The body must carry no `traceId`, so `AddProblemDetails()` is not registered; a test compares the two `403` bodies byte for byte. Malformed JSON gets the framework's `400`. Alternative: MVC controllers, whose `Problem()` adds a `traceId` by default.

### Passwords
`PasswordHasher<User>` from `Microsoft.Extensions.Identity.Core`, behind `IPasswordHasher`. The singleton adapter creates a dummy hash in its constructor; `LoginHandler` verifies against it when the user is unknown, so both failures do the same PBKDF2 work. No complexity rules exist.

### Tokens
- Access: HS256 JWT through `JsonWebTokenHandler`, claims `sub` (user id), `unique_name`, `jti`, `iat`, `exp`, issuer and audience `ClubAccounting`. `expiresIn` is the configured lifetime.
- Refresh: 32 bytes from `RandomNumberGenerator`, base64url. Only its SHA-256 is stored; a slow salted hash adds nothing for a 256-bit random value and would block lookup by hash later.
- Validation (`JwtBearerSetup`): signature, issuer, audience and lifetime are validated, algorithm restricted to HS256, expiry required, `ClockSkew` zero, `MapInboundClaims` off.
- A fallback authorization policy requires an authenticated user. It also makes unknown paths answer `401` without a token, which is acceptable.

### Settings
| Key | Default | Note |
|---|---|---|
| `ConnectionStrings:ClubAccounting` | none | missing: startup fails naming the key |
| `Jwt:SigningKey` | none | UTF-8, at least 32 bytes |
| `Jwt:AccessTokenLifetime` | `00:15:00` | must be positive |
| `Jwt:RefreshTokenLifetime` | `7.00:00:00` | must be positive |
| `Admin:Password` | none | ignored in Development |

`JwtSettings` is a plain class in Application, so the issuer (Infrastructure) and the bearer setup (Api) share it without Api depending on Infrastructure types. `JwtSettingsSetup` binds it and, only in Development, fills a blank key with a random one. `JwtSettingsValidator` with `ValidateOnStart()` fails on a missing or short key, naming the setting and never printing the value. One cached options instance means issuing and validation see the same temporary key. `AddInfrastructure(configuration, isDevelopment)` takes the environment from the composition root.

### Seeding as a hosted service
`AdminSeeder` runs on startup, after options validation and before the server listens. It does nothing if `ADMIN` exists; otherwise it takes `pass` in Development, else `Admin:Password`; blank means log a warning and continue. If the insert hits the unique index because another instance seeded first, it re-checks and continues. A hosted service does not run under `dotnet ef`, so migrating needs no seeding. Alternative: a call in `Program.cs`, which would touch the database before options are validated. EF `HasData` cannot express per-environment passwords.

### Tests on SQLite
The test factory replaces the SQL Server options (including EF's `IDbContextOptionsConfiguration` registration) with SQLite on one open in-memory connection, creates the schema with `EnsureCreated()` before the host starts, and reuses the connection to simulate restarts. SQLite cannot generate `rowversion`, so a test-only `IModelCustomizer` gives `RowVersion` a default; production code has no SQLite branch. The protected endpoint is added by the test project with an `IStartupFilter`. The committed migration is checked offline against the SQL Server provider (`HasPendingModelChanges()` is false).

## Risks / Trade-offs

- [SQLite differs from SQL Server] → normalized column avoids collation dependence; a test checks the migration matches the model; the Readme gives the real-server steps.
- [No SQL Server here, so migrate-and-start against it is unverified] → verify the generated SQL script; run it live only if a server is available, and say in the pull request if not.
- [Skill-supplied base classes may trip analyzers under warnings-as-errors] → disable the failing rule for those files in `.editorconfig`; keep the code as given and mention it in the pull request.
- [Temporary Development key] → tokens stop working on restart. Configure a key to keep them.
- [Refresh tokens accumulate] → cleanup belongs with the later exchange and revocation item.
- [Development database reused elsewhere; no rate limiting] → accepted in the proposal; the Readme warns about the first.

## Migration Plan

First release, nothing to convert: configure the settings, run `dotnet ef database update`, start the API. Rollback is dropping the new database.
