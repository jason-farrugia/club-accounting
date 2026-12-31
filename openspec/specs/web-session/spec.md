# web-session Specification

## Purpose

Defines the web application's signed-in session: what is kept in the browser, when it ends, which pages it protects and how API requests are authorised.

## Requirements

### Requirement: Session kept for the tab only
After sign-in the application SHALL keep the access token, refresh token, access token expiry (from `expiresIn`) and the username in `sessionStorage`. It MUST NOT use `localStorage` or cookies for them, and MUST NOT store or log the password or tokens elsewhere.

#### Scenario: Reload
- **WHEN** a signed-in user reloads the dashboard in the same tab before the token expires
- **THEN** the user stays on the dashboard

#### Scenario: Tab closed
- **WHEN** the user closes the tab and opens the application in a new one
- **THEN** the user is signed out

#### Scenario: Stored data
- **WHEN** browser storage and cookies are inspected after sign-in
- **THEN** no token is in `localStorage` or cookies, and the password is stored nowhere

### Requirement: Dashboard requires a session
The application SHALL show signed-in pages (`/dashboard` and the `/roles` and `/users` pages) only with a stored access token that has not expired. Otherwise it SHALL clear the session and redirect to `/login` without showing the page. The empty path and unknown paths SHALL lead to `/dashboard`, so the same rule applies.

#### Scenario: No session
- **WHEN** a signed-out user opens `/dashboard`, `/` or an unknown path
- **THEN** the user ends on `/login` and the dashboard is never shown

#### Scenario: Expired token on navigation or reload
- **WHEN** a user with an expired access token opens or reloads `/dashboard`
- **THEN** the session is cleared and the user is on `/login`

#### Scenario: Role page without a session
- **WHEN** a signed-out user opens `/roles`
- **THEN** the user ends on `/login`

#### Scenario: User page without a session
- **WHEN** a signed-out user opens `/users`
- **THEN** the user ends on `/login`

### Requirement: Session ends when the access token expires
When the access token expires while a signed-in page is open, the application SHALL clear the session and go to `/login` without any user action. It SHALL NOT use the refresh token.

#### Scenario: Expiry while idle
- **WHEN** the access token expires while the dashboard is left open
- **THEN** the session is cleared and `/login` is shown

#### Scenario: Expiry after a reload
- **WHEN** the dashboard was reloaded and the access token then reaches its original expiry
- **THEN** the session is cleared and `/login` is shown

### Requirement: Signed-in users skip the login screen
A user with an unexpired session who opens `/login` SHALL be redirected to `/dashboard`.

#### Scenario: Opening login while signed in
- **WHEN** a signed-in user opens `/login`
- **THEN** the user is on `/dashboard`

### Requirement: API requests carry the access token
The application SHALL call the API with relative `/api/...` URLs and add `Authorization: Bearer <accessToken>` to each such request other than login while a session exists. It MUST NOT send the token anywhere else.

#### Scenario: API request while signed in
- **WHEN** the application sends an API request other than login
- **THEN** the request carries the Bearer token

#### Scenario: Login request
- **WHEN** the application sends the login request
- **THEN** it carries no access token

### Requirement: A rejected token ends the session
When an API request gets `401`, the application SHALL clear the session and redirect to `/login`.

#### Scenario: Unauthorised response
- **WHEN** an API request is answered with `401`
- **THEN** the session is cleared and `/login` is shown
