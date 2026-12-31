# web-app-layout Specification

## Purpose

Defines the layout shared by all signed-in pages, its side menu on wide and narrow screens, and which pages only administrators can open.

## Requirements

### Requirement: Signed-in layout
Every signed-in page SHALL show a white top bar with `Club Accounting` and a `Sign out` button, a dark left side menu using the shared menu colours, and the page content beside it, as in the approved designs. The top bar SHALL NOT show a user photo.

#### Scenario: Any signed-in page
- **WHEN** a signed-in user opens the dashboard or a roles page
- **THEN** the top bar, side menu and page content are shown

### Requirement: Menu entries
The menu SHALL offer `Dashboard` and, only for users holding `ADMIN`, `Roles`, each with an icon. The entry of the current section, including its sub-pages, SHALL be filled with the accent colour. There SHALL be no `Users` entry.

#### Scenario: Administrator on a role form
- **WHEN** an administrator is on a role form page
- **THEN** both entries are shown and `Roles` is highlighted

#### Scenario: User without the role
- **WHEN** a user without `ADMIN` is signed in
- **THEN** the menu shows only `Dashboard`

### Requirement: Administrator pages are guarded
The application SHALL take the user's roles from the signed-in user endpoint. Opening a `/roles` page, by link, address or reload, SHALL lead to `/dashboard` unless the user holds `ADMIN`. When the roles cannot be loaded, the user SHALL be treated as not holding it.

#### Scenario: Non-administrator types the address
- **WHEN** a user without `ADMIN` opens `/roles`, `/roles/new` or `/roles/<id>`
- **THEN** the user is on `/dashboard`

#### Scenario: Administrator reloads
- **WHEN** an administrator reloads a `/roles` page
- **THEN** the same page is shown

#### Scenario: Role lost while signed in
- **WHEN** a role request from a page is answered with `403`
- **THEN** the user is taken to `/dashboard` and the `Roles` entry is no longer shown

### Requirement: Menu on narrow screens
Below 600 pixels wide the side menu SHALL be hidden and the top bar SHALL have a menu button, with an accessible name, that opens it over the page. Choosing an entry or dismissing the menu SHALL close it.

#### Scenario: Choosing an entry on a phone
- **WHEN** a user opens the menu at phone width and chooses an entry
- **THEN** that page is shown and the menu is closed
