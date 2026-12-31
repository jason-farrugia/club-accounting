# Tasks

No test project or automated tests are added for the installer (requested). Run commands in `backend/`.

## 1. Project

- [x] 1.1 Create the console project `backend/src/ClubAccounting.DbInstaller`, add it under `/src/` in `ClubAccounting.slnx` and reference only `ClubAccounting.Infrastructure`; keep the `.csproj` free of properties already set in `Directory.Build.props`
- [x] 1.2 Add `Microsoft.Extensions.Configuration.Json`, `.UserSecrets` and `.EnvironmentVariables` 11.0.1 to `Directory.Packages.props` and reference them from `ClubAccounting.DbInstaller`
- [x] 1.3 In the `ClubAccounting.DbInstaller` project file set `UserSecretsId` to `club-accounting-api` and copy `appsettings.json` to the output explicitly
- [x] 1.4 Add `ClubAccounting.DbInstaller/appsettings.json` with only `ConnectionStrings:ClubAccounting` = `Server=localhost;Database=ClubAccounting;Integrated Security=True;TrustServerCertificate=True`

## 2. Installer (`backend/src/ClubAccounting.DbInstaller`)

- [x] 2.1 `InstallerConfiguration.cs`: build the configuration from `appsettings.json` in `AppContext.BaseDirectory`, then user secrets (with no environment check), then environment variables
- [x] 2.2 `TargetDatabase.cs`: reject a missing, blank, unparsable or database-less value with fixed messages naming `ConnectionStrings:ClubAccounting` and never quoting the value or parser exception; otherwise expose the unchanged connection string, server and database
- [x] 2.3 `DatabaseMigrator.cs`: build `ClubAccountingDbContext` with `UseSqlServer` and `AuditingInterceptor(TimeProvider.System)` (no `AddInfrastructure`), apply migrations only when some are pending, return whether any were applied; never delete or recreate the database, never seed
- [x] 2.4 `FailureMessage.cs`: for `SqlException` a short sentence plus its message; for any other exception a short sentence plus the type name only
- [x] 2.5 `Program.cs`: wire the parts, stop on an invalid setting before connecting, print server, database and "migrations applied" or "already up to date" with exit code `0`, and print failures to standard error without a stack trace with a non-zero exit code

## 3. Documentation

- [x] 3.1 `Readme.md`: how to run the installer (and that `dotnet ef` still works), configuration sources and precedence, how to change the connection string, SQL login override by user secrets and `ConnectionStrings__ClubAccounting`, that LocalDB and Docker users need an override, that the shared user secret applies to both, and that the API must be pointed at the same server and database (its configuration is unchanged; the installer's default does not apply to it)

## 4. Verification

- [x] 4.1 `dotnet build` and `dotnet test` succeed with no warnings, without SQL Server or Docker
- [x] 4.2 Run the installer from another directory with no JWT key or admin password, using an isolated temporary `HOME` for user secrets, and check exit code and output for: empty value, unparsable value containing a marker (marker not printed), no database name, unreachable server, and a refused sign-in with a deliberately wrong dummy password (password and connection string not printed)
- [x] 4.3 Check precedence with distinct unreachable targets: changed `appsettings.json` in the build output, then a user secret over it, then the environment variable over both, with no environment name set
- [x] 4.4 With SQL Server credentials, if supplied: run against a missing database (created, exit `0`, no users), run again (up to date) and against an older or empty existing database (pending migrations applied); without credentials report these as unverified — **result: unverified, no credentials were supplied**
- [x] 4.5 Review: no new or copied migration, no reference to `ClubAccounting.Api`, no installer tests, no credentials committed, and no change to the API or Infrastructure
