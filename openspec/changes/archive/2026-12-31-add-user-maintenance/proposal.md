# Proposal

## Why

The only account is the seeded `admin`, so nobody else can be given access. Administrators need to create, change and deactivate users, give them roles and a profile photo.

## What Changes

- Users gain a first name, last name, email address, active state and an optional profile photo.
- Administrator-only API to list (server-side search, sort, paging), get, create, update, deactivate and reactivate users and to maintain photos; a signed-in user can also read their own photo.
- New screens: users list, delete confirmation, new and edit user form with roles and photo, in wide and phone layouts, as in the approved designs.
- The side menu gains `Users`; the top bar shows the signed-in user's photo.
- "Delete" deactivates: the record is kept and can be reactivated.
- **BREAKING**: an inactive user cannot sign in (same `403` as a wrong password) and their access token is rejected with `401`.
- The `admin` account and the signed-in administrator's own account are protected against actions that would lock them out.
- Existing users stay valid and active after the database migration; names and email become mandatory when such a user is next saved.

Not included: self-registration, editing one's own profile or password, password reset or invitations, permanent removal of users, cropping or resizing photos, and changes to role maintenance or the theme.

## Capabilities

### New Capabilities

- `user-management`: user data, validation, the password rule, the administrator API, deactivation and protected accounts.
- `user-photo`: storing, reading, replacing and removing a user's profile photo, and who may do so.
- `web-user-maintenance`: the users list, delete and reactivate, and the user form.

### Modified Capabilities

- `user-authentication`: inactive users are refused at login and on protected endpoints.
- `admin-account`: the `admin` account cannot be deactivated, renamed or lose `ADMIN`.
- `web-app-layout`: `Users` menu entry, `/users` pages guarded, photo in the top bar.
- `web-session`: the `/users` pages need a session.
- `web-data-screens`: row actions that depend on the record's state, such as reactivate.

## Impact

- Backend: user data and its database migration, new user and photo endpoints, login, access token validation and admin seeding.
- Frontend: new users feature, side menu, top bar, routes and small generic extensions of the shared list and form.
- No new external services; `dotnet build` and `dotnet test` keep working without SQL Server.
