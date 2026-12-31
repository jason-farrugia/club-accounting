# Design

## Context

See `proposal.md` for motivation and `specs/` for behaviour. What shapes the approach:

- Backend layers are Domain, Application, Infrastructure, Api and DbInstaller. Use cases are plain classes; endpoints are mapped by `Map…` extension methods; a fallback policy requires a signed-in user. Inbound claim mapping is off, so the user id is the `sub` claim.
- `AdminSeeder` returns as soon as `admin` exists. API tests run on in-memory SQLite, where `RowVersion` only has a default and never changes by itself.
- The Angular app has `core/auth` and `features/{login,dashboard}`, no `shared/` yet, and no icon font. The dashboard owns the top bar. The theme already defines the menu colours and card shadow (`material-theme.scss`).
- The approved screens show a `Users` menu entry and a user photo. Both are #5 and are not built.

## Goals / Non-Goals

**Goals:**
- A list query, paged result, list page, form page and admin policy that #5 reuses unchanged.
- No new NuGet or npm package.

**Non-Goals:**
- A generic repository, mediator or generic CRUD endpoints.
- Keeping the list's search, sort or page when returning from the form.

## Decisions

### 1. Data model

- `Role : AuditableEntity` with `Code`, `NormalizedCode`, `Description`, `NormalizedDescription`, the two maximum lengths and the `ADMIN` code as constants, `IsAdministrator`, and methods that trim and set both forms together.
- `UserRole : AuditableEntity` with `UserId` and `RoleId`, unique on the pair. Deleting a user cascades; the role foreign key is **restrict**, so the database also blocks deleting a held role when an assignment arrives between check and delete.
- Unique index on `NormalizedCode`. Migration `AddRoles`; it seeds no data.

*Alternative:* an EF many-to-many without a join class. It would have no audit columns, unlike every other table.

### 2. Generic list contract

`Application/Common` holds `ListRequest` (raw `page`, `pageSize`, `search`, `sort`, `direction`), `ListQuery` (validated, built from a request plus the record type's allowed sort fields and default; returns field errors otherwise) and `PagedResult<T>`. A page past the end returns no items with the real `totalCount`; the offset is computed without `int` overflow.

Search compares the upper-invariant term with `NormalizedCode` and `NormalizedDescription`; sorting uses the same columns, then `Id`. This ignores case on both providers and does not depend on the SQL Server collation.

*Alternative:* `ToUpper()` in the query. SQLite's `upper()` only handles ASCII, so tests and production would differ.

### 3. Use cases and outcomes

One class per use case (list, get, create, update, delete). Validation and the role rules live in Application. Each returns a result with a status (`Success`, `Invalid` with field errors, `NotFound`, `DuplicateCode`, `ProtectedRole`, `InUse`, `Stale`); the endpoint only maps it to HTTP. Update checks in this order: input, existence, version, `ADMIN` code (ordinal comparison, so a case change counts), duplicate.

`IRoleRepository` hides EF exceptions, because Application cannot see them:
- Save: `DbUpdateConcurrencyException` becomes `Stale`. A `DbUpdateException` becomes `DuplicateCode` if another role now has the normalized code, otherwise it is rethrown.
- Delete: `ExecuteDeleteAsync`, so a concurrent edit does not fail a delete. A `DbException` becomes `InUse` if the role is now assigned, otherwise it is rethrown.

### 4. HTTP contract

| Endpoint | Success | Errors |
| --- | --- | --- |
| `GET /api/roles` | `200 {items,totalCount}` | `400` |
| `GET /api/roles/{id:long}` | `200 {id,code,description,version}` | `404` |
| `POST /api/roles` `{code,description}` | `201` with the role and `Location` | `400`, `409` |
| `PUT /api/roles/{id:long}` `{code,description,version}` | `200` with the role | `400`, `404`, `409` |
| `DELETE /api/roles/{id:long}` | `204` | `404`, `409` |
| `GET /api/auth/me` | `200 {username,roles}` | `401` |

`version` is `RowVersion` as an invariant decimal string (a JSON number would lose precision); missing or unparsable is a `400` on `version`. Validation errors are keyed `code`, `description`, `version`, `page`, and so on. The duplicate-code `409` also carries a ProblemDetails extension `field: "code"`, so the form can place it without matching the title text. `409` titles are those in `specs/role-management`.

### 5. Admin policy

One policy, `AuthorizationPolicies.Administrator`: authenticated user plus `AdministratorRequirement`. Its handler reads `sub` and calls the `GetSignedInUserHandler` use case, which `/api/auth/me` also uses, so both read the database on each request. The role endpoints are one route group with this policy.

*Alternative:* role claims in the token. A change would then need a new sign-in.

### 6. Seeding

`AdminSeeder` stays the only hosted service, so the order is fixed: (1) ensure the `ADMIN` role, in every environment; (2) ensure `admin`, as now, without returning from the whole method; (3) if `admin` exists, ensure the assignment. Each insert runs in its own DI scope, and on `DbUpdateException` re-reads in a fresh scope and continues if the row is there, otherwise rethrows. A fresh scope keeps a failed entity from being saved again.

*Alternative:* migration data. Audit columns would not be filled, and the admin user does not come from a migration.

### 7. Signed-in routes, current user and 403

- `app.routes.ts` gets one pathless parent route with `sessionGuard` that loads the layout, with `dashboard` and `roles` as lazy children. The `''` redirect stays before it.
- `core/auth/CurrentUser` loads `/api/auth/me` once per access token and shares a request in flight; `isAdmin` is a signal. A failed load counts as non-admin and is not cached.
- `adminGuard` (on `roles`) waits for that load, so a reload keeps an administrator on the page.
- A new `forbidden-interceptor.ts`: a `403` from `/api/` (not login) drops the cached roles and navigates to `/dashboard`.

### 8. Layout

`core/layout` holds `SignedInLayout` (top bar and page outlet) and `SideMenu` (entries with icon, admin-only flag, `routerLinkActive` so sub-pages stay highlighted). From 600px the menu is a plain column under the top bar. Below 600px it is in a `mat-sidenav` in `over` mode that covers the top bar, as in "Phone - menu open"; choosing an entry or the backdrop closes it. The router outlet is not inside any `@if`, so crossing the breakpoint keeps the page. The top bar's `Sign out` colour rule moves here from the dashboard.

### 9. Reusable list and form

- `ListPage<T>` takes a title, columns, labels for `New` and search, a `load(query)` function, `editLink(row)`, `canDelete(row)` and `rowName(row)` (for accessible action names), and emits `delete`. It owns the query state: search debounced and trimmed, `switchMap` so a late answer is dropped, first page on a new search, sort or size, step back when a page comes back empty but records remain, and a public `reload()`. It renders `DataTable` (MatTable, MatSort without the unsorted state, MatPaginator) or, on phones, `DataCards` with a `Sort by` menu, a direction button and a paginator without page size.
- `FormPage` takes a title, the `FormGroup`, `saving` and a form-level error, projects the fields, and provides `Save` and `Cancel`. Helpers: trimmed required and max-length validators, the message for a control's error, and a function that puts a `400` or `409` answer on the matching controls or returns a form-level message. A server error clears when the field is edited.
- `ConfirmDialog` and `ErrorBanner` are generic. The `Delete` button and banner use the theme's `error` and `error-container` variables.
- Icons (menu, dashboard, roles, edit, delete, search, close, sort arrows) are SVG literals registered with `MatIconRegistry` through `provideAppIcons()`.
- `injectIsPhone()` wraps `BreakpointObserver` (`max-width: 599.98px`) for both layout and list. Tests use a fake from `src/testing/`.

*Alternative:* one responsive table restyled into cards with CSS. Headers would disappear and the `Sort by` control would still be needed.

## Structure

No new project. References between projects are unchanged.

| Project / folder | New or changed |
| --- | --- |
| `Domain/Entities` | `Role`, `UserRole` |
| `Application/Common` (new) | `ListRequest`, `ListQuery`, `SortDirection`, `PagedResult` |
| `Application/Roles` (new) | `IRoleRepository`, the five handlers, `RoleInput` validation, result and status types |
| `Application/Authentication` | `GetSignedInUserHandler`, `SignedInUser`; `IUserRepository.FindByIdAsync` |
| `Infrastructure/Persistence` | two configurations, `DbSet`s, `Repositories/RoleRepository`, migration `AddRoles`, `AdminSeeder` |
| `Api/Authorization` (new) | policy name, requirement, handler |
| `Api/Authentication` | `CurrentUserEndpoint`, `CurrentUserResponse`; policy registration |
| `Api/Roles` (new) | `RoleEndpoints`, request and response types |
| `Api/Common` (new) | `PagedResponse` |
| `tests/…` | tests next to the area they cover; the fakes grow |

One public type per file. In `frontend/src/app`:

| Folder | Holds | Imports from |
| --- | --- | --- |
| `core/auth` | `current-user`, `admin-guard`, `forbidden-interceptor`; `authentication-api` gets `me()` | `shared` |
| `core/layout` (new) | `signed-in-layout`, `side-menu` | `core`, `shared` |
| `shared/ui` (new) | `list-page/`, `form-page/`, `confirm-dialog/`, `error-banner/`, `icons/`, `phone` | nothing in the app |
| `features/dashboard` | greeting only | `core` |
| `features/roles` (new) | `role-api`, `role`, `role-list`, `role-form`, `roles.routes` | `core`, `shared` |

`shared/ui` components have one user feature today. They are there because the request requires them to be reusable and free of anything about roles.

## Risks / Trade-offs

- [The new API fails at startup on a database without the migration] → Run the database installer first; documented in `Readme.md`.
- [No SQL Server in the factory] → The migration is checked by the model-match test only; report real SQL Server behaviour as unverified.
- [SQLite never changes `RowVersion`] → Stale tests change the stored value directly; the EF concurrency-token race stays covered only by the mapping.
- [Two instances starting cannot be run truly in parallel on one SQLite connection] → A test interceptor inserts the competing row just before the seeder saves.
- [Sort order of punctuation and non-ASCII letters can differ between providers] → Accepted.
- [Cached roles go stale in the browser] → Cosmetic only: the API decides, and a `403` or reload corrects the menu.

## Migration Plan

1. Run `ClubAccounting.DbInstaller` (applies `AddRoles`), then start the new API; it creates `ADMIN` and assigns it to `admin`.
2. Deploy the web application with or after the API.

Rollback: the previous API ignores the new tables, so redeploy it; dropping the tables is optional.
