# Spec Delta

## REMOVED Requirements

### Requirement: Greeting-only dashboard
**Reason**: The dashboard now sits in the signed-in layout with a side menu, so it no longer shows only a top bar and greeting.
**Migration**: Replaced by "Dashboard greeting"; the top bar and menu are defined by `web-app-layout`.

## ADDED Requirements

### Requirement: Dashboard greeting
The application SHALL show at `/dashboard`, inside the signed-in layout, the heading `Hello, <username>` using the username that signed in, on the page background with the appearance defined by `web-look`. The page content SHALL be nothing else.

#### Scenario: After signing in
- **WHEN** a user signs in as `admin`
- **THEN** the top bar, the side menu with `Dashboard` highlighted and `Hello, admin` are shown
