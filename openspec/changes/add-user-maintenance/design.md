# Design

## Context

See proposal.md for motivation and the delta specs for behaviour. The backend is layered (Domain, Application, Infrastructure, Api); the frontend has `core/`, `shared/` and `features/`. Role maintenance is the pattern to follow: one use case per action, a repository that reports save outcomes, `ListQuery` / `PagedResponse`, the `Administrator` policy, `app-list-page` and `app-form-page`.

Constraints found in the code:

- `UserRole` needs an existing user id, so a new user and their roles cannot be added in one `SaveChanges`.
- A role-only change does not modify the `Users` row, so its `RowVersion` would not change.
- `/api/auth/me` returns no user id, which the screens need for "own row", "own form" and "own photo".
- Tests run on SQLite with `EnsureCreated`; the migrations are SQL Server only.

## Goals / Non-Goals

**Goals:**

- Reuse the role maintenance building blocks; extend the shared list and form only in generic ways.
- Every protection is enforced by the API; the screens only mirror it.

**Non-Goals:**

- A "last administrator" rule: `admin` is always active and always holds `ADMIN`.
- Decoding images beyond their signature, and ending sessions on a password change.

## Structure

No new project or top-level folder. Project references and import directions stay as they are.

| Where | New | Changed |
|---|---|---|
| `ClubAccounting.Domain/Entities` | `UserPhoto` | `User` |
| `ClubAccounting.Application/Users` | use cases `ListUsers`, `GetUser`, `CreateUser`, `UpdateUser`, `DeactivateUser`, `ReactivateUser`, `GetUserPhoto`, `SetUserPhoto`, `RemoveUserPhoto` (`…Handler`); `IUserPhotoRepository`; input, result, status and outcome types; `PasswordRule` | |
| `ClubAccounting.Application/Authentication` | `IsUserActiveHandler` | `IUserRepository`, `LoginHandler`, `GetSignedInUserHandler`, `SignedInUser` |
| `ClubAccounting.Application/Roles` | | `IRoleRepository` (roles by ids, roles of several users) |
| `ClubAccounting.Infrastructure/Persistence` | `Configurations/UserPhotoConfiguration`, `Repositories/UserPhotoRepository`, migration `AddUserMaintenance` | `UserConfiguration`, `UserRepository`, `RoleRepository`, `ClubAccountingDbContext`, `AdminSeeder`, `DependencyInjection` |
| `ClubAccounting.Api/Users` | endpoints, photo endpoints, request and response types, problems | |
| `ClubAccounting.Api/Authorization` | `AdministratorOrSelfRequirement` and handler | `AuthorizationPolicies` |
| `ClubAccounting.Api/Authentication` | | `JwtBearerSetup`, `AuthenticationRegistration`, `CurrentUserResponse`, `CurrentUserEndpoint` |
| `frontend/src/app/shared/ui` | `avatar/` (presentational circle: image or person icon); in `list-page/` the cell and card template directives and the row action type | `list-page/*`, `form-page/`, `icons/` |
| `frontend/src/app/core` | `users/user-photo-api.ts`, `users/user-photo.{ts,html}` | `auth/current-user.ts`, `auth/authentication-api.ts`, `layout/` |
| `frontend/src/app/features/users` | `user.ts`, `user-api.ts`, `user-list`, `user-form`, `role-select`, `photo-picker`, `user-validators.ts`, `users.routes.ts` | |
| `frontend/src/app/app.routes.ts` | | lazy `users` route with `adminGuard` |
| `frontend/src/testing` | object URL stub (jsdom has none) | |

The photo loader is in `core/` because the layout and the users feature both use it and `shared/` may not use application services. The users feature asks `/api/roles` through its own `UserApi`, because a feature must not import from `features/roles`.

## Decisions

### User entity
`User` gets nullable `FirstName`, `LastName`, `Email`, the normalized form of each, and `IsActive` (true from the constructor, which stays as it is). Changes go through `SetUsername`, `SetName`, `SetEmail`, `SetPasswordHash`, `Deactivate` and `Reactivate`, with `Guard` clauses. `User` also holds the length limits, `AdministratorUsername = "admin"` (used by the seeder too) and `IsAdministratorAccount`. Normalized name columns follow the role precedent, so search and sort ignore case whatever the collation. The unique index on `NormalizedEmail` relies on the SQL Server provider's filter for nullable unique indexes (checked in the migration); SQLite treats nulls as distinct.

### Photo table
`UserPhoto` (`UserId` unique, `ContentType`, `Content`), cascade foreign key, so list and login queries never load bytes. The entity owns the 2 MB limit and the signature check (PNG 8 bytes, JPEG `FF D8 FF`) and derives the content type from it; the declared type and file name are ignored.

### Saving a user
- Input is trimmed and validated in Application (`UserInput`): required, lengths, email `^[^@\s]+@[^@\s]+\.[^@\s]+$`, password rule (`char.IsUpper`, `IsLower`, `IsDigit`, `!IsLetterOrDigit`, length 8). A null or white-space password on update keeps the hash.
- Order: validation `400`, unknown user `404`, stale version `409`, protections `409`, duplicates `409`, save.
- Protections are in the use cases; the endpoint passes the caller's id. The admin account's title wins when both apply.
- `IUserRepository.AddAsync(user, roleIds)` uses one transaction for user and assignments. `UpdateAsync(user, roleIds)` changes both in one `SaveChanges` and always marks `UpdatedAt` modified, so a role-only change bumps the version. The existing single-argument add stays for the seeder.
- The repository turns database failures into outcomes, as `RoleRepository` does: concurrency → stale, unique index → duplicate username or email, a role deleted meanwhile → unknown role (`400`).
- Duplicate problems carry `field` = `username` or `email`, so `applyServerErrors` places them.
- Deactivate and reactivate use the domain methods. They must not fail because of a concurrent edit: on a concurrency failure the repository reloads the user and the use case applies the change once more.
- The response carries `id`, `username`, `firstName`, `lastName`, `email` (null when unset), `isActive`, `roles` (`id`, `code`) and `version`. Requests send `roleIds`. List rows use the same shape, with roles read in one query for the page. `sort=status` ascending puts active first; ties go by username, then id.

### Refusing inactive users
`LoginHandler` adds `!user.IsActive` to the check after the password is verified, so timing is unchanged. `JwtBearerSetup` handles `OnTokenValidated`: it resolves `IsUserActiveHandler` from the request services and fails the token when the user is missing or inactive. Alternative: check in each policy. Rejected because endpoints without a policy would accept the token and it would give `403`.

### Photo endpoints
`GET|PUT|DELETE /api/users/{id}/photo`. `PUT` and `DELETE` need `Administrator`; `GET` needs a new `AdministratorOrSelf` policy that compares the route id with the token, so one endpoint serves both. `GET` sends `Cache-Control: no-store` and `X-Content-Type-Options: nosniff`.

`PUT` takes the image as the raw request body, not `IFormFile`. The endpoint reads at most 2 MB + 1 byte and `SetUserPhotoHandler` answers `400` with `errors.photo` = `Choose a JPEG or PNG image of at most 2 MB.`. This differs from the request's approach note on purpose: it limits what is read, needs no antiforgery exception or form limits, and gives every oversized upload the readable message, where a form over its limit is refused during binding without one. Uploading does not change the user's version.

### Signed-in user
`/api/auth/me` also returns `id`. `CurrentUser` exposes it as a signal, cleared only when the token changes, so the top bar keeps the photo after a `403`.

### Photos in the browser
`UserPhotoApi` gets, puts and deletes through `HttpClient`, and keeps a revision signal that a successful put or delete bumps. `app-user-photo` loads on user id or revision change, makes an object URL, revokes the old one (also on destroy) and shows the icon on any error. So the top bar follows one's own change without extra wiring.

### Shared list and form
- `ListColumn` gains `sortable` (default true) and `compact` (narrow column, label hidden); the default sort is the first sortable column and `Sort by` lists sortable ones.
- Templates projected into `app-list-page`: `appListCell="<key>"` for a custom cell (photo, badge) and `appListCard` to replace a card's content (the actions stay).
- `rowAction(row)` returns `{ label, icon }` or null and emits `actionChosen`; it takes the delete slot when delete is withheld.
- `app-form-page` gains `wide` (720 pixels, as designed). Role screens keep their width and behaviour.

### User form
- `role-select` is a `mat-select multiple` with chips in `mat-select-trigger`; chip buttons stop the click from opening the panel. A locked `ADMIN` has no remove button and a disabled option. Locks apply when the loaded username is `admin` (both hints for that account) or the loaded id is the signed-in user's (no hint).
- `photo-picker` checks type and size, previews through an object URL and reports "new file", "removed" or "unchanged". The form sends nothing until `Save`.
- Save order: user, then photo. If the photo step fails, the form keeps the returned user (id and version), changes the address with `Location.replaceState` (navigating would recreate the component), shows `Edit user`, clears the password and drops its required check, and keeps the pending photo.

### Migration
Generated with `dotnet ef`, then `IsActive` is edited to `defaultValue: true` so existing rows stay active. New name and email columns are nullable. A test reads the migration's operations, as it cannot run on SQLite.

## Risks / Trade-offs

- A query per authenticated request for the active flag → a primary key lookup; no cache, so deactivation is immediate.
- A file with a valid signature but broken content is stored → it is served with an image type and `nosniff`, and the screens show the icon when it cannot be displayed.
- Users without a photo cause a `404` request each → at most one per row; a `hasPhoto` flag can be added later.
- Chips inside a select are awkward for keyboard users → the options list adds and removes every role.
- No SQL Server in the factory → the migration, the filtered index and the transaction are only checked by inspection and on SQLite; report this as unverified.

## Migration Plan

Run `ClubAccounting.DbInstaller`, then deploy API and frontend together (the new API needs the new columns). Rollback: redeploy the old version; its inserts still work because the added columns are nullable or have a default. Running the migration's `Down` drops names, emails and photos, and lets deactivated users sign in again.
