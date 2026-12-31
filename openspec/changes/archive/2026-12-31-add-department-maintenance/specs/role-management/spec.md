# Spec Delta

## ADDED Requirements

### Requirement: Protected DEPTACC role
The `DEPTACC` role MUST NOT be deleted and its code MUST NOT change, including its letter case. Its description SHALL be editable. A refused request SHALL get `409` with the title `The DEPTACC role cannot be deleted.` or `The code of the DEPTACC role cannot be changed.`

#### Scenario: Delete or rename DEPTACC
- **WHEN** an administrator deletes `DEPTACC` or updates its code
- **THEN** the response is `409` with the matching title and the role is unchanged

#### Scenario: Edit the description
- **WHEN** an administrator updates only the description of `DEPTACC`
- **THEN** the new description is stored

## MODIFIED Requirements

### Requirement: Role deletion
Deleting a role that any user holds, whether that user is active or not, SHALL respond `409` with the title `The role cannot be deleted because users have it.` and keep the role and its assignments. Any other role except `ADMIN` and `DEPTACC` SHALL be deleted permanently.

#### Scenario: Role in use
- **WHEN** an administrator deletes a role that a user holds
- **THEN** the response is `409` with that title and the role and assignment remain

#### Scenario: Unused role
- **WHEN** an administrator deletes a role that no user holds
- **THEN** the response is `204` and its code can be used again
