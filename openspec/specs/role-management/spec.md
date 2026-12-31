# role-management Specification

## Purpose

Defines what a role is, the rules that protect roles, and the API through which roles are listed and maintained.

## Requirements

### Requirement: Role data
A role SHALL have a code (required, at most 10 characters, unique ignoring letter case) and a description (required, at most 100 characters). Leading and trailing spaces SHALL be removed before checking and storing, and the code SHALL keep the letter case entered. A user SHALL be able to hold several roles, and a role to be held by several users.

#### Scenario: Valid role at the limits
- **WHEN** a role is created with a 10-character code and a 100-character description
- **THEN** it is stored as entered

#### Scenario: Several roles for one user
- **WHEN** two roles are assigned to one user
- **THEN** the user holds both

### Requirement: Role endpoints
The system SHALL offer under `/api/roles` listing, getting one role, creating (`201`), updating and deleting (`204`). A returned role SHALL carry its id, code, description and a version string. Getting, updating or deleting an unknown id SHALL respond `404`.

#### Scenario: Create and read back
- **WHEN** an administrator creates a role and then gets it
- **THEN** the create responds `201` and the get returns the same code and description with an id and a version

#### Scenario: Unknown role
- **WHEN** an administrator gets, updates or deletes an id that does not exist
- **THEN** the response is `404`

### Requirement: Server-side role list
The list SHALL accept `page` (from 1, default 1), `pageSize` (1 to 100, default 10), `search`, `sort` (`code` or `description`, default `code`) and `direction` (`asc` or `desc`, default `asc`). It SHALL return `items` holding only the asked page and `totalCount` of all matches. Search SHALL match part of the code or description, ignoring letter case. Other values SHALL get `400`.

#### Scenario: One page
- **WHEN** 12 roles exist and page 2 with page size 10 is asked for
- **THEN** `items` holds the last 2 roles by code and `totalCount` is 12

#### Scenario: Search
- **WHEN** `search` is `treas` and a role has code `TREASURER`
- **THEN** that role is returned and roles matching in neither field are not

#### Scenario: Unknown sort field
- **WHEN** `sort` names any other field
- **THEN** the response is `400`

### Requirement: Role input validation
Create and update SHALL respond `400` with a message for each invalid field, and store nothing, when the code or description is empty, only spaces or too long.

#### Scenario: Empty and too long values
- **WHEN** a role is posted with an empty description and an 11-character code
- **THEN** the response is `400` with a message for each of the two fields

### Requirement: Unique role code
Creating or updating a role with the code of another role, in any letter case, SHALL respond `409` with the ProblemDetails title `A role with this code already exists.` and change nothing.

#### Scenario: Duplicate in another case
- **WHEN** role `TREASURER` exists and `treasurer` is created
- **THEN** the response is `409` with that title and there is still one such role

### Requirement: Protected ADMIN role
The `ADMIN` role MUST NOT be deleted and its code MUST NOT change, including its letter case. Its description SHALL be editable. A refused request SHALL get `409` with the title `The ADMIN role cannot be deleted.` or `The code of the ADMIN role cannot be changed.`

#### Scenario: Delete or rename ADMIN
- **WHEN** an administrator deletes `ADMIN` or updates its code
- **THEN** the response is `409` with the matching title and the role is unchanged

#### Scenario: Edit the description
- **WHEN** an administrator updates only the description of `ADMIN`
- **THEN** the new description is stored

### Requirement: Role deletion
Deleting a role that any user holds, whether that user is active or not, SHALL respond `409` with the title `The role cannot be deleted because users have it.` and keep the role and its assignments. Any other role except `ADMIN` and `DEPTACC` SHALL be deleted permanently.

#### Scenario: Role in use
- **WHEN** an administrator deletes a role that a user holds
- **THEN** the response is `409` with that title and the role and assignment remain

#### Scenario: Unused role
- **WHEN** an administrator deletes a role that no user holds
- **THEN** the response is `204` and its code can be used again

### Requirement: Stale updates are refused
An update SHALL carry the version that was read; without it the response SHALL be `400`. When the role has changed since that version was read, the response SHALL be `409` with the title `This role was changed by someone else. Reload it and try again.` and the stored role SHALL NOT be overwritten.

#### Scenario: Changed in the meantime
- **WHEN** an update carries a version older than the stored role's
- **THEN** the response is `409` with that title and the stored values are kept

### Requirement: Protected DEPTACC role
The `DEPTACC` role MUST NOT be deleted and its code MUST NOT change, including its letter case. Its description SHALL be editable. A refused request SHALL get `409` with the title `The DEPTACC role cannot be deleted.` or `The code of the DEPTACC role cannot be changed.`

#### Scenario: Delete or rename DEPTACC
- **WHEN** an administrator deletes `DEPTACC` or updates its code
- **THEN** the response is `409` with the matching title and the role is unchanged

#### Scenario: Edit the description
- **WHEN** an administrator updates only the description of `DEPTACC`
- **THEN** the new description is stored
