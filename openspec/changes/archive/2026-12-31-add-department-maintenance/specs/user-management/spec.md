# Spec Delta

## ADDED Requirements

### Requirement: Department assignments of a user
Creating and updating a user SHALL take the ids of the user's departments, and a returned user SHALL carry them. A saved set SHALL replace the previous one; absent ids mean none. A change of only the departments SHALL count as a change of the user for stale-update checks.

#### Scenario: Assign and read back
- **WHEN** an administrator saves a user holding `DEPTACC` with two departments and reads them again
- **THEN** exactly those two departments are returned

#### Scenario: Deactivate and reactivate
- **WHEN** an accountant is deactivated and reactivated
- **THEN** their departments are unchanged

### Requirement: Departments require the DEPTACC role
A user saved with `DEPTACC` SHALL have at least one existing department, and a user saved without it SHALL have none. A violation SHALL get `400` with a message for the departments field and change nothing. Saving a user without `DEPTACC` and no departments SHALL remove their assignments.

#### Scenario: Accountant without a department
- **WHEN** a user is saved with `DEPTACC` and no department
- **THEN** the response is `400` with `Choose at least one department.`

#### Scenario: Departments without the role
- **WHEN** a user is saved with a department but without `DEPTACC`
- **THEN** the response is `400` with `Only users with the DEPTACC role can be assigned departments.`

#### Scenario: Unknown department
- **WHEN** a user is saved with a department that does not exist
- **THEN** the response is `400` and nothing is stored

#### Scenario: Role removed
- **WHEN** an accountant is saved without `DEPTACC` and without departments
- **THEN** their assignments are removed and those departments can be deleted if otherwise unused
