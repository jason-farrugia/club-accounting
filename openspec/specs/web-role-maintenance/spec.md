# web-role-maintenance Specification

## Purpose

Defines the screens on which an administrator lists, creates, edits and deletes roles.

## Requirements

### Requirement: Roles list
`/roles` SHALL show, as in the approved "Roles" and "Phone - Roles" designs, the title `Roles`, a `New role` button, a `Search roles` box and each role's code and description. Search SHALL match code or description and the default sort SHALL be code ascending. `ADMIN` and `DEPTACC` SHALL have an edit action and no delete action.

#### Scenario: Opening the list
- **WHEN** an administrator opens `/roles`
- **THEN** roles are listed by code and the `ADMIN` and `DEPTACC` rows have no delete action

### Requirement: Role form
`/roles/new` SHALL show the title `New role` and `/roles/<id>` the title `Edit role`, each with `Code` and `Description` fields, as in the approved "Role form" designs. An empty or too long value SHALL be refused with a message at its field, such as `Description is required.`; a duplicate code SHALL show `A role with this code already exists.` at the code field.

#### Scenario: Create a role
- **WHEN** an administrator enters a new code and description and presses `Save`
- **THEN** the list is shown with the new role

#### Scenario: Invalid input
- **WHEN** the code is taken and, separately, the description is left empty
- **THEN** each problem is shown at its field and no role is created

#### Scenario: Role changed by someone else
- **WHEN** a user saves a role that was changed after the form was opened
- **THEN** `This role was changed by someone else. Reload it and try again.` is shown and nothing is overwritten

#### Scenario: Unknown role
- **WHEN** `/roles/<id>` is opened for a role that does not exist
- **THEN** a message says the role was not found and the user can return to the list

### Requirement: ADMIN code is read-only
On the form of the `ADMIN` role the code SHALL be read-only, with the hint `The code of the ADMIN role cannot be changed.`, and the description SHALL be editable.

#### Scenario: Editing ADMIN
- **WHEN** an administrator edits `ADMIN`
- **THEN** only the description can be changed and saved

### Requirement: Delete with confirmation
Delete SHALL open a dialog titled `Delete role?` saying `The role <code> will be permanently deleted.` with `Cancel` and `Delete`. Only `Delete` SHALL delete. A refused delete SHALL show the server's message above the list in a dismissible banner, as in the approved "Roles - delete refused" design.

#### Scenario: Confirmed
- **WHEN** an administrator presses `Delete` for an unused role
- **THEN** the role is gone from the list

#### Scenario: Cancelled
- **WHEN** an administrator presses `Cancel` in the dialog
- **THEN** no delete is requested

#### Scenario: Role in use
- **WHEN** the role is held by a user
- **THEN** `The role cannot be deleted because users have it.` is shown above the list until dismissed

### Requirement: DEPTACC code is read-only
On the form of the `DEPTACC` role the code SHALL be read-only, with the hint `The code of the DEPTACC role cannot be changed.`, and the description SHALL be editable.

#### Scenario: Editing DEPTACC
- **WHEN** an administrator edits `DEPTACC`
- **THEN** only the description can be changed and saved
