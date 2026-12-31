# Spec Delta

## MODIFIED Requirements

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

## ADDED Requirements

### Requirement: The departments list is guarded
Opening `/departments`, by link, address or reload, SHALL lead to `/dashboard` unless the user holds `ADMIN` or `DEPTACC`.

#### Scenario: Neither role
- **WHEN** a user with neither role opens `/departments`
- **THEN** the user is on `/dashboard`

#### Scenario: Department Accountant
- **WHEN** a Department Accountant opens or reloads `/departments`
- **THEN** the list is shown
