# Tasks

Paths: `backend/src`, `backend/tests` and `frontend/src/app`. See design.md for how; the delta specs for what.

## 1. Data and migration

- [x] 1.1 `ClubAccounting.Domain`: extend `User` (names, email, normalized forms, `IsActive`, methods, limits, `AdministratorUsername`) and add `UserPhoto` (2 MB limit, signature check); verify `dotnet build` and, in 1.3, the entity behaviour
- [x] 1.2 `ClubAccounting.Infrastructure`: map the new columns and `UserPhotos` (unique `NormalizedEmail` and `UserId`, cascade); verify with `SchemaTests` cases for a duplicate email in another case, several users without email and a second photo row
- [x] 1.3 `ClubAccounting.Application.Tests`: test `User` (normalized values stay in step, new user active, deactivate and reactivate) and `UserPhoto` (JPEG, PNG, other content, exactly 2 MB and one byte more); verify `dotnet test`
- [x] 1.4 Add migration `AddUserMaintenance` with `dotnet ef`, set `IsActive` to `defaultValue: true`; verify a test over its operations (default true, nullable names and email, filtered email index) and `The_migrations_match_the_sql_server_model`
- [x] 1.5 `AdminSeeder`: use `User.AdministratorUsername`; verify `AdminSeedingTests`, including a restart after the admin's names, email and password were changed (data kept, no second admin, account active)

## 2. Inactive users and signed-in user

- [x] 2.1 `LoginHandler`: refuse inactive users after verifying the password; verify `LoginHandlerTests` (password still verified, no tokens) and a `LoginTests` case with the same `403` body as a wrong password
- [x] 2.2 Add `IsUserActiveHandler` and `OnTokenValidated` in `JwtBearerSetup`; verify API tests: deactivated after sign-in gets `401` on `/api/auth/me`, a role endpoint and the test endpoint; reactivated works again
- [x] 2.3 Return `id` from `/api/auth/me` (`SignedInUser`, `CurrentUserResponse`); verify `CurrentUserTests` and `GetSignedInUserHandlerTests`

## 3. User use cases and API

- [x] 3.1 `Application/Users`: `UserInput` and `PasswordRule`; verify unit tests for trimming, required and too long values, email formats (incl. `taylor@example`), each missing password character class, `Abcdef1!`, and blank password on create and edit
- [x] 3.2 Extend `IUserRepository` / `UserRepository` and `IRoleRepository` / `RoleRepository` (list with search and sort, add and update with roles, unique and unknown-role outcomes, roles per user) and update the fakes; verify `dotnet test`
- [x] 3.3 List and get use cases, endpoints and response types, registered in `AddApplication`; verify API tests for search by each field ignoring case, every sort field both ways, paging (12 users, page 2), invalid parameters `400`, inactive users listed, unknown id `404`
- [x] 3.4 Create and update use cases and endpoints with `UserProblems`; verify handler and API tests: create with two roles then read back, roles replaced, unknown role, duplicate username or email in another case (also of an inactive user), stale or missing version, role-only change marks the user modified, blank and new password at login, `admin` other fields editable, a user without names must supply them
- [x] 3.5 Deactivate and reactivate use cases and endpoints; verify handler and API tests: data, roles and photo kept, `204` when repeated, unknown id `404`, retry after a concurrent change
- [x] 3.6 Protected cases in the update and deactivate use cases; verify a test for each of the five refusals with its title, nothing changed, including a letter-case rename of `admin`
- [x] 3.7 `IUserPhotoRepository`, photo use cases, `AdministratorOrSelf` policy and photo endpoints; verify API tests: upload, replace, read with type and headers, remove (also when none), unknown user `404`, wrong content named `photo.png` and too large refused with the message and the old photo kept, own photo without `ADMIN`, another's `403`
- [x] 3.8 Access and secrecy tests: every user and photo endpoint gives `401` without a token and `403` without `ADMIN` (own photo read excepted) and changes nothing; no response or captured log holds a password or hash

## 4. Shared frontend pieces

- [x] 4.1 `shared/ui/list-page`: `sortable` and `compact` columns, `appListCell` and `appListCard` templates, `rowAction` / `actionChosen`; verify `list-page.spec.ts` cases for table and cards, and that the role list specs still pass
- [x] 4.2 `shared/ui`: `avatar` component, `users`, `person` and `restore` icons (paths from the design), `wide` on `form-page`; verify their specs
- [x] 4.3 `core/users`: `UserPhotoApi` and `app-user-photo`, with the object URL stub in `src/testing`; verify specs: loads with `HttpClient`, placeholder on `404` or image error, reload after put or delete, URLs revoked

## 5. Menu, top bar and routes

- [x] 5.1 `CurrentUser` and `authentication-api.ts`: expose the signed-in user's id; verify `current-user.spec.ts` (kept after `forget`, cleared for a new token)
- [x] 5.2 Add the `Users` entry after `Roles` and the own photo next to `Sign out`; verify `signed-in-layout.spec.ts` for admin and non-admin, phone and wide, highlight on a user form, and the photo updating after a save
- [x] 5.3 Add the lazy `users` routes in `app.routes.ts` with `adminGuard` under the session-guarded layout, starting from generated `user-list` and `user-form` components that groups 6 and 7 fill in; verify `app.routes.spec.ts`: signed out goes to `/login`, non-admin to `/dashboard` for all three addresses, reload keeps the page, a `403` leaves it

## 6. Users list

- [x] 6.1 `features/users`: `user.ts`, `user-api.ts`; verify `user-api.spec.ts` for every request
- [x] 6.2 `user-list`: columns with photo, dashes and status badge, phone card with `Sort by`; verify specs for the seeded `admin` row, sort and search requests, and cards
- [x] 6.3 Delete with the confirm dialog, reactivate, no delete on `admin` and own row, error banner; verify specs: confirm, cancel sends nothing, reactivate updates the row, refused action shows the server's title

## 7. User form

- [x] 7.1 `user-form` fields, validators and messages, password hint, side-by-side names, create and update, not found; verify specs for each message, nothing sent while invalid, blank password on edit, duplicate shown at its field, stale title, unknown user
- [x] 7.2 `role-select` with all roles (code and description) and removable chips, locks and hints; verify specs: add and remove, `admin` username read-only and `ADMIN` locked, own account locked also after renaming
- [x] 7.3 `photo-picker` and the save order; verify specs: preview only until `Save`, `Cancel` sends nothing, wrong type or size message with preview unchanged, upload failure then `Save` again gives one create and then an update with the new version

## 8. Integration checks

- [x] 8.1 Run `dotnet build`, `dotnet test`, and in `frontend` the lint, test (with coverage if configured) and build scripts; all succeed without SQL Server
- [x] 8.2 With a temporary Playwright Chromium and a stub API (or the API if a database is available), compare the eight approved screens at 1440 and 390 pixels and check no sideways scrolling at 360; report SQL Server migration and startup as unverified without credentials
