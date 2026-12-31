# Tasks

Commands run in `frontend/` unless stated otherwise. "Tests pass" means `npm test -- --watch=false`.

## 1. Application setup

- [x] 1.1 From the repository root, create `frontend/` with `npx @angular/cli@22 new frontend --style=css --ssr=false --skip-git --ai-config=none --defaults`, then delete `frontend/README.md` and `frontend/.vscode/`. Verify `npm run build` and tests pass, `package-lock.json` exists and `git status` shows no `node_modules`, `dist` or `.angular`
- [x] 1.2 In `frontend/`, run `npx ng add @angular/material@22 --skip-confirmation --defaults`; keep the Azure light theme, remove the Material Symbols link and set the page title to `Club Accounting` in `src/index.html`. Verify the build passes without budget warnings
- [x] 1.3 Add `frontend/proxy.conf.json` (`/api` to `http://localhost:5171`) and set `proxyConfig` in the `serve` target of `angular.json`. Verify with `npm start` and a temporary listener on port 5171 (outside the repository) that a request to `/api/x` on the dev server reaches it

## 2. Session and API access (`frontend/src/app/core/auth/`)

- [x] 2.1 Generate `authentication-api.ts`: post username and password to `/api/auth/login` and type the request and response. Verify its spec checks method, relative URL, body and result with `HttpTestingController`
- [x] 2.2 Generate `authentication.ts`: `signIn`, the current session, `clear`, `signOut`, one `sessionStorage` key, unreadable value treated as signed out. Verify specs: the four values and computed expiry are stored; the password is in no storage; `localStorage` and `document.cookie` stay empty; a failed sign-in stores nothing; `signOut` clears, navigates to `/login` and sends no request
- [x] 2.3 Add the one-second expiry check to `authentication.ts`, started by sign-in and by creation with a stored session. Verify specs with fake timers: expiry while idle signs out and sends no refresh request; a session restored after reload ends at its original expiry; no timer remains after sign-out

## 3. Screens (`frontend/src/app/features/`)

- [x] 3.1 Generate `features/login/`: card, typed form with the not-blank validator, `pending` and `errorMessage` signals, submit button, navigation to `/dashboard`. Verify specs: empty starting fields and masked password; both required messages with no request; spaces-only password; form submit (Enter) and button both send; button disabled and no second request while pending; `403` shows `Invalid username or password.` above the button; `0`, `400` and `500` show `Sign in failed. Please try again.`; button re-enabled and nothing stored after failure; resubmitting removes the old message
- [x] 3.2 Style `features/login/login.css` as in design.md "Look". Verify against the approved "Login" and "Login - wrong credentials" screens at 1440x900
- [x] 3.3 Generate `features/dashboard/`: toolbar with `Club Accounting` and `Sign out`, and `Hello, <username>`, styled as in design.md "Look". Verify specs: the three texts and nothing else; `Sign out` calls `signOut` and sends no request; compare with the approved "Dashboard" screen at 1440x900

## 4. Access control and routing

- [x] 4.1 Generate `core/auth/session-guard.ts` and `core/auth/guest-guard.ts`. Verify specs: unexpired session allows the dashboard; none or expired clears it and redirects to `/login`; `/login` with an unexpired session redirects to `/dashboard`, and is allowed otherwise
- [x] 4.2 Define the lazy `login` and `dashboard` routes with their guards and the `''` and `**` redirects in `app.routes.ts`; reduce `app.ts` to a router outlet (inline template, delete `app.html` and `app.css`) and update `app.spec.ts`. Verify `app.routes.spec.ts` with `RouterTestingHarness`: signed out, `/dashboard`, `/` and an unknown path end on `/login`; signed in, they show the dashboard and `/login` leads to `/dashboard`
- [x] 4.3 Generate `core/auth/bearer-interceptor.ts` and register it with `provideHttpClient(withInterceptors(...))` in `app.config.ts`. Verify specs: Bearer token on another `/api/` request; none on login, without a session or on a non-`/api/` URL; `401` clears the session and navigates to `/login`; other errors leave the session

## 5. Documentation and integration

- [x] 5.1 Update the root `Readme.md`: remove "only the back-end exists", add the Node.js prerequisite (`^22.22.3 || ^24.15.0 || >=26.0.0`) and the commands to install (`npm ci`), run together with the API (`npm start`, `http://localhost:4200`), test and build. Verify each frontend command runs as written
- [x] 5.2 From a clean state run `npm ci`, `npm run build` and the tests with no API running; verify all pass and `git status` shows nothing generated
- [x] 5.3 Check the structure: `src/app` holds only `core`, `features` and `app.*`; no `HttpClient` in `features/` outside specs; no `localStorage`, `document.cookie` or `console.` in application code; `backend/` is unchanged
- [x] 5.4 In a browser, run the flows (sign in as `admin` / `pass`, wrong password, API stopped, reload, sign out, `/login` while signed in) against the API in Development. Without SQL Server, use a temporary stub on port 5171 outside the repository and report real API sign-in as unverified; without a browser, report these checks and the visual comparison as not done
