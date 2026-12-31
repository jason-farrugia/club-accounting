# web-look Specification

## Purpose

Defines the appearance shared by all screens of the web application, so that every screen looks the same without choosing its own colours and shapes.

## Requirements

### Requirement: Shared colours
All screens SHALL use these colours: primary `#4f46e5` with white text; primary container `#e0e7ff` with text `#1e1b4b`; page background `#f3f4f9`; cards and top bars white with border `#e3e5ee`; text `#111827`; secondary text `#4b5563`; field and outlined button border `#6b7280`; errors `#ba1a1a`.

#### Scenario: Primary action
- **WHEN** a screen shows a filled primary button that is enabled
- **THEN** the button is `#4f46e5` with white text

#### Scenario: Page, card and text
- **WHEN** a screen with a card is shown
- **THEN** the page is `#f3f4f9`, the card is white with an `#e3e5ee` border, main text is `#111827` and secondary text is `#4b5563`

#### Scenario: Controls at rest
- **WHEN** a field or outlined button is neither focused nor in error
- **THEN** its border is `#6b7280`

### Requirement: Shared shapes and headings
Buttons and fields SHALL have 10px corners, and cards and dialogs 16px corners. Cards SHALL have a soft shadow of about `0 4px 16px rgba(17,24,39,.08)`. Page headings SHALL have weight 600, shown in a real semibold face of the application font or else in the nearest loaded weight.

#### Scenario: Rounded controls and cards
- **WHEN** a screen with a card, fields and buttons is shown
- **THEN** the buttons and fields have 10px corners and the card has 16px corners and the soft shadow

#### Scenario: Page heading
- **WHEN** a page heading is shown
- **THEN** it is semibold

### Requirement: Look defined once for the application
The application's colours, corner sizes and card shadow SHALL be defined once for the whole application, on Angular Material's theming. A screen's own styles MUST NOT restate them as literal values, so that new screens get the look by default.

#### Scenario: A screen added later
- **WHEN** a new screen uses standard cards, fields and buttons without colour or corner styles of its own
- **THEN** they appear in the shared look

### Requirement: Side menu colours
The application-wide definitions SHALL include the colours of a dark side menu for later screens to use: background `#151b35`, text `#c3c8dc`, and an active entry of `#4f46e5` with white text. This capability adds no menu to any screen.

#### Scenario: A menu built later
- **WHEN** a side menu is built using the shared menu colours
- **THEN** it has the listed colours without defining any of its own

### Requirement: Light theme only
The application SHALL use a light theme whatever the browser's or system's colour preference. It SHALL NOT offer a dark mode or a theme switch.

#### Scenario: System prefers dark
- **WHEN** a user whose system prefers a dark colour scheme opens the application
- **THEN** the screens are shown in the light look

### Requirement: Usable at phone width
The Login and Dashboard screens SHALL fit viewports down to 360 CSS pixels wide without sideways scrolling, with all their content and controls visible and usable.

#### Scenario: Login on a phone
- **WHEN** the login screen, with or without messages, is shown 360 pixels wide
- **THEN** there is no sideways scrolling and both fields and the `Sign in` button are usable

#### Scenario: Dashboard with a long username
- **WHEN** the dashboard is shown 360 pixels wide for a user with a long username
- **THEN** there is no sideways scrolling and `Sign out` stays usable
