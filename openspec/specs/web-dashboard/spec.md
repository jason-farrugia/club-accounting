# web-dashboard Specification

## Purpose

Defines the screen a signed-in user lands on, which greets them and lets them sign out.

## Requirements

### Requirement: Sign out
`Sign out` SHALL clear the stored session and go to `/login` without making an API call.

#### Scenario: Signing out
- **WHEN** a signed-in user presses `Sign out`
- **THEN** the session is cleared, `/login` is shown and no request is sent

#### Scenario: Returning after sign-out
- **WHEN** a signed-out user opens `/dashboard` again
- **THEN** the user is redirected to `/login`

### Requirement: Dashboard greeting
The application SHALL show at `/dashboard`, inside the signed-in layout, the heading `Hello, <username>` using the username that signed in, on the page background with the appearance defined by `web-look`. The page content SHALL be nothing else.

#### Scenario: After signing in
- **WHEN** a user signs in as `admin`
- **THEN** the top bar, the side menu with `Dashboard` highlighted and `Hello, admin` are shown
