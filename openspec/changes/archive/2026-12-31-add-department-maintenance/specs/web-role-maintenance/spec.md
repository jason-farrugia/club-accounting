# Spec Delta

## ADDED Requirements

### Requirement: DEPTACC code is read-only
On the form of the `DEPTACC` role the code SHALL be read-only, with the hint `The code of the DEPTACC role cannot be changed.`, and the description SHALL be editable.

#### Scenario: Editing DEPTACC
- **WHEN** an administrator edits `DEPTACC`
- **THEN** only the description can be changed and saved

## MODIFIED Requirements

### Requirement: Roles list
`/roles` SHALL show, as in the approved "Roles" and "Phone - Roles" designs, the title `Roles`, a `New role` button, a `Search roles` box and each role's code and description. Search SHALL match code or description and the default sort SHALL be code ascending. `ADMIN` and `DEPTACC` SHALL have an edit action and no delete action.

#### Scenario: Opening the list
- **WHEN** an administrator opens `/roles`
- **THEN** roles are listed by code and the `ADMIN` and `DEPTACC` rows have no delete action
