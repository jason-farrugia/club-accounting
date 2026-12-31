# Proposal

## Why

Club Accounting has a login API but no user interface, so nobody can use it from a browser. This change adds the first screens: the admin signs in and sees a protected dashboard with a greeting.

## What Changes

- A new web application in `frontend/`, built with Angular (latest stable) and Angular Material with its standard light theme, as the request asks.
- A login screen at `/login` that calls the existing `POST /api/auth/login`, with required-field, wrong-credentials and general failure messages.
- A dashboard at `/dashboard` with a top bar (`Club Accounting`, `Sign out`) and `Hello, <username>`.
- A browser session kept for the tab only, ending on sign-out, token expiry or a `401`, with `/dashboard` closed to signed-out users.
- Headless unit tests that need no running API, a committed npm lock file, ignore rules for build output and installed packages, and Readme instructions.

Approved designs: "Login", "Login - wrong credentials" (a state of `/login`) and "Dashboard". The values shown in them are sample data.

Out of scope: refresh-token exchange, server-side logout and revocation, backend API changes (including CORS), user management, roles, accounting features, production hosting and deployment.

## Capabilities

### New Capabilities

- `web-login`: the sign-in screen, its validation, progress and failure messages.
- `web-session`: what the browser keeps after sign-in, when the session ends, which pages are reachable and how API requests are authorised.
- `web-dashboard`: the signed-in landing screen and sign-out.
- `web-app-setup`: how a developer installs, runs, tests and builds the web application against the local API.

### Modified Capabilities

None. The API's behaviour (`user-authentication`, `admin-account`) is used as it is, and the existing setup requirements in `service-configuration` still hold.

## Impact

- New `frontend/` folder with its own dependencies; Node.js becomes a prerequisite.
- `Readme.md` and ignore rules are updated. The repository has no root `.gitignore` (only `backend/.gitignore`), so the frontend rules go in a new ignore file.
- In development the web application reaches the API at `http://localhost:5171` through its own dev server, so the backend is unchanged.
