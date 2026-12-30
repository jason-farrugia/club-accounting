# Tasks

## 1. Solution foundation

- [ ] 1.1 Confirm `backend/` has no conflicting files before creating it for ClubAccounting; preserve existing root content.
- [ ] 1.2 Run `dotnet --list-sdks` and identify the highest installed 11.0.x SDK and whether it is a prerelease; confirm net11.0 support.
- [ ] 1.3 In `backend/` use `dotnet new sln --name ClubAccounting --format slnx`; confirm only ClubAccounting.slnx exists as a solution.
- [ ] 1.4 Create `backend/src` and `backend/tests` with zero-byte `.gitkeep` files and check both sizes.
- [ ] 1.5 Generate `backend/.gitignore` and `.editorconfig` with the .NET templates; check build outputs are ignored and placeholders retained.
- [ ] 1.6 Add `backend/Directory.Build.props` and verify net11.0, latest language and analysis, nullable, implicit usings, style enforcement, warnings as errors and disabled XML documentation generation.
- [ ] 1.7 Add `backend/Directory.Packages.props` and confirm central versions and transitive pinning are enabled.
- [ ] 1.8 Generate `backend/global.json` with latestFeature roll-forward and prerelease allowance matching the chosen SDK; check `dotnet --version` from backend.
- [ ] 1.9 Write `backend/README.md` with purpose, SDK, restore/build/test, layout, style enforcement, adding projects and central packages; check paths and link to root setup.
- [ ] 1.10 Run `dotnet sln ClubAccounting.slnx list` in backend and verify the empty solution, placeholders and both dotfiles.

## 2. Domain foundation and entities

- [ ] 2.1 Locate `backend/ClubAccounting.slnx` and verify `src/ClubAccounting.Domain` is absent from disk and solution before scaffolding.
- [ ] 2.2 Use `dotnet new classlib` for `backend/src/ClubAccounting.Domain`; remove Class1.cs and verify project name and path.
- [ ] 2.3 In ClubAccounting.Domain inherit shared build properties, set the root namespace and add only Ardalis.GuardClauses via CLI; verify a central version and versionless reference.
- [ ] 2.4 Create ClubAccounting.Domain `Base`, `Helpers`, `Interfaces`, `Entities` and `Lookups`; verify empty placeholders only in Entities and Lookups.
- [ ] 2.5 Add both prescribed audit interfaces to ClubAccounting.Domain/Interfaces; verify read-only DateTime CreatedAt and UpdatedAt respectively.
- [ ] 2.6 Add BaseEntity, AuditableEntity, LookupEntity, EnumerableExtensions and LookupHelper in ClubAccounting.Domain/Base and Helpers; compare with the domain skill reference after namespace substitution.
- [ ] 2.7 Add ClubAccounting.Domain to the solution via `dotnet sln` and confirm it is listed once.
- [ ] 2.8 Restore and build ClubAccounting.Domain warning-free; inspect shared props/targets and `dotnet list src/ClubAccounting.Domain package --include-transitive` for absence of EF Core and ASP.NET dependencies.
- [ ] 2.9 Add User and RefreshToken in ClubAccounting.Domain/Entities per design; build and verify inherited IDs, audit fields, hash-only credential properties, owner and expiry without mapping annotations.
- [ ] 2.10 Record the Domain path, folders, foundation types, guard version, build and dependency checks in the implementation summary; identify Infrastructure as owner of mapping and auditing.

## 3. Project boundaries and login use case

- [ ] 3.1 Scaffold ClubAccounting.Application and ClubAccounting.Infrastructure libraries and ClubAccounting.Api Web API under `backend/src` via CLI; remove samples and confirm all three appear in the solution.
- [ ] 3.2 Scaffold ClubAccounting.Application.Tests and ClubAccounting.Api.Tests with xUnit under `backend/tests`; add both to the solution, remove sample tests and verify six projects total.
- [ ] 3.3 Add CLI project references per design, inherit shared properties and centralize template packages; restore, build and compare `dotnet list <project> reference` for each project with the design.
- [ ] 3.4 In ClubAccounting.Application/Authentication define login input/result and user, password, token and refresh-store ports; verify contracts build without HTTP or provider types.
- [ ] 3.5 Implement LoginHandler and AddApplication in ClubAccounting.Application; verify one public handler operation, uniform rejection and persistence before success.
- [ ] 3.6 In ClubAccounting.Application.Tests exercise successful issuance, failed storage, unknown user and incorrect password using fakes; run tests proving no issuance or storage for rejected logins and no success on write failure.

## 4. SQL Server persistence

- [ ] 4.1 Pin compatible EF SQL Server packages in ClubAccounting.Infrastructure, private design tooling in ClubAccounting.Api and local dotnet-ef under backend; verify tool restore and version alignment.
- [ ] 4.2 Add ClubAccounting.Infrastructure/Persistence context, entity configurations, UTC audit stamping and provider-specific RowVersion handling; build and check the model has required columns, unique username and user FK.
- [ ] 4.3 Implement lookup and refresh storage in ClubAccounting.Infrastructure/Persistence/Repositories and wire AddInfrastructure through ClubAccounting.Api/Program with external ConnectionStrings:ClubAccounting; verify no DbContext appears in Api.
- [ ] 4.4 Generate and commit the initial SQL Server migration, designer and snapshot in ClubAccounting.Infrastructure/Persistence/Migrations using `--project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api`; generate an offline script and inspect both tables, keys, unique index, timestamps, rowversions, hashes, expiry and FK.
- [ ] 4.5 Add WebApplicationFactory and SQLite fixtures in ClubAccounting.Api.Tests with isolated settings, provider replacement, open connection and schema creation before seeding; verify startup without external services.
- [ ] 4.6 In ClubAccounting.Api.Tests run relational tests for generated IDs, UTC creation time, duplicate username rejection and rejection of orphan refresh records; verify valid linked records save.
- [ ] 4.7 Replace root `Readme.md` setup placeholders with SDK, local SQL Server acquisition/startup, external database configuration, tool restore and migration commands; check paths and use variables only for sensitive inputs.

## 5. Signing settings and administrator startup

- [ ] 5.1 In ClubAccounting.Api configure user secrets, environment settings and startup validation for one shared signing key; verify missing non-Development and malformed keys produce named errors without values.
- [ ] 5.2 In ClubAccounting.Infrastructure/Authentication implement PasswordHasher<User> hashing and verification including dummy verification for absent users; verify salted hashes accept the short Development password without complexity checks.
- [ ] 5.3 Register scoped seeding via a ClubAccounting.Infrastructure/Persistence/Seeding startup service; verify existing users are untouched, confirmed concurrent inserts are safe and unrelated failures propagate.
- [ ] 5.4 In ClubAccounting.Api.Tests capture startup logs and run Development without a key and non-Development without a key; assert successful startup versus any startup exception plus the missing-key log.
- [ ] 5.5 In ClubAccounting.Api.Tests run Development and configured non-Development seed tests; verify one admin, salted hashes rather than plaintext and unchanged count, ID and hash on repeated hosts with changed settings.
- [ ] 5.6 In ClubAccounting.Api.Tests run missing and empty non-Development seed password cases with generated signing keys; assert warning, no admin and continued service.
- [ ] 5.7 Document exact environment and user-secret names, key generation, temporary-key lifetime, isolated Development database, seed precedence and restart behavior in `Readme.md`; verify no literal deployment secrets or connection strings.

## 6. Token issuance and HTTP behavior

- [ ] 6.1 Implement the JWT and random refresh issuer in ClubAccounting.Infrastructure/Authentication and register it; verify common timestamps, claims, lifetime, opaque value and digest match the design.
- [ ] 6.2 Configure bearer validation, authenticated fallback policy and middleware order in ClubAccounting.Api; verify registration uses the same host key and validation settings as issuance.
- [ ] 6.3 Add the anonymous login controller and separate contracts in ClubAccounting.Api/Authentication; verify incomplete input bypasses the handler and responses map to 400, fixed 403 ProblemDetails or 200 without entities.
- [ ] 6.4 In ClubAccounting.Api.Tests post Development admin/pass anonymously twice without a configured key; verify nonempty tokens, fresh refresh values, positive integer expiresIn matching JWT lifetime, identity claims and only linked matching digests with future expiry in storage.
- [ ] 6.5 In ClubAccounting.Api.Tests run omitted, null and empty cases for each field and both missing; assert 400 and no returned or persisted tokens.
- [ ] 6.6 In ClubAccounting.Api.Tests compare wrong-password and unknown-user responses byte for byte; assert 403, ProblemDetails media type, specified title and no issued or stored tokens.
- [ ] 6.7 In ClubAccounting.Api.Tests verify externally configured key signatures and configured admin login, rejection of pass unless explicitly configured outside Development, and original password success after changing seed settings and restarting.
- [ ] 6.8 Add a test-only controller without authorization metadata in ClubAccounting.Api.Tests; run HTTP tests proving login tokens identify the caller with temporary and configured keys, while missing, expired correctly signed and tampered tokens each yield 401.
- [ ] 6.9 Update root `Readme.md` with Development run, login, expected results, restart and service-free build/test commands; check examples against the HTTP tests and actual project paths.

## 7. Integration checks

- [ ] 7.1 Run setup restore, `dotnet build` and `dotnet test` from backend with .NET 11 and no SQL Server or Docker; confirm both test projects execute successfully.
- [ ] 7.2 Verify final reference lists, transitive Domain/Application packages, absence of DbContext in Api and one responsibility per file; inspect tracked changes including generated files and examples for forbidden secrets.
- [ ] 7.3 Recheck SQL Server migration script generation after final wiring. Where SQL Server is available, follow `Readme.md` against an empty database, verify duplicate and orphan rejection, log in and restart with one unchanged admin; otherwise report the live check as outstanding separately from offline results.
