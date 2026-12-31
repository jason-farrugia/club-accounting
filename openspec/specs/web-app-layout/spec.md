# web-app-layout Specification

## Purpose

Defines the layout shared by all signed-in pages, its side menu on wide and narrow screens, and which pages only administrators can open.

## Requirements

### Requirement: Signed-in layout
Every signed-in page SHALL show a white top bar with `Club Accounting`, the signed-in user's photo and a `Sign out` button, a dark left side menu using the shared menu colours, and the page content beside it, as in the approved designs.

#### Scenario: Any signed-in page
- **WHEN** a signed-in user opens the dashboard, a roles page or a users page
- **THEN** the top bar, side menu and page content are shown

### Requirement: Menu entries
The menu SHALL offer `Dashboard`; then, only for users holding `ADMIN`, `Roles` and `Users`; then, for users holding `ADMIN` or `DEPTACC`, `Departments`. Each SHALL have an icon. The entry of the current section, including its sub-pages, SHALL be filled with the accent colour.

#### Scenario: Administrator on a role form
- **WHEN** an administrator is on a role form page
- **THEN** `Dashboard`, `Roles`, `Users` and `Departments` are shown and `Roles` is highlighted

#### Scenario: Administrator on a user form
- **WHEN** an administrator is on a user form page
- **THEN** `Users` is highlighted

#### Scenario: Department Accountant
- **WHEN** a user with `DEPTACC` and without `ADMIN` is signed in
- **THEN** the menu shows only `Dashboard` and `Departments`

#### Scenario: User without the role
- **WHEN** a user with neither `ADMIN` nor `DEPTACC` is signed in
- **THEN** the menu shows only `Dashboard`

### Requirement: Administrator pages are guarded
The application SHALL take the user's roles from the signed-in user endpoint. Opening a `/roles` or `/users` page or a department form, by link, address or reload, SHALL lead to `/dashboard` unless the user holds `ADMIN`. When the roles cannot be loaded, the user SHALL be treated as holding none.

#### Scenario: Non-administrator types the address
- **WHEN** a user without `ADMIN` opens `/roles`, `/roles/new`, `/roles/<id>`, `/users`, `/users/new`, `/users/<id>`, `/departments/new` or `/departments/<id>`
- **THEN** the user is on `/dashboard`

#### Scenario: Administrator reloads
- **WHEN** an administrator reloads a `/roles`, `/users` or `/departments` page
- **THEN** the same page is shown

#### Scenario: Role lost while signed in
- **WHEN** a role, user or department request from a page is answered with `403`
- **THEN** the user is taken to `/dashboard` and the menu shows only the entries their current roles allow

### Requirement: Menu on narrow screens
Below 600 pixels wide the side menu SHALL be hidden and the top bar SHALL have a menu button, with an accessible name, that opens it over the page. Choosing an entry or dismissing the menu SHALL close it.

#### Scenario: Choosing an entry on a phone
- **WHEN** a user opens the menu at phone width and chooses an entry
- **THEN** that page is shown and the menu is closed

### Requirement: Own photo in the top bar
The top bar of every signed-in page SHALL show the signed-in user's photo, or the person icon placeholder, next to `Sign out`, also on phones. It SHALL reflect a change to one's own photo after it is saved, without a new sign-in.

#### Scenario: User without the role
- **WHEN** a user without `ADMIN` who has a photo is signed in
- **THEN** their photo is shown next to `Sign out`

#### Scenario: Own photo changed
- **WHEN** an administrator saves a new photo on their own account
- **THEN** the top bar shows it

### Requirement: The departments list is guarded
Opening `/departments`, by link, address or reload, SHALL lead to `/dashboard` unless the user holds `ADMIN` or `DEPTACC`.

#### Scenario: Neither role
- **WHEN** a user with neither role opens `/departments`
- **THEN** the user is on `/dashboard`

#### Scenario: Department Accountant
- **WHEN** a Department Accountant opens or reloads `/departments`
- **THEN** the list is shown
