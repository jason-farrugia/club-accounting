# department-access Specification

## Purpose

Defines which signed-in users may read or change departments, and that a Department Accountant is limited to the departments assigned to them.

## Requirements

### Requirement: Access to department endpoints
Department endpoints SHALL require a valid access token (`401` otherwise) of a user holding `ADMIN` or `DEPTACC` (`403` otherwise). Only `ADMIN` SHALL create, update or delete; others SHALL get `403`. A refused request SHALL read and change nothing.

#### Scenario: Neither role
- **WHEN** a signed-in user with neither `ADMIN` nor `DEPTACC` calls any department endpoint
- **THEN** the response is `403`

#### Scenario: No valid token
- **WHEN** a department endpoint is called without a valid access token
- **THEN** the response is `401`

#### Scenario: Accountant tries to change
- **WHEN** a Department Accountant without `ADMIN` creates, updates or deletes a department, assigned to them or not
- **THEN** the response is `403` and nothing changes

### Requirement: Department Accountants see only their departments
For a user with `DEPTACC` and without `ADMIN`, the list SHALL hold only assigned departments, applied before search, paging and counting, and reading any other department SHALL get `404`. A user with `ADMIN` SHALL see all departments, also when holding `DEPTACC`.

#### Scenario: List and counts
- **WHEN** an accountant assigned 2 of 4 departments lists or searches departments
- **THEN** only matching assigned departments are returned and `totalCount` counts only those

#### Scenario: Reading another department
- **WHEN** the accountant gets a department not assigned to them
- **THEN** the response is `404`

#### Scenario: Administrator who is also an accountant
- **WHEN** a user with both roles lists departments
- **THEN** all departments are returned and can be maintained

#### Scenario: No assignments
- **WHEN** a user holding `DEPTACC` with no assigned department lists departments
- **THEN** the list is empty and `totalCount` is 0

### Requirement: Access follows the stored roles and assignments
The system SHALL decide from the user's currently stored roles and department assignments on every request, so a change takes effect without a new sign-in.

#### Scenario: Assignment changed while signed in
- **WHEN** an accountant's departments are changed and they list departments with the same token
- **THEN** the new assignments apply

#### Scenario: Role removed while signed in
- **WHEN** `DEPTACC` is removed from a user without `ADMIN` who then calls a department endpoint with the same token
- **THEN** the response is `403`
