# Tasks

All paths are under `backend/`. See design.md - Structure; one public type per file.

## 1. Use case and data access

- [ ] 1.1 In `src/ClubAccounting.Application/Database/`, add `IDatabaseMigrator`, `InstallDatabaseResult` and `InstallDatabaseHandler`, and register the handler in `AddApplication()`. Add tests in `tests/ClubAccounting.Application.Tests/Database/` with a fake migrator: pending migrations are applied and reported as applied; none pending means no migrate call and "up to date"; a migrator exception reaches the caller. Verify with `dotnet test tests/ClubAccounting.Application.Tests`.
- [ ] 1.2 In `src/ClubAccounting.Infrastructure`, add `Persistence/DatabaseMigrator`, move the `TimeProvider`, interceptor and `DbContext` registrations into a public `AddPersistence(configuration)` that also registers the migrator, call it from `AddInfrastructure`, and make the connection string name a public constant. Verify that `dotnet test tests/ClubAccounting.Api.Tests` passes unchanged.

## 2. Installer project and configuration

- [ ] 2.1 Create `src/ClubAccounting.DbInstaller` (console, no `TargetFramework` of its own, `UserSecretsId` `club-accounting-api`), referencing Application and Infrastructure only, and `tests/ClubAccounting.DbInstaller.Tests` (xunit, set up like the other test projects); add both to `ClubAccounting.slnx`. Add the three configuration packages to `Directory.Packages.props`. Verify with `dotnet build` and `dotnet list src/ClubAccounting.DbInstaller reference` (no Api).
- [ ] 2.2 Add `appsettings.json` (copied to output) with only `ConnectionStrings:ClubAccounting` = `Server=localhost;Database=ClubAccounting;Integrated Security=True;TrustServerCertificate=True`, and `Configuration/InstallerConfiguration.Build(baseDirectory, userSecretsId)`. Test: the committed file has server `localhost`, database `ClubAccounting`, integrated security, trusted certificate and no user name or password; a changed file in a temporary folder changes the value, independent of the current directory; user secrets override the file with no environment name set; the environment variable overrides both; the assembly's user secrets ID is `club-accounting-api`. Tests use a random secrets ID, delete it afterwards, and save and restore the environment variable. Verify with `dotnet test tests/ClubAccounting.DbInstaller.Tests`.
- [ ] 2.3 Add `Configuration/ConnectionStringValidator` and `ConnectionStringCheck`. Test: missing, empty, whitespace, malformed, unknown option, bad option value and no database name each give an error naming `ConnectionStrings:ClubAccounting` that does not contain the password or the value; a valid value gives its server and database. Verify with the same test command.

## 3. Running and reporting

- [ ] 3.1 Add `Reporting/SecretRedactor` and `Installation/InstallerRunner` (design decisions 5 and 6). Test with a fake install step and captured writers: applied and up to date each print server, database and outcome and return `0`; an unusable value returns non-zero without calling the step; an exception (unreachable, sign-in refused, migration error stand-ins) prints a short message without a stack trace and returns non-zero; no output in success or failure contains the password or the full connection string, also when the exception message quotes them. Verify with the same test command.
- [ ] 3.2 Add `Program.cs`: load configuration (fixed message and non-zero exit if that fails), register `AddApplication()` and `AddPersistence(configuration)`, run `InstallerRunner`. Add a test that runs the real handler and migrator through these registrations against `Server=tcp:127.0.0.1,1;Database=x;User Id=u;Password=<random>;Connect Timeout=1` with no signing key or admin password, expecting a non-zero exit and no password in the output. Verify with `dotnet test`, and by starting the built `ClubAccounting.DbInstaller.dll` from another directory with `ConnectionStrings__ClubAccounting="Server=localhost"`: it names the setting and exits non-zero.

## 4. Documentation

- [ ] 4.1 Update `Readme.md`: run the installer with `dotnet run --project src/ClubAccounting.DbInstaller`; change the connection string in its `appsettings.json`; override it with a SQL login through user secrets or `ConnectionStrings__ClubAccounting` (Docker, Linux); user secrets are shared with the API and read by the installer in every environment; the API must point to the same server and database; keep `dotnet ef database update` as an alternative and correct "Other environments" where it says user secrets are not loaded so that this refers to the API only. Verify each command against the project paths.

## 5. Integration checks

- [ ] 5.1 Run `dotnet build` and `dotnet test` in `backend/` with no SQL Server; both succeed without warnings. Confirm that no committed file holds a user name or password for the installer and that the installer seeds no users (no reference to `AdminSeeder` or `AddInfrastructure` in it).
- [ ] 5.2 If SQL Server credentials are supplied, run the installer against a new database, run it again, and check that it reports applied then up to date, both with exit `0`, and that the `Users` table is empty. Without credentials, report creation, upgrade and re-run as unverified in the pull request.
