---
type: architecture
title: Web application
description: The Angular app in frontend/, covering its structure, routes, signed-in layout with side menu, phone layout, role screens, reusable list and form, app-wide look, session lifecycle, guards, interceptors and dev proxy.
tags: [frontend, angular, authentication, authorization, layout, roles, session, theme]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T15:42:17.640Z
sources:
  - id: openwiki-source-1e411e52b7ca756071fbabb5
    resource: repo://frontend/angular.json
  - id: openwiki-source-5ac0c581a74a8f4d9a1c63a2
    resource: repo://frontend/proxy.conf.json
  - id: openwiki-source-f7308eb6eebd1383721ff064
    resource: repo://frontend/src/app/app.config.ts
  - id: openwiki-source-25ce0a71b5694e3176f5061c
    resource: repo://frontend/src/app/app.routes.ts
  - id: openwiki-source-d40d2b94800ad8ce30f758cc
    resource: repo://frontend/src/app/core/auth/authentication.ts
  - id: openwiki-source-837826a5d44dd16ce2e2f9d2
    resource: repo://frontend/src/app/core/auth/bearer-interceptor.ts
  - id: openwiki-source-871dd102a8ee71f6ec081a26
    resource: repo://frontend/src/app/core/auth/current-user.ts
  - id: openwiki-source-7e1fc313561616b83e084c28
    resource: repo://frontend/src/app/core/layout/side-menu.ts
  - id: openwiki-source-d4d7cb51d679b132a440bc6d
    resource: repo://frontend/src/app/core/layout/signed-in-layout.html
  - id: openwiki-source-15988471908fb4c8bcea8cfe
    resource: repo://frontend/src/app/core/layout/signed-in-layout.ts
  - id: openwiki-source-9c08fc549e7018d120fdf0a9
    resource: repo://frontend/src/app/features/dashboard/dashboard.ts
  - id: openwiki-source-98b70fe98b7e629ce263152c
    resource: repo://frontend/src/app/features/login/login.html
  - id: openwiki-source-cc9569c8cb9fddc0d5682ea4
    resource: repo://frontend/src/app/features/login/login.ts
  - id: openwiki-source-dc067f04d767d108b4d1744a
    resource: repo://frontend/src/app/features/roles/role-form.ts
  - id: openwiki-source-149b2a95bf534decc7de1c32
    resource: repo://frontend/src/app/shared/ui/form-page/server-errors.ts
  - id: openwiki-source-24a2af44c5430cc72413e553
    resource: repo://frontend/src/app/shared/ui/list-page/list-page.html
  - id: openwiki-source-d68741e430e175a2a85678f1
    resource: repo://frontend/src/app/shared/ui/list-page/list-page.ts
  - id: openwiki-source-a067c7eccda0fee6e39fb14d
    resource: repo://frontend/src/app/shared/ui/list-page/list-types.ts
  - id: openwiki-source-7736344ce0566dd0b1b5ee34
    resource: repo://frontend/src/app/shared/ui/phone.ts
  - id: openwiki-source-e0d2528ecae0acfe091d723d
    resource: repo://frontend/src/material-theme.scss
  - id: openwiki-source-3ff4abdbd6522e4a1a90b684
    resource: repo://frontend/src/styles.css
generated: { by: "copilot", at: "2026-12-31T15:42:17.640Z" }
---

# Web application

`frontend/` holds an Angular 22 application with Angular Material (light theme). It signs a user in through the [login API](authentication.md), shows a greeting, and lets an administrator maintain roles. There are no accounting screens yet.

## Structure

| Place | Responsibility |
| --- | --- |
| `src/app/core/auth/` | Session, login and current-user API calls, current-user cache, guards and interceptors |
| `src/app/core/layout/` | The signed-in layout and side menu |
| `src/app/features/login`, `dashboard`, `roles` | Screens; `roles` also holds its API service and types |
| `src/app/shared/ui/` | Reusable list page, form page, confirm dialog, error banner, icons and phone detection |
| `src/app/app.routes.ts`, `app.config.ts` | Routes and providers |

Components are standalone, and screens are loaded lazily by route.

## Routes

| Path | Guard | Result |
| --- | --- | --- |
| `/login` | `guestGuard` | A signed-in user goes to `/dashboard` |
| `/dashboard` | `sessionGuard` | Without an unexpired session, clears it and goes to `/login` |
| `/roles`, `/roles/new`, `/roles/:id` | `sessionGuard`, `adminGuard` | A user without ADMIN goes to `/dashboard` |
| empty or unknown | none | Redirects to `/dashboard`, so its guard applies |

Signed-in pages are children of one route that loads `SignedInLayout`; `sessionGuard` also runs on every move between them.

`CurrentUser` asks `GET /api/auth/me` once per access token and caches whether the user holds `ADMIN`. If that fails the answer is no, and the next page asks again. It only decides what is shown; the API checks every request itself.

## Signed-in layout

`SignedInLayout` has a white top bar with the application name and `Sign out`, and a dark navy side menu with icons: `Dashboard` and, for administrators only, `Roles`. The current section is highlighted, also on its sub-pages. Menu entries are a list in `side-menu.ts`; an entry marked `adminOnly` is hidden from others.

## Phone layout

Below 600px (`PHONE_QUERY`, read with `injectIsPhone()`):

- the menu is hidden, opens from a menu button in the top bar as an overlay, and closes after a choice or on the backdrop;
- list records show as cards (first column as heading) instead of a table, with a `Sort by` menu and direction button, and no page-size choice;
- forms use one column.

## Login screen

A field that is empty or only whitespace shows its required message and no request is sent, since the API rejects blank values. While a request runs the button is disabled and further submits are ignored. A `403` shows `Invalid username or password.`; any other failure shows `Sign in failed. Please try again.` Success navigates to `/dashboard`.

## Dashboard

`Hello, <username>` inside the layout. The name is the one typed at sign-in, not one returned by the API. `Sign out` (in the layout) clears the session and navigates to `/login` without calling the API.

## Reusable list and form

Neither knows about roles.

`ListPage` takes a title, New action, search label, columns (the first is the default sort), a `load(query)` function, an edit link, a row name and a `canDelete` test, and emits `deleteChosen`. Search, sorting and paging are done by the server. Search is sent 300 ms after typing stops and returns to page 1; an answer to an earlier request is dropped. Page sizes are 10 (default), 25 and 50. An empty result shows `Nothing found.`, a failed load a message, and if the current page no longer has records it steps back to one that does. Edit and delete are icon buttons with accessible names.

`FormPage` is a card with the projected fields, `Cancel` and `Save`. It submits only when the form is valid and not already saving. `applyServerErrors` puts `400` messages, and a `409` that names a `field`, on the matching controls; other conflict titles show above the form. The `requiredTrimmed` and `maxLengthTrimmed` validators match the API, which trims input.

`ConfirmDialog` asks before a permanent action, and `ErrorBanner` is a dismissible message.

## Role screens

- **List** (`/roles`): code and description. `ADMIN` has no delete action. Delete asks in a dialog naming the role; a refusal shows the API's title in a banner above the list, and the list reloads.
- **Form** (`/roles/new`, `/roles/:id`): for `ADMIN` the code is read-only with a hint. An update sends the `version` that was read, so a stale save is refused with a message. An unknown id shows `The role was not found.` `Cancel` and a successful save return to `/roles`.

The API rules are described in [architecture](architecture.md#role-feature).

Known gaps, from review of this change: an open delete dialog is not closed if the session expires meanwhile; a save or delete request is not cancelled when its page is left, so a late success can still navigate; and fields can be typed in while a role loads and are then overwritten.

## Look and theme

The application is light only, with no dark mode or theme switch, and uses Angular Material. The look is defined app-wide so screens do not restate values:

| Place | What it defines |
| --- | --- |
| `src/material-theme.scss` | `mat.theme()` with a blue base palette, then system token overrides for the colours (indigo `#4f46e5` primary) and weight-600 headline tokens; button, field, card and dialog overrides for 10px (buttons, fields) and 16px (cards, dialogs) corners |
| `src/material-theme.scss` variables | `--app-card-shadow`, and `--app-menu-background`, `-text`, `-active-background`, `-active-text` for a dark side menu |
| `src/styles.css` | `h1` headings and the bottom border of every `mat-toolbar` |
| `src/app/app.config.ts` | Cards and form fields are outlined by default |
| `src/app/shared/ui/icons/app-icons.ts` | SVG icons registered with `MatIconRegistry`; no icon font is loaded |
| `src/index.html` | Loads Roboto including weight 600 |

The card border, corners and shadow are set on the outlined card, and the field corners on the outlined field, so a screen that picks another appearance loses them. The side menu uses the `--app-menu-*` variables. In screen CSS, use `--mat-sys-*` and `--app-*` variables rather than literal colours or corner sizes. The `web-look` spec in `openspec/specs/` states the required appearance.

## Session lifecycle

The session (access token, refresh token, expiry time, username) is one JSON entry in `sessionStorage`, so it survives a reload but not closing the tab. The password is not stored. The expiry time is computed from `expiresIn` at sign-in. A missing, unreadable or expired entry counts as signed out.

While a session exists, `Authentication` compares the clock with the expiry every second and signs out when it has passed. A repeated check is used because one long timer would run late after the computer slept. The refresh token is stored but never used, so a user signs in again when the access token expires.

## Requests to the API

`bearerInterceptor` adds `Authorization: Bearer <accessToken>` only to URLs starting with `/api/`, and never to the login request. A `401` on such a request signs the user out and still passes the error to the caller. `forbiddenInterceptor` handles a `403` on any such request except login: it forgets the cached roles and goes to `/dashboard`.

Always call the API with relative `/api/...` URLs; an absolute URL gets no token. In development, `npm start` proxies `/api` to `http://localhost:5171` (`proxy.conf.json`), so the back end needs no CORS setup. Production hosting is not set up.

## Extending

Add a screen under `src/app/features/` (it gets the [look](#look-and-theme) without extra styling), add its route as a child of the signed-in route, with `adminGuard` if it is for administrators, and add a menu entry in `side-menu.ts`. Build maintenance screens on `ListPage` and `FormPage`, as `features/roles` does, and keep HTTP calls in a separate API service. See [testing](testing.md) for how to run tests and lint.
