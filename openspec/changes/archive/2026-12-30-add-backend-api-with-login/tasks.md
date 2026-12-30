# Tasks

## 1. Solution skeleton

- [x] 1.1 Create the solution root in `backend/` following `dotnet-new-solution` (`ClubAccounting.slnx`, `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig` with `Migrations/` marked as generated, `.gitignore`; no README or `.gitkeep`, see design); verify `dotnet --version` in `backend/` prints 11.0.x and `dotnet sln list` succeeds
- [x] 1.2 Create `src/ClubAccounting.Domain` following `dotnet-new-domain-project`: `Base/`, `Helpers/`, `Interfaces/` code as given, `Entities/`, `Lookups/.gitkeep`, `Ardalis.GuardClauses` only; verify it builds without warnings and `dotnet list package --include-transitive` shows no EF Core or ASP.NET Core package
- [x] 1.3 Create `src/ClubAccounting.Application`, `src/ClubAccounting.Infrastructure` and `src/ClubAccounting.Api`, add them to the solution with the references in the design; verify `dotnet list reference` for each matches and `dotnet build` succeeds
- [x] 1.4 Create `tests/ClubAccounting.Application.Tests` and `tests/ClubAccounting.Api.Tests` (xUnit), add them to the solution with their references; verify `dotnet test` runs

## 2. Domain and login use case

- [x] 2.1 Add `User` (with `NormalizedUsername`) and `RefreshToken` in `ClubAccounting.Domain/Entities`; verify the build
- [x] 2.2 Add the interfaces, result types, `JwtSettings`, `LoginHandler` and `AddApplication()` in `ClubAccounting.Application`; verify the build and that it has no EF Core or ASP.NET Core package
- [x] 2.3 Unit test `LoginHandler` in `ClubAccounting.Application.Tests`: success stores only the refresh token hash with user and expiry; wrong password and unknown user give no result and store nothing; unknown user still verifies a password; verify the tests pass

## 3. Persistence

- [x] 3.1 Add the `DbContext`, both entity configurations (unique `NormalizedUsername`, rowversion, lengths, foreign key), `AuditingInterceptor` and the two repositories in `ClubAccounting.Infrastructure/Persistence`, and register them in `AddInfrastructure` with a clear error for a missing connection string; verify the build
- [x] 3.2 Add the `dotnet-ef` local tool and the initial SQL Server migration in `Persistence/Migrations`; verify `dotnet ef migrations script` shows both tables, the unique index on the normalized username and `rowversion` columns
- [x] 3.3 Build the SQLite test host in `ClubAccounting.Api.Tests` (replaced options, `RowVersion` model customizer, schema created before startup, settable environment and settings, shared connection) and test that a username differing only in case is rejected, timestamps are set, and the SQL Server model has no pending changes; verify the tests pass

## 4. Hashing, tokens and seeding

- [x] 4.1 Add `PasswordHasherAdapter` (with dummy hash) and `JwtTokenIssuer` in `ClubAccounting.Infrastructure/Authentication` and register them; verify with tests that hashes are salted, claims and expiry are correct and two refresh tokens differ
- [x] 4.2 Add `JwtSettingsSetup` and `JwtSettingsValidator` with `ValidateOnStart`; verify with host tests: Development without a key starts; Production without a key fails naming `Jwt:SigningKey`; a short key fails in both environments without printing it
- [x] 4.3 Add the `AdminSeeder` hosted service; verify with host tests: Development creates one `admin` with `pass`; Production without or with a blank `Admin:Password` creates none and logs a warning; Production with one uses it; Development ignores a configured one; a restart, also with a different password, leaves one user with an unchanged hash

## 5. HTTP API

- [x] 5.1 Add `JwtBearerSetup`, the fallback policy and `AuthenticationRegistration` in `ClubAccounting.Api/Authentication`, plus `Program.cs`, `appsettings.json` without secrets and `launchSettings.json` (Development); verify the build
- [x] 5.2 Add `LoginEndpoint`, `LoginRequest` and `LoginResponse`; verify with HTTP tests: `200` with all three values and positive `expiresIn` (also for `Admin`, and with a stale or tampered token in the request); token carries id, username and matching expiry; repeated logins give different refresh tokens
- [x] 5.3 Test rejections: wrong password and unknown username give byte-identical `403` ProblemDetails with the spec title and no tokens; missing, empty and whitespace fields and invalid JSON give `400`; `admin` / `pass` gives `403` in Production without that configuration; verify the tests pass
- [x] 5.4 Add the test-only protected endpoint in `ClubAccounting.Api.Tests` and test `401` without a token, with an expired one, an altered one and one signed with another key, and success with the login token (also with the temporary Development key); verify the tests pass
- [x] 5.5 Test that after login the database holds neither the plain password nor the plain refresh token, and has a refresh token record with user and expiry; verify the test passes

## 6. Documentation and final checks

- [x] 6.1 Update the root `Readme.md`: prerequisites, getting a local SQL Server, `dotnet tool restore`, user secrets or environment variables (placeholders only), migrate, run, login example, test, settings for other environments and the Development database warning; verify each command that needs no SQL Server runs as written
- [x] 6.2 Run `dotnet build`, `dotnet test` and `dotnet format --verify-no-changes` in `backend/` with no SQL Server or Docker; verify all succeed
- [x] 6.3 Check the structure (project references, packages in Domain and Application, no `DbContext` use in Api endpoints) and that no committed file holds a key, connection string or production password; if a SQL Server is available, follow the Readme on an empty database and check one `admin` remains after a restart, otherwise record that this was not run
  - Not run: no SQL Server with usable credentials was available (a server on localhost:1433 rejected the placeholder login), so migrating and starting against a real server is unverified.
