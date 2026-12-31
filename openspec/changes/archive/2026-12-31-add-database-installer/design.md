# Design

## Context

See proposal.md - Why. The `DbContext` and migrations are public in `ClubAccounting.Infrastructure`; its constructor needs an `AuditingInterceptor` with a `TimeProvider`. `AddInfrastructure` also registers JWT validation on start and the `AdminSeeder`, so it cannot be used by a tool that needs no signing key and adds no users. `SchemaTests.The_migrations_match_the_sql_server_model` already builds the context without it.

A .NET 11 console project that references Infrastructure gets `Microsoft.Data.SqlClient`, EF Core SQL Server and the configuration abstractions and binder, but no JSON, user-secrets or environment-variable configuration provider (checked with a throwaway build).

## Goals / Non-Goals

**Goals:**
- A small program with one straight path: read the setting, validate it, migrate, report.
- Failure output that is safe by construction, not by filtering text afterwards.

**Non-Goals:**
- No command-line arguments, generic host, DI container or logging framework.
- No retry, waiting for the server, or command timeout of its own; the connection string is used as written.
- No change to Infrastructure or the API, and no installer test project (the requester's choice).

## Structure

New project `backend/src/ClubAccounting.DbInstaller` (console, `net11.0` from `Directory.Build.props`), listed under `/src/` in `ClubAccounting.slnx`. It is a second entry project beside the API and references only `ClubAccounting.Infrastructure`. Nothing references it.

| File | Responsibility |
|---|---|
| `Program.cs` | Composition root: calls the parts below, writes the output, sets the exit code |
| `InstallerConfiguration.cs` | Builds `IConfiguration` from the three sources |
| `TargetDatabase.cs` | Reads and validates the connection string; exposes it with the server and database names, or an error text |
| `DatabaseMigrator.cs` | Builds the context, applies pending migrations, says whether any were applied |
| `FailureMessage.cs` | Turns an exception into the text that may be printed |
| `appsettings.json` | The credential-free default |
| `ClubAccounting.DbInstaller.csproj` | `OutputType` `Exe`, `UserSecretsId` `club-accounting-api`, packages, copy of `appsettings.json` |

The files stay at the project root: there is one feature. Types are `internal`, one per file.

Two departures from the `dotnet-architecture` skill, both required by the request: the entry project does not call `AddInfrastructure` (it would demand JWT settings and seed the admin), and it therefore builds `ClubAccountingDbContext` itself. The context, its configurations and the migrations stay in Infrastructure.

## Decisions

**Build the context directly.** `UseSqlServer(connectionString)` plus `new AuditingInterceptor(TimeProvider.System)`. Alternative: a new registration or migrate method in Infrastructure; rejected because the request needs no change there.

**Plain `ConfigurationBuilder`.** Sources in this order, so the later wins: `appsettings.json` with base path `AppContext.BaseDirectory` (optional, so a missing file ends in the "not configured" message), `AddUserSecrets<Program>(optional: true)`, `AddEnvironmentVariables()`. Alternative: `Host.CreateApplicationBuilder`; rejected because it loads user secrets only in Development and reads settings from the current directory by default.

**Packages.** Add `Microsoft.Extensions.Configuration.Json`, `.UserSecrets` and `.EnvironmentVariables` (11.0.1) to `Directory.Packages.props`. Nothing else is needed, and these raise no NU1510.

**Validate before connecting.** Empty or blank value, then `new SqlConnectionStringBuilder(value)` inside a catch of any exception, then a blank `InitialCatalog`. Every error is a fixed text naming `ConnectionStrings:ClubAccounting`; the parser's exception is discarded, because it can quote parts of the value (it throws `ArgumentException` or `FormatException`). The original string, not the builder's rewrite, goes to `UseSqlServer`.

**Migrate only when something is pending.** `GetPendingMigrationsAsync`, then `MigrateAsync` if the list is not empty. For a missing database EF Core reports all migrations as pending and `MigrateAsync` creates it. The list gives the "applied" or "up to date" report. `EnsureDeleted` and `EnsureCreated` are not used.

**Failure text by exception type.** One catch in `Program.cs` around configuration loading and migration; exit code `1`, message on standard error, no stack trace.
- `SqlException`: a fixed sentence plus its `Message` (unreachable server, refused sign-in, failing migration statement). These are SQL Server and network diagnostics, which do not carry the password or connection string.
- Anything else: a fixed sentence plus the exception type name, never its message, which may quote configuration values or file content.

Alternative: print every message and replace the password and connection string in it; rejected as it misses fragments and mangles text for short passwords.

**Output.** Success goes to standard output: server (`DataSource`), database (`InitialCatalog`) and the outcome.

## Risks / Trade-offs

- [Non-SQL errors show only a type name, so are harder to diagnose] → Accepted to keep secrets out of the output; the expected failures are `SqlException`s or configuration errors with their own text.
- [An existing API user secret also redirects the installer] → Intended; the server and database are printed, and the Readme says so.
- [Database creation, a second run and an upgrade cannot be run in the factory] → Report them as unverified; the existing model/migration test still guards the migrations.
- [The committed default needs Windows authentication] → The Readme gives the SQL login and LocalDB overrides.

## Migration Plan

Nothing to deploy and no schema change. Rollback is removing the project; `dotnet ef database update` keeps working throughout.
