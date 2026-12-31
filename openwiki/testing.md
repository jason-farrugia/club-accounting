---
type: testing
title: Testing
description: How the back-end and web application tests run without SQL Server or a live API, the SQLite test host, and what remains unverified.
tags: [testing, xunit, sqlite, vitest, angular]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T17:48:42.725Z
sources:
  - id: openwiki-source-f74a41dac35965d52eba820d
    resource: repo://backend/ClubAccounting.slnx
  - id: openwiki-source-18ed736f5cdeb6f3b0808681
    resource: repo://backend/tests/ClubAccounting.Api.Tests/Infrastructure/ApiFactory.cs
  - id: openwiki-source-83deca4e36b2234ad56d27a0
    resource: repo://backend/tests/ClubAccounting.Api.Tests/Infrastructure/CompetingSeederInterceptor.cs
  - id: openwiki-source-7aaa88341aa7cd2a41ae61bc
    resource: repo://backend/tests/ClubAccounting.Api.Tests/Infrastructure/ProtectedEndpointStartupFilter.cs
  - id: openwiki-source-54dc6890f00ca56710b10dbf
    resource: repo://backend/tests/ClubAccounting.Api.Tests/Persistence/AddUserMaintenanceMigrationTests.cs
  - id: openwiki-source-f3214c4b82e5b6e0e9caf202
    resource: repo://backend/tests/ClubAccounting.Api.Tests/Persistence/SchemaTests.cs
  - id: openwiki-source-1e411e52b7ca756071fbabb5
    resource: repo://frontend/angular.json
  - id: openwiki-source-1047363cf615000e4c9bb694
    resource: repo://frontend/package.json
  - id: openwiki-source-900c9ba1815d07ee013a5fdf
    resource: repo://frontend/src/app/app.config.spec.ts
  - id: openwiki-source-5503f58dfc6464d556ee3259
    resource: repo://frontend/src/app/app.routes.spec.ts
  - id: openwiki-source-059e8573f66ae20ba9957b6a
    resource: repo://frontend/src/testing/fake-breakpoint-observer.ts
  - id: openwiki-source-ff8792d1092a4a34f6cac894
    resource: repo://frontend/src/testing/session.ts
generated: { by: "copilot", at: "2026-12-31T17:48:42.725Z" }
---

# Testing

## Back end

Run `dotnet build` and `dotnet test` in `backend/`. Neither needs SQL Server or Docker. `dotnet format --verify-no-changes` checks formatting.

### Projects

- `ClubAccounting.Application.Tests`: unit tests of the login, signed-in user, role, user and department handlers, `DepartmentAccess`, `UserInput` validation, the `User` and `UserPhoto` entities and `ListQuery` validation, using hand-written fakes (extend them when a repository interface grows).
- `ClubAccounting.Api.Tests`: HTTP tests of login, protected endpoints, signing key startup rules, the current user, role, user, photo and department endpoints and their access rules, seeding (including `DEPTACC`), schema (including the department constraints) and the `AddUserMaintenance` migration.

### API test host

`ApiFactory` replaces the SQL Server registration with in-memory SQLite. The schema comes from `EnsureCreated`, not from the migrations, and `SqliteRowVersionModelCustomizer` defaults `RowVersion`, which SQLite cannot generate. Factories sharing one connection act like restarts on the same database. The factory always sets the connection string, signing key and admin password so local user secrets cannot affect tests.

`ProtectedEndpointStartupFilter` adds `/test/protected` with no authorization metadata, so it tests the fallback policy (see [authentication](authentication.md)). It reaches the route builder through an internal `__EndpointRouteBuilder` property, which a framework upgrade could break.

An optional interceptor lets a test interfere with saving: `CompetingSeederInterceptor` inserts the role and assignment first, as a second instance would. SQLite does not change `RowVersion` on update, so a stale-update test has to change the value itself.

`AddUserMaintenanceMigrationTests` reads the migration's operations instead of running them, to check that existing users stay active, the new name and email columns are nullable and the email index is filtered.

When startup fails, the test host may surface `ObjectDisposedException` instead of the real error, so assert on the captured log.

## Web application

In `frontend/`, after `npm ci`:

    npm test -- --watch=false
    npm run lint
    npm run build

Tests use the Angular CLI unit-test builder with Vitest and jsdom. They run headless and need no API: HTTP is faked with `HttpTestingController`. Specs sit beside the code they test. `src/testing/session.ts` stores a session as an earlier sign-in would have; specs clear `sessionStorage` before and after. `app.routes.spec.ts` drives the real routes to check redirects, including the admin-only `/roles` and `/users` routes and department forms, and the department list for `ADMIN` or `DEPTACC` (see [web application](web-app.md)). `src/testing/fake-breakpoint-observer.ts` stands in for the screen width, so phone behaviour of the layout and list can be tested. The shared list, form, avatar, dialog and banner, the photo loading and the role, user and department screens have their own specs. jsdom has no object URLs, so photo specs use `stubObjectUrls()` from `src/testing/object-urls.ts`. `app.config.spec.ts` checks that the application providers make cards and form fields outlined by default.

## Gaps

`SchemaTests` checks that migrations match the SQL Server model, but nothing runs them against a real SQL Server; in particular, applying `AddRoles`, `AddUserMaintenance` or `AddDepartments` and starting the API on SQL Server is unverified, as are the filtered email index and the create-user transaction there. The role, user and department screens were checked in a browser against a stub API only. When this change was made, migrating and logging in against a real server had not been verified.

The visual [look](web-app.md#look-and-theme) (colours, corners, shadow, heading weight, phone layout) has no automated tests, because jsdom does not compute the theme. Check theme and layout changes in a real browser.

There are no browser end-to-end tests of the web application, and signing in from it against the real API had not been verified when it was added.

`ClubAccounting.DbInstaller` has no automated tests, at the requester's choice, and neither test project references it. `dotnet build` still compiles it as part of the solution. Check changes to it by running it; a successful migration with it against a real SQL Server had not been verified when it was added.
