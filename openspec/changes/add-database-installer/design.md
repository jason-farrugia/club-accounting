# Design

## Context

See proposal.md - Why. The backend under `backend/` has the layers Domain, Application, Infrastructure and Api.

- `AddInfrastructure(configuration, isDevelopment)` registers the `DbContext` together with JWT settings validation and the admin seeder, so the installer cannot call it.
- The `DbContext` needs `AuditingInterceptor`, which needs `TimeProvider`.
- The API's `UserSecretsId` is `club-accounting-api` and its connection string name is `ClubAccounting`, a private constant in Infrastructure.
- Tests have no SQL Server. The migrations are SQL Server specific, so they cannot be run against SQLite.

## Goals / Non-Goals

**Goals:**

- A thin entry project that reads configuration, calls one use case and reports.
- Every rule about configuration, output and exit codes testable without a server.

**Non-Goals:**

- No generic host, command-line parsing, logging providers, retries or cancellation handling.
- No change to the API's behaviour or to the migrations.

## Structure

```
backend/
├── src/
│   ├── ClubAccounting.Application/
│   │   ├── Database/
│   │   │   ├── IDatabaseMigrator.cs          new
│   │   │   ├── InstallDatabaseHandler.cs     new
│   │   │   └── InstallDatabaseResult.cs      new (MigrationsApplied, UpToDate)
│   │   └── DependencyInjection.cs            registers the handler
│   ├── ClubAccounting.Infrastructure/
│   │   ├── Persistence/DatabaseMigrator.cs   new
│   │   └── DependencyInjection.cs            adds AddPersistence
│   └── ClubAccounting.DbInstaller/           new console project
│       ├── Configuration/
│       │   ├── InstallerConfiguration.cs     builds the configuration sources
│       │   ├── ConnectionStringValidator.cs  the rules for a usable value
│       │   └── ConnectionStringCheck.cs      its result: server and database, or an error
│       ├── Installation/InstallerRunner.cs   validate, install, report, exit code
│       ├── Reporting/SecretRedactor.cs       removes secrets from error text
│       ├── appsettings.json
│       └── Program.cs                        composition root
└── tests/
    ├── ClubAccounting.Application.Tests/Database/   handler tests with a fake migrator
    └── ClubAccounting.DbInstaller.Tests/            new test project
```

References (`A → B` means A may reference B):

- `DbInstaller → Application, Infrastructure`. Infrastructure is used only to register services (`AddPersistence`) and for the connection string name. Never `Api`.
- `DbInstaller.Tests → DbInstaller`.
- All existing references stay. Application gets no EF Core or provider package.

## Decisions

**1. The installer is another entry project over the existing layers.** "Apply what is pending and say which happened" is a use case: `InstallDatabaseHandler` asks `IDatabaseMigrator` for pending migrations, migrates only if there are any, and returns the result. `DatabaseMigrator` implements it with `Database.GetPendingMigrationsAsync()` and `Database.MigrateAsync()`, which creates a missing database. No `DbContext` use appears in the installer.
Alternative: call `MigrateAsync()` from `Program.cs`. It is shorter, but puts data access in the entry project and leaves the "applied or up to date" rule untestable.

**2. `AddPersistence(configuration)` in Infrastructure.** It takes over the `TimeProvider`, interceptor and `DbContext` registrations from `AddInfrastructure` and adds `IDatabaseMigrator`; `AddInfrastructure` calls it, so the API registers the same things as before. The connection string name becomes a public constant. This is a second extension method in the layer, against the one-method rule, because the request requires that the installer need no API settings.
Alternatives: configure the `DbContext` in the installer (duplicates the registration and puts the provider in the entry project); make the JWT and seeder parts optional flags (harder to read).
`AddApplication()` registers the new handler. The installer calls it too; `LoginHandler` is registered but never resolved, and the installer does not validate the container on build.

**3. Plain `ConfigurationBuilder`, no host.** Sources in order: `appsettings.json` from `AppContext.BaseDirectory` (optional, so a missing file ends as "setting missing"), user secrets, environment variables. A generic host would add command-line arguments, per-environment files, the current directory as root and console logging, all of which the spec excludes. `InstallerConfiguration.Build` takes the base directory and the user secrets ID, so tests use a temporary folder and a random ID and never touch a developer's store.
The project needs `Microsoft.Extensions.Configuration.Json`, `.UserSecrets` and `.EnvironmentVariables` (11.0.1, in `Directory.Packages.props`). A trial restore with these three references gave no NU1510.
`UserSecretsId` is `club-accounting-api`, as the proposal assumes.

**4. Validate before any service is resolved.** `ConnectionStringValidator` rejects a null or blank value, anything `SqlConnectionStringBuilder` throws on, and an empty `InitialCatalog`. It never repeats the parser's exception message, which can quote fragments of a password. The value passed to EF is the configured one, not the builder's rewrite. `SqlClient` comes with the Infrastructure reference.

**5. Errors are one readable line with secrets removed.** `InstallerRunner` catches any exception from the install step and prints a headline naming the server and database, then the first line of the innermost exception message (with the SQL error number for a `SqlException`), passed through `SecretRedactor`, which replaces the password and the full connection string. No stack trace. Exit code `0` on success, `1` otherwise. `Program.cs` also turns a failure to load configuration (malformed JSON) into a fixed message without the exception text.
Alternative: a fixed message per SQL error number. It needs a fragile list and says little about migration errors.

**6. `InstallerRunner` receives the install step as a delegate**, plus the two `TextWriter`s. Tests drive every outcome without a server or container; `Program.cs` passes a delegate that resolves the handler in a scope.

## Risks / Trade-offs

- [Creating, upgrading and re-running cannot be tested without SQL Server] → the handler rule is tested with a fake, `SchemaTests` already checks that migrations match the model, and the real runs stay reported as unverified unless SQL Server credentials are supplied.
- [An unreachable server can take a while to fail, because of the connection timeout and EF's existence check] → accepted; the connection string is used as written. The test sets `Connect Timeout=1`.
- [A very short password can blank out ordinary words in an error message] → accepted; losing text is safer than leaking.
- [The shared user secrets ID is written in two project files] → a test pins the installer's value.
