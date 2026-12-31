# Spec Delta

## MODIFIED Requirements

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
