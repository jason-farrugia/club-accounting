---
type: architecture
title: Web application
description: The Angular app in frontend/, covering its structure, routes, app-wide look, login and dashboard screens, session lifecycle, route guards, HTTP interceptor and dev proxy.
tags: [frontend, angular, authentication, session, theme]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T14:34:16.193Z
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
  - id: openwiki-source-9c08fc549e7018d120fdf0a9
    resource: repo://frontend/src/app/features/dashboard/dashboard.ts
  - id: openwiki-source-98b70fe98b7e629ce263152c
    resource: repo://frontend/src/app/features/login/login.html
  - id: openwiki-source-cc9569c8cb9fddc0d5682ea4
    resource: repo://frontend/src/app/features/login/login.ts
  - id: openwiki-source-e0d2528ecae0acfe091d723d
    resource: repo://frontend/src/material-theme.scss
  - id: openwiki-source-3ff4abdbd6522e4a1a90b684
    resource: repo://frontend/src/styles.css
generated: { by: "copilot", at: "2026-12-31T14:34:16.193Z" }
---

# Web application

`frontend/` holds an Angular 22 application with Angular Material (light theme). It signs a user in through the [login API](authentication.md) and shows a greeting. There are no accounting screens yet.

## Structure

| Place | Responsibility |
| --- | --- |
| `src/app/core/auth/authentication-api.ts` | HTTP call to `/api/auth/login` and its types |
| `src/app/core/auth/authentication.ts` | Owns the session: sign in, read, clear, sign out, expiry |
| `src/app/core/auth/*-guard.ts`, `bearer-interceptor.ts` | Access control for routes and requests |
| `src/app/features/login`, `features/dashboard` | The two screens |
| `src/app/app.routes.ts`, `app.config.ts` | Routes and providers |

Components are standalone, and screens are loaded lazily by route.

## Routes

| Path | Guard | Result |
| --- | --- | --- |
| `/login` | `guestGuard` | A signed-in user goes to `/dashboard` |
| `/dashboard` | `sessionGuard` | Without an unexpired session, clears it and goes to `/login` |
| empty or unknown | none | Redirects to `/dashboard`, so its guard applies |

## Login screen

A field that is empty or only whitespace shows its required message and no request is sent, since the API rejects blank values. While a request runs the button is disabled and further submits are ignored. A `403` shows `Invalid username or password.`; any other failure shows `Sign in failed. Please try again.` Success navigates to `/dashboard`.

## Dashboard

A white top bar with a bottom border, holding the application name and `Sign out`, then `Hello, <username>`. The name is the one typed at sign-in, not one returned by the API. Sign out clears the session and navigates to `/login` without calling the API.

## Look and theme

The application is light only, with no dark mode or theme switch, and uses Angular Material. The look is defined app-wide so screens do not restate values:

| Place | What it defines |
| --- | --- |
| `src/material-theme.scss` | `mat.theme()` with a blue base palette, then system token overrides for the colours (indigo `#4f46e5` primary) and weight-600 headline tokens; button, field, card and dialog overrides for 10px (buttons, fields) and 16px (cards, dialogs) corners |
| `src/material-theme.scss` variables | `--app-card-shadow`, and `--app-menu-background`, `-text`, `-active-background`, `-active-text` for a dark side menu |
| `src/styles.css` | `h1` headings and the bottom border of every `mat-toolbar` |
| `src/app/app.config.ts` | Cards and form fields are outlined by default |
| `src/index.html` | Loads Roboto including weight 600 |

The card border, corners and shadow are set on the outlined card, and the field corners on the outlined field, so a screen that picks another appearance loses them. The `--app-menu-*` variables are not used yet, as there is no side menu. In screen CSS, use `--mat-sys-*` and `--app-*` variables rather than literal colours or corner sizes. The `web-look` spec in `openspec/specs/` states the required appearance.

## Session lifecycle

The session (access token, refresh token, expiry time, username) is one JSON entry in `sessionStorage`, so it survives a reload but not closing the tab. The password is not stored. The expiry time is computed from `expiresIn` at sign-in. A missing, unreadable or expired entry counts as signed out.

While a session exists, `Authentication` compares the clock with the expiry every second and signs out when it has passed. A repeated check is used because one long timer would run late after the computer slept. The refresh token is stored but never used, so a user signs in again when the access token expires.

## Requests to the API

`bearerInterceptor` adds `Authorization: Bearer <accessToken>` only to URLs starting with `/api/`, and never to the login request. A `401` on such a request signs the user out and still passes the error to the caller.

Always call the API with relative `/api/...` URLs; an absolute URL gets no token. In development, `npm start` proxies `/api` to `http://localhost:5171` (`proxy.conf.json`), so the back end needs no CORS setup. Production hosting is not set up.

## Extending

Add a screen under `src/app/features/` (it gets the [look](#look-and-theme) without extra styling), add a route with `sessionGuard` before the wildcard route, and keep HTTP calls in a separate API service as `AuthenticationApi` does. See [testing](testing.md) for how to run tests and lint.
