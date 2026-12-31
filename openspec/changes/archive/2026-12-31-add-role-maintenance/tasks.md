# Tasks

Backend paths are under `backend/`, web paths under `frontend/src/app/`. Behaviour is in `specs/`, structure and choices in `design.md`. Screens are checked against the approved designs, without the `Users` entry and user photo (#5).

## 1. Data model and seeding

- [x] 1.1 Add `Role` and `UserRole` to `src/ClubAccounting.Domain/Entities`, their configurations and `DbSet`s to `src/ClubAccounting.Infrastructure/Persistence`; verify with `SchemaTests` in `tests/ClubAccounting.Api.Tests` for a code differing only in case, a duplicate assignment, one user holding two roles, a role held by two users and deleting a held role being rejected
- [x] 1.2 Generate migration `AddRoles` with `dotnet ef` (`--project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api`); verify `The_migrations_match_the_sql_server_model` passes and the migration holds no data
- [x] 1.3 Add `IRoleRepository` (`Application/Roles`, the members seeding needs) and `RoleRepository` (Infrastructure), and extend `AdminSeeder` as in design decision 6; verify with `AdminSeedingTests`: empty database with and without password, existing `admin` without role (same password hash, with and without configured password), restart, edited `ADMIN` description kept
- [x] 1.4 Cover simultaneous startup: let `ApiFactory` accept a test interceptor that inserts the `ADMIN` role, then the assignment, just before the seeder saves it; verify startup succeeds with one of each

## 2. Access

- [x] 2.1 Add `IUserRepository.FindByIdAsync`, the role-codes query, `GetSignedInUserHandler` (`Application/Authentication`) and update `FakeUserRepository` plus a new `FakeRoleRepository`; verify with unit tests in `tests/ClubAccounting.Application.Tests` for a user with roles, without roles and unknown
- [x] 2.2 Add `GET /api/auth/me` (`src/ClubAccounting.Api/Authentication`) and map it in `Program.cs`; verify with API tests: `admin` gets `ADMIN`, a user without roles gets an empty list, no token and a deleted user get `401`, the login response is unchanged
- [x] 2.3 Add the Administrator policy, requirement and handler in `src/ClubAccounting.Api/Authorization` and register them; verified by the endpoint access tests of 3.4

## 3. Role API

- [x] 3.1 Add `ListRequest`, `ListQuery`, `SortDirection` and `PagedResult` to `src/ClubAccounting.Application/Common`; verify with unit tests for defaults, limits (page 0, page size 0 and 101), unknown sort field and direction
- [x] 3.2 Add the list and get use cases and repository queries (search and sort on the normalized columns, only `code` and `description`); verified through 3.4
- [x] 3.3 Add the create, update and delete use cases, input validation, result types and the repository's outcome mapping (design decision 3); verify with unit tests for trimming, limits (10/100 and 11/101), empty and space-only values, duplicate in another case, `ADMIN` delete and code change (including case only), `ADMIN` description edit, delete in use, stale and unknown id
- [x] 3.4 Add `RoleEndpoints`, request/response types (`Api/Roles`, `Api/Common`) as in design decision 4, register the handlers in `AddApplication` and map in `Program.cs`; verify with API tests covering every scenario of `role-management` and `role-access`, including `403` with nothing changed, `401` for missing, expired and tampered tokens, role removed while signed in, delete of a role held by a user, code reuse after delete and a stale update after changing `RowVersion` in the database
- [x] 3.5 Run `dotnet build` and `dotnet test` in `backend/`; verify no warnings and all tests pass

## 4. Web: session, roles and layout

- [x] 4.1 Add `shared/ui/icons` (`provideAppIcons`, registered in `app.config.ts`), `shared/ui/phone` and a fake breakpoint observer in `src/testing/`; verify with specs that each icon resolves and the phone signal follows the observer
- [x] 4.2 Add `me()` to `authentication-api`, `core/auth/current-user`, `admin-guard` and `forbidden-interceptor` (registered in `app.config.ts`); verify with specs: roles cached per token and reloaded for a new one, failed load is non-admin, guard redirects to `/dashboard`, `403` drops the role and navigates, login `403` is ignored
- [x] 4.3 Add `core/layout` (`signed-in-layout`, `side-menu`), using the `--app-menu-*` variables; verify with specs: admin sees `Dashboard` and `Roles`, others only `Dashboard`, current entry highlighted on a sub-page, `Sign out` works, no `Users` entry, and on a phone the named menu button opens the menu and a choice or the backdrop closes it
- [x] 4.4 Reduce `features/dashboard` to the greeting and nest `dashboard` under the layout route in `app.routes.ts`; verify `dashboard.spec.ts` and `app.routes.spec.ts` cover the greeting, signed-out redirects and expiry on a signed-in page

## 5. Web: reusable list and form

- [x] 5.1 Add `shared/ui/confirm-dialog` and `shared/ui/error-banner`; verify with specs for confirm, cancel and dismiss
- [x] 5.2 Add `shared/ui/list-page` with `ListPage`, `DataTable` and the query, column and paged-result types; verify with specs using a made-up record type: sorting both ways, search and the first-page reset, page sizes 10/25/50 default 10, late answer ignored, empty last page steps back, "nothing found", load error, withheld delete action, accessible action names
- [x] 5.3 Add `DataCards` with the `Sort by` menu and direction button for phones; verify with specs that cards can be searched, sorted, paged, edited and deleted and no page-size choice is shown
- [x] 5.4 Add `shared/ui/form-page` (`FormPage`, validators, error messages, server-error mapping); verify with specs: nothing sent while invalid, no second save while one runs, `400` and `409` shown at the field or on the form with values kept, `Cancel` emits without saving, one column on a phone

## 6. Web: role screens

- [x] 6.1 Add `features/roles` `role-api` and `role` types; verify with a spec of each request's method, URL, parameters and body
- [x] 6.2 Add `role-list` and `roles.routes`, and the lazy `roles` route with `adminGuard`; verify with specs: listed by code, `ADMIN` without delete, dialog text `The role <code> will be permanently deleted.`, `Cancel` requests nothing, confirmed delete reloads, refused delete shows a dismissible banner, non-admin and signed-out users are redirected and an admin reload stays
- [x] 6.3 Add `role-form` for `/roles/new` and `/roles/<id>`; verify with specs: create and edit return to the list, field messages (required, too long, duplicate at code), stale message, unknown id shows "not found" with a way back, load failure disables `Save`, `ADMIN` code read-only with the hint

## 7. Integration checks and documentation

- [x] 7.1 Update `Readme.md`: role maintenance, and running the database installer on an existing database before starting the new API; verify the commands match the repository
- [x] 7.2 Run `npm run lint`, `npm test -- --watch=false` and `npm run build` in `frontend/`; verify all pass without budget warnings
- [x] 7.3 Check in a browser (temporary Playwright outside the repository, stub API on port 5171) at 1440x900, 390x844 and 360 wide; verify each approved screen matches and nothing scrolls sideways
