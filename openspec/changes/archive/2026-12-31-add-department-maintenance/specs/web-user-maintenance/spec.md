# Spec Delta

## ADDED Requirements

### Requirement: Department selection
While `DEPTACC` is chosen, the user form SHALL show `Departments` below `Roles`, as in the approved "User form - departments" design: a multi-select offering every department, however many there are, with the chosen ones as removable chips showing the code. Otherwise the field SHALL be hidden.

#### Scenario: Choosing the role
- **WHEN** an administrator adds `DEPTACC` to a user and later removes it
- **THEN** `Departments` appears and then disappears

#### Scenario: Editing an accountant
- **WHEN** an accountant with two departments is edited
- **THEN** both are shown as chips

#### Scenario: Many departments
- **WHEN** more departments exist than one list page can hold
- **THEN** all of them can be chosen

### Requirement: Departments are required for an accountant
With `DEPTACC` chosen and no department, `Save` SHALL show `Choose at least one department.` at `Departments` and send nothing. A save without `DEPTACC` SHALL remove the user's departments.

#### Scenario: Nothing chosen
- **WHEN** `DEPTACC` is chosen, no department is chosen and `Save` is pressed
- **THEN** the message is shown and the form stays open

#### Scenario: Role removed and saved
- **WHEN** `DEPTACC` is removed from an accountant and the user is saved
- **THEN** the save succeeds and the user has no departments
