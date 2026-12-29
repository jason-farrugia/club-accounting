# Tasks

## 1. Solution root

Scaffold the `Club.Accounting` solution at the repository root, following the `dotnet-new-solution` steps. The highest installed SDK is `11.0.101`, so `SDK_VERSION` is `11.0.101` and `TFM` is `net11.0`. The root already contains `Readme.md`; replace it with the solution README from that skill (do not leave a second product README).

- [ ] 1.1 Confirm `dotnet --list-sdks` still resolves `11.0.101` as the highest stable SDK, and stop to ask before using a different TFM if it does not
- [ ] 1.2 Run `dotnet new sln --name Club.Accounting --format slnx` in the repository root and verify `Club.Accounting.slnx` exists and no `.sln` file was left behind
- [ ] 1.3 Create `src/.gitkeep` and `tests/.gitkeep` as zero-byte files and verify both folders are tracked placeholders
- [ ] 1.4 Run `dotnet new gitignore` and `dotnet new editorconfig` in the repository root and verify `.gitignore` does not exclude `.gitkeep`
- [ ] 1.5 Write `Directory.Build.props` with `TargetFramework` `net11.0`, `LangVersion` latest, nullable enable, implicit usings, `TreatWarningsAsErrors`, `AnalysisLevel` latest, `EnforceCodeStyleInBuild`, and `GenerateDocumentationFile` false
- [ ] 1.6 Write `Directory.Packages.props` with central package management and transitive pinning enabled and an empty package-version item group
- [ ] 1.7 Run `dotnet new globaljson --sdk-version 11.0.101 --roll-forward latestFeature` and verify `global.json` pins `11.0.101` with `allowPrerelease` false
- [ ] 1.8 Replace `Readme.md` with the solution README for `Club.Accounting` (SDK `11.0.101`, TFM `net11.0`, one-line description of the club accounting API) and verify every placeholder is filled
- [ ] 1.9 Run `dotnet --version` and `dotnet sln Club.Accounting.slnx list` and verify the SDK version matches `11.0.101` (or a later feature band) and the solution loads with no projects yet

## 2. Domain project

Add `Club.Accounting.Domain` following the `dotnet-new-domain-project` steps. Copy the base classes and helpers exactly from that skill's `references/base-classes.md`. Do not add an EF Core package.

- [ ] 2.1 Run `dotnet new classlib --name Club.Accounting.Domain --output src/Club.Accounting.Domain`, delete `Class1.cs`, and verify the project folder exists
- [ ] 2.2 Remove `TargetFramework`, `Nullable` and `ImplicitUsings` from `Club.Accounting.Domain.csproj` so they are inherited, keep `RootNamespace` as `Club.Accounting.Domain`, and verify the project still builds once the package below is added
- [ ] 2.3 Run `dotnet add src/Club.Accounting.Domain package Ardalis.GuardClauses` and verify `Directory.Packages.props` has the `PackageVersion` and the csproj references it with no `Version` attribute
- [ ] 2.4 Create `Entities/.gitkeep` and `Lookups/.gitkeep` as zero-byte files and verify no other files were added in those folders
- [ ] 2.5 Add `Interfaces/IAuditableCreatedAtEntity.cs` and `Interfaces/IAuditableUpdatedAtEntity.cs` exactly as specified and verify the file-scoped namespace is `Club.Accounting.Domain.Interfaces`
- [ ] 2.6 Add `Base/BaseEntity.cs`, `Base/AuditableEntity.cs`, `Base/LookupEntity.cs`, `Helpers/EnumerableExtensions.cs` and `Helpers/LookupHelper.cs` exactly as specified, with `<SolutionName>` replaced by `Club.Accounting`
- [ ] 2.7 Run `dotnet sln Club.Accounting.slnx add src/Club.Accounting.Domain/Club.Accounting.Domain.csproj` and verify `dotnet sln Club.Accounting.slnx list` includes the project
- [ ] 2.8 Run `dotnet build src/Club.Accounting.Domain` and `dotnet list src/Club.Accounting.Domain package --include-transitive` and verify the build has no warnings and no package name contains `EntityFrameworkCore`

## 3. User entity and SQL Server storage

Covers spec requirement "API data is stored in SQL Server". The domain entity stays free of EF Core attributes.

- [ ] 3.1 Add `src/Club.Accounting.Domain/Entities/User.cs` inheriting `AuditableEntity` with required `Username` and `PasswordHash`, delete `Entities/.gitkeep`, and verify `dotnet build src/Club.Accounting.Domain` succeeds
- [ ] 3.2 Create `src/Club.Accounting.Infrastructure` as a class library, strip inherited properties from its csproj, add central package versions for `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer` and `Microsoft.EntityFrameworkCore.Design`, and reference `Club.Accounting.Domain` with no EF Core reference leaking back into the domain csproj
- [ ] 3.3 Add `UserConfiguration` (`IEntityTypeConfiguration<User>`) with a unique index on `Username`, required username and password hash, and `RowVersion` mapped as a SQL Server `rowversion` concurrency token through a `ulong`/`byte[8]` value converter; verify the configuration class compiles
- [ ] 3.4 Add `ClubAccountingDbContext` exposing `DbSet<User>`, applying the configuration, and setting `CreatedAt` and `UpdatedAt` in `SaveChanges`/`SaveChangesAsync` for added and modified `AuditableEntity` entries; verify the project builds
- [ ] 3.5 Add an initial EF Core migration named `InitialCreate` whose SQL creates the `Users` table with a `rowversion` column, and verify `dotnet ef migrations list` (or the generated migration files) shows `InitialCreate`
- [ ] 3.6 Add `db/create-database.sql` that creates SQL login `admin` with password `pass` (`CHECK_POLICY = OFF`), creates database `ClubAccounting`, maps user `admin` as `db_owner`, and states it is local-development only; verify the script text contains login `admin` and password `pass`
- [ ] 3.7 When a local SQL Server instance accepts a sysadmin connection, run `db/create-database.sql` and verify login `admin` can open database `ClubAccounting`; if no instance is reachable, record that and leave the script as the delivered setup step
- [ ] 3.8 Add the project to `Club.Accounting.slnx` and verify `dotnet build src/Club.Accounting.Infrastructure` succeeds with no warnings

## 4. Login and access token

Covers "Seeded administrator can sign in", "Login returns an access token only for valid credentials", and "Missing credentials are rejected". Tests live in this group, not a later one.

- [ ] 4.1 Create `src/Club.Accounting.Api` with `dotnet new webapi`, remove inherited properties and the template weather endpoint, reference Infrastructure, and add central package versions for JWT bearer authentication and the ASP.NET Core Identity package that provides `PasswordHasher<T>`
- [ ] 4.2 Put connection string `Server=localhost;Database=ClubAccounting;User ID=admin;Password=pass;TrustServerCertificate=True;Encrypt=True` in `appsettings.Development.json`, leave the same keys empty in `appsettings.json`, and add development-only `Authentication:SigningKey` of at least 32 bytes; verify the base file does not contain `pass` or the signing key
- [ ] 4.3 Register the SQL Server `DbContext` from `ConnectionStrings:ClubAccounting`, JWT bearer authentication (issuer `Club.Accounting`, audience `Club.Accounting`, HMAC-SHA256, one-hour lifetime), and a Development startup path that runs `MigrateAsync()` then inserts username `admin` with a `PasswordHasher<User>` hash of `pass` only when that user is missing
- [ ] 4.4 Add `POST /auth/login` accepting `{ "username", "password" }`. Return `400` problem details and no token when username or password is missing or whitespace. Otherwise verify with `PasswordHasher<User>`, using a dummy hash when the user does not exist, and on success return `200` with `{ "accessToken", "tokenType": "Bearer", "expiresIn": 3600 }`. Unknown user and wrong password share one `401` body titled `Invalid username or password` with no token
- [ ] 4.5 Create `tests/Club.Accounting.Api.Tests` as an xUnit project, reference the API, add `Microsoft.AspNetCore.Mvc.Testing` and `Microsoft.EntityFrameworkCore.InMemory` via central package management, swap the database for EF Core InMemory in `WebApplicationFactory<Program>`, and add the project to the solution
- [ ] 4.6 Add a test that posts username `admin` and password `pass` and asserts `200` plus a non-empty `accessToken` that validates with the test signing key; verify `dotnet test tests/Club.Accounting.Api.Tests --filter AdministratorSignsIn` passes
- [ ] 4.7 Add tests that an unknown username and a known username with the wrong password both return `401` with the same problem-details body and no `accessToken`; verify `dotnet test tests/Club.Accounting.Api.Tests --filter RejectsInvalidCredentials` passes
- [ ] 4.8 Add tests that a body without a username and a body without a password each return `400` and no `accessToken`; verify `dotnet test tests/Club.Accounting.Api.Tests --filter RejectsMissingCredentials` passes
- [ ] 4.9 Add `tests/Club.Accounting.Infrastructure.Tests` that loads `appsettings.Development.json` and asserts the connection string contains `User ID=admin` and `Password=pass`; verify `dotnet test tests/Club.Accounting.Infrastructure.Tests` passes
- [ ] 4.10 Run `dotnet test Club.Accounting.slnx` and verify the whole solution builds with no warnings and every login and connection-string test passes

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
- Verify the archived result.
