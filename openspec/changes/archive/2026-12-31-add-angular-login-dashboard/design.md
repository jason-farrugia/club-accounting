# Design

## Context

See proposal.md for motivation. The repository has a .NET back end in `backend/` and no front end. What the design relies on:

- `POST /api/auth/login` (`backend/src/ClubAccounting.Api/Authentication/LoginEndpoint.cs`) matches the request's contract: `200` with `accessToken`, `refreshToken`, `expiresIn`; `403` for bad credentials; `400` for a missing or blank field.
- The Development launch profile listens on `http://localhost:5171`.
- Angular CLI and Angular Material are at 22.3, which needs Node.js `^22.22.3 || ^24.15.0 || >=26.0.0`. CLI 22 defaults to standalone components, zoneless change detection and Vitest with jsdom. `ng add @angular/material` defaults to the Azure theme used in the approved screens.
- There is no root `.gitignore`. `ng new` creates `frontend/.gitignore` covering `node_modules`, `dist` and `.angular/cache`.

## Goals / Non-Goals

**Goals:**

- A small application whose session rules live in one place and can be tested with a fake clock and a fake HTTP back end.
- Screens built from Angular Material components and theme variables.

**Non-Goals:**

- State or UI libraries besides Angular Material, `NgModule`s, server-side rendering.
- End-to-end test framework.
- Self-hosted fonts.

## Decisions

### Create with the CLI

`ng new frontend` (`--style=css --ssr=false --skip-git --ai-config=none`) from the repository root, then `ng add @angular/material`. Files are created with `ng generate`, so names follow the installed CLI. The generated `frontend/README.md` and `.vscode/` are removed: the root `Readme.md` is the one place for instructions. The generated `frontend/.gitignore` supplies the ignore rules; `backend/.gitignore` is not touched.

### `Authentication` owns the session; `AuthenticationApi` owns the HTTP call

- `AuthenticationApi` posts to `/api/auth/login` and holds the request and response types. The request asks for API access to be separate from authentication logic.
- `Authentication` offers `signIn(username, password)`, the current session, `clear()` (forget the session) and `signOut()` (`clear()` and navigate to `/login`). Sign-out, expiry and `401` all use `signOut()`. The guard uses `clear()`, because it redirects by returning a `UrlTree`.
- The session is one JSON value under one `sessionStorage` key: access token, refresh token, `expiresAt` (`Date.now() + expiresIn * 1000`) and username. A missing or unreadable value means signed out. The password is passed straight to the API call and never kept.
- "Signed in" compares `expiresAt` with `Date.now()` at the moment of the question. It is not a `computed` signal, which would cache an answer that time makes stale.

### Expiry is checked every second while a session exists

`Authentication` starts the check after sign-in and when it is created with a stored session (reload). When `expiresAt` has passed it calls `signOut()` and stops.

Alternative: one `setTimeout` for the remaining lifetime. Rejected because browser timers can be delayed by the time a computer slept, leaving the dashboard open well after expiry. A one-second comparison with the wall clock corrects itself and costs nothing noticeable.

### Two guards and one interceptor

- `sessionGuard` on `/dashboard`: unexpired session, else `clear()` and redirect to `/login`.
- `guestGuard` on `/login`: unexpired session redirects to `/dashboard`.
- Routes: `login`, `dashboard` (both `loadComponent`), and `''` (`pathMatch: 'full'`) and `**` redirecting to `dashboard`.
- `bearerInterceptor` acts only on URLs starting with `/api/`, except `/api/auth/login`; every other request passes through untouched, so the token cannot leave the app's own API. It adds the header when a session exists, and on `401` calls `signOut()` and rethrows.

The application has no protected API call yet. The interceptor is therefore proven by its tests with `HttpTestingController`.

### Login form

A typed reactive form with a validator that rejects empty and whitespace-only values (`Validators.required` accepts spaces). Alternative: Signal Forms; reactive forms are chosen as the long-established fit for Material's form field and error display. Component state (`pending`, `errorMessage`) is in signals, as zoneless change detection needs.

The button is `type="submit"`, so Enter submits natively. `submit()` also returns early while a request is pending. `status === 403` shows the credentials message; every other error shows the general one. The username is sent and stored as typed.

### Look

- Keep the Material theme from `ng add` (Azure, light, Roboto from Google Fonts); drop the unused icon font link. The page title is `Club Accounting`.
- Use theme variables, not the exported hex values: page `--mat-sys-surface`, login card `--mat-sys-surface-container-lowest` (white), toolbar `--mat-sys-surface-container`, error text `--mat-sys-error`.
- Login: outlined `mat-card`, 400px wide, centred in the viewport, 32px padding, 16px gaps; outlined form fields with `subscriptSizing="dynamic"` so no empty hint space separates them; full-width filled button.
- Dashboard: 64px `mat-toolbar` with 24px side padding and an outlined button; greeting in the headline-medium type, 32px/24px padding.

### Lint and coverage tooling

The factory's Angular check requires lint and coverage, so the project has `angular-eslint` with an `npm run lint` script and `@vitest/coverage-v8`. This was first listed as a non-goal and was added during implementation.

### Development proxy

`frontend/proxy.conf.json` forwards `/api` to `http://localhost:5171`, referenced by `proxyConfig` in the `serve` target of `angular.json`, so plain `npm start` uses it.

## Structure

`frontend/` is a new top-level folder, beside `backend/`. The back end does not change. The layout follows the `angular-architecture` skill; there is nothing for `shared/` to hold, so it is not created.

```
frontend/
├── angular.json, package.json, package-lock.json, .gitignore
├── proxy.conf.json
└── src/
    ├── index.html, main.ts, styles.css, material-theme.scss
    └── app/
        ├── app.ts, app.config.ts, app.routes.ts      (+ app.spec.ts, app.routes.spec.ts)
        ├── core/auth/
        │   ├── authentication-api.ts     HTTP call and its types
        │   ├── authentication.ts         session, expiry, sign-out
        │   ├── session-guard.ts
        │   ├── guest-guard.ts
        │   └── bearer-interceptor.ts     (each with its .spec.ts)
        └── features/
            ├── login/      login.ts, .html, .css, .spec.ts
            └── dashboard/  dashboard.ts, .html, .css, .spec.ts
```

`features/` may import from `core/`; `core/` never imports from `features/`; the two features do not import each other. Only `app.routes.ts` refers to the pages.

## Risks / Trade-offs

- Tokens in `sessionStorage` are readable by injected script → accepted by the request; no third-party scripts are added and Angular's template escaping is not bypassed.
- Fonts come from Google's servers, so an offline machine falls back to another font → the standard Material setup; self-hosting can follow with production hosting.
- With the API stopped, the dev proxy answers with a `5xx` rather than a connection error → both show the general message.
- The factory has no usable SQL Server, so signing in against the real API may stay unverified → check the screens against a temporary stub outside the repository and say so in the result.
