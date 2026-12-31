# web-dashboard Specification

## Purpose

Defines the screen a signed-in user lands on, which greets them and lets them sign out.

## Requirements

### Requirement: Greeting-only dashboard
The application SHALL show at `/dashboard` the content and layout of the approved "Dashboard" design, with the appearance defined by `web-look`: a white top bar with a bottom border, holding `Club Accounting` and a `Sign out` button, and below it, on the page background, the heading `Hello, <username>`, using the username that signed in. It SHALL show nothing else.

#### Scenario: After signing in
- **WHEN** a user signs in as `admin`
- **THEN** the dashboard shows the title, the `Sign out` button and `Hello, admin`

### Requirement: Sign out
`Sign out` SHALL clear the stored session and go to `/login` without making an API call.

#### Scenario: Signing out
- **WHEN** a signed-in user presses `Sign out`
- **THEN** the session is cleared, `/login` is shown and no request is sent

#### Scenario: Returning after sign-out
- **WHEN** a signed-out user opens `/dashboard` again
- **THEN** the user is redirected to `/login`
