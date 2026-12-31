# Proposal

## Why

The web application uses a stock Angular Material theme with plain screens. The requester wants a modern look across the whole app (light, with a dark side menu), set now so that the screens of #4 and #5 are built in it.

## What Changes

- One app-wide look: indigo primary colour, light page background, white cards and top bars, set text and border colours, rounded corners, soft card shadow and semibold page headings. The application stays built on Angular Material, light only.
- Colours and corner sizes are defined once for the whole application, so later screens get them without restating values. This includes the dark side menu colours that #4 will use.
- Login (including its wrong-credentials state) takes the new look with the same content and layout.
- Dashboard takes the new look, with a white top bar with a bottom border and the same content.
- Behaviour, texts, fields, validation and routes do not change.

Not included: the side menu and its icons, the grid and the form (#4); the user screens and photo (#5); a dark mode or theme switch; a logo or new dashboard content; back-end changes; a new UI library.

## Capabilities

### New Capabilities

- `web-look`: the visual appearance shared by all screens of the web application: colours, shapes, headings, light-only theme and narrow-screen layout.

### Modified Capabilities

- `web-login`: the login screen and its wrong-credentials state keep the content and layout of the approved designs, but take their appearance from `web-look`.
- `web-dashboard`: the same for the dashboard, whose top bar becomes white with a bottom border.

## Impact

- `frontend/` only: the theme, the page font loading and the styles of the Login and Dashboard screens.
- No API, database or behaviour changes.

## Assumptions

- The values in the request are the reference for the new look. Where the earlier approved "Login", "Login - wrong credentials" and "Dashboard" designs differ in appearance, these values win; the designs still govern content and layout.
- "Phone width" means viewports down to 360 CSS pixels.
- The error colour stays `#ba1a1a`.
- The side menu colours are only defined by this change; nothing visible uses them until #4.
