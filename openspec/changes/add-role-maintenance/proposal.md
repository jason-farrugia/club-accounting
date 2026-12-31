# Proposal

## Why

There are no roles, any signed-in user may do anything, and the signed-in area has no menu. An administrator needs to maintain roles; as the first maintenance screen it also establishes the menu, list and form that user maintenance (#5) will reuse.

## What Changes

- Roles with a code and a description; a user can hold several.
- An `ADMIN` role is created at startup when missing and given to an existing `admin` user, without changing the password. It cannot be deleted or have its code changed.
- Role endpoints to list (server-side search, sort and paging), get, create, update and delete, for `ADMIN` users only (`403` for others).
- An endpoint that returns the signed-in user's username and role codes. The login contract does not change.
- A signed-in layout with the top bar and a dark side menu; a menu button on phones.
- A reusable list (grid, or cards on phones) and a reusable form page, with role maintenance screens built on them, matching the approved designs.
- A database migration. Existing databases must be migrated before the new API version starts.

Not included: the Users menu entry, user screens, role assignment and the user photo in the top bar (all #5, although the designs show the menu entry and photo); permissions beyond what `ADMIN` allows; refresh-token exchange, server logout and token revocation; theme and Login restyling (already done).

## Capabilities

### New Capabilities

- `role-management`: role data, its rules and the role endpoints.
- `role-access`: who may use admin-only endpoints and how the signed-in user's roles are reported.
- `web-app-layout`: the layout of the signed-in area, its side menu and the admin-only pages.
- `web-data-screens`: the behaviour shared by all maintenance list and form pages.
- `web-role-maintenance`: the role list, form and delete screens.

### Modified Capabilities

- `admin-account`: startup also ensures the `ADMIN` role and gives it to `admin`.
- `web-dashboard`: the dashboard is no longer only a top bar and greeting.
- `web-session`: session rules apply to every signed-in page, not only the dashboard.

## Impact

- API: new role and signed-in user endpoints. Existing endpoints unchanged.
- Database: new role and user-role tables through a new migration.
- Web application: new layout, routes and screens.
- Documentation: `Readme.md` where setup or upgrade commands change.
