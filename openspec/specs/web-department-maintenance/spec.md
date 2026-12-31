# web-department-maintenance Specification

## Purpose

Defines the screens on which departments are listed, created, edited and deleted, and the read-only view a Department Accountant gets.

## Requirements

### Requirement: Departments list
`/departments` SHALL show, as in the approved "Departments" design, the title `Departments`, a `Search departments` box and each department's code and description, by code ascending at first. Administrators SHALL also get `New department` and per row edit and delete. Below 600 pixels wide rows SHALL be cards, as in "Phone - Departments".

#### Scenario: Administrator opens the list
- **WHEN** an administrator opens `/departments`
- **THEN** all departments are listed by code with `New department`, edit and delete

### Requirement: Read-only list for Department Accountants
For a Department Accountant without `ADMIN` the list SHALL show, as in the approved "Departments - accountant view" design, only their departments, with search, sorting and paging, and without `New department` or any row action, also in phone cards.

#### Scenario: Accountant on a phone
- **WHEN** an accountant opens `/departments` 360 pixels wide
- **THEN** their departments appear as cards with no `New department`, edit or delete

#### Scenario: Accountant opens a form address
- **WHEN** an accountant opens `/departments/new` or `/departments/<id>`
- **THEN** the user is on `/dashboard`

### Requirement: Department form
For administrators, `/departments/new` (title `New department`) and `/departments/<id>` (title `Edit department`) SHALL show `Code` and `Description`, as in the approved "Department form - new with errors" design. Invalid values SHALL be refused at their field, such as `Description is required.`, and a taken code SHALL show `A department with this code already exists.` at the code.

#### Scenario: Create a department
- **WHEN** an administrator enters a new code and description and presses `Save`
- **THEN** the list is shown with the new department

#### Scenario: Changed by someone else
- **WHEN** an administrator saves a department changed after the form was opened
- **THEN** `This department was changed by someone else. Reload it and try again.` is shown and nothing is overwritten

#### Scenario: Unknown department
- **WHEN** `/departments/<id>` is opened for a department that does not exist
- **THEN** a message says the department was not found and the user can return to the list

### Requirement: Delete a department with confirmation
Delete SHALL open a dialog titled `Delete department?` saying `The department <code> will be permanently deleted.` with `Cancel` and `Delete`, as in the approved "Departments - confirm delete" design. Only `Delete` SHALL delete. A refused delete SHALL show the server's message above the list in a dismissible banner.

#### Scenario: Confirmed
- **WHEN** an administrator confirms deleting an unused department
- **THEN** it is gone from the list

#### Scenario: Cancelled
- **WHEN** `Cancel` is pressed
- **THEN** no delete is requested

#### Scenario: Users assigned
- **WHEN** the department has assigned users, as in "Departments - delete refused"
- **THEN** `The department cannot be deleted because users are assigned to it.` is shown until dismissed and the department stays
