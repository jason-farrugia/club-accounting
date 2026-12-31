# Spec Delta

## MODIFIED Requirements

### Requirement: Greeting-only dashboard
The application SHALL show at `/dashboard` the content and layout of the approved "Dashboard" design, with the appearance defined by `web-look`: a white top bar with a bottom border, holding `Club Accounting` and a `Sign out` button, and below it, on the page background, the heading `Hello, <username>`, using the username that signed in. It SHALL show nothing else.

#### Scenario: After signing in
- **WHEN** a user signs in as `admin`
- **THEN** the dashboard shows the title, the `Sign out` button and `Hello, admin`
