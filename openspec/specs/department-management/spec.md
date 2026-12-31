# department-management Specification

## Purpose

Defines what an accounting department is, the rules that protect departments, and the API through which departments are listed and maintained.

## Requirements

### Requirement: Department data
A department SHALL have a code (required, at most 10 characters, unique ignoring letter case) and a description (required, at most 100 characters). Leading and trailing spaces SHALL be removed before checking and storing, and the code SHALL keep the letter case entered.

#### Scenario: Valid department at the limits
- **WHEN** a department is created with a 10-character code and a 100-character description, each with surrounding spaces
- **THEN** it is stored with the spaces removed and the letter case kept

### Requirement: Department endpoints
The system SHALL offer under `/api/departments` listing, getting one department, creating (`201`), updating and deleting (`204`). A returned department SHALL carry its id, code, description and a version string. An unknown id SHALL get `404`.

#### Scenario: Create and read back
- **WHEN** an administrator creates a department and then gets it
- **THEN** the create responds `201` and the get returns the same code and description with an id and a version

#### Scenario: Unknown department
- **WHEN** an administrator gets, updates or deletes an id that does not exist
- **THEN** the response is `404`

### Requirement: Server-side department list
The list SHALL take the same parameters, limits, defaults, result shape and `400` answers as the role list: `sort` is `code` (default) or `description`, and search matches part of the code or description, ignoring letter case.

#### Scenario: One page
- **WHEN** 12 departments exist and page 2 with page size 10 is asked for
- **THEN** `items` holds the last 2 by code and `totalCount` is 12

#### Scenario: Search by description
- **WHEN** `search` is part of one department's description in another letter case
- **THEN** that department is returned and departments matching in neither field are not

### Requirement: Department input validation
Create and update SHALL respond `400` with a message for each invalid field, and store nothing, when the code or description is empty, only spaces or too long.

#### Scenario: Empty and too long values
- **WHEN** a department is posted with an empty description and an 11-character code
- **THEN** the response is `400` with a message for each of the two fields

### Requirement: Unique department code
Creating or updating a department with the code of another department, in any letter case, SHALL respond `409` with the ProblemDetails title `A department with this code already exists.` and change nothing.

#### Scenario: Duplicate in another case
- **WHEN** department `JUNIORS` exists and `juniors` is created
- **THEN** the response is `409` with that title and there is still one such department

### Requirement: Stale department updates are refused
An update SHALL carry the version that was read; without it the response SHALL be `400`. When the department has changed since, the response SHALL be `409` with the title `This department was changed by someone else. Reload it and try again.` and nothing SHALL be overwritten.

#### Scenario: Changed in the meantime
- **WHEN** an update carries a version older than the stored department's
- **THEN** the response is `409` with that title and the stored values are kept

### Requirement: Department deletion
Deleting a department that any user is assigned to, active or not, SHALL respond `409` with the title `The department cannot be deleted because users are assigned to it.` and change nothing. Any other department SHALL be deleted permanently.

#### Scenario: Assigned to a deactivated user
- **WHEN** an administrator deletes a department assigned only to a deactivated user
- **THEN** the response is `409` with that title and the department and assignment remain

#### Scenario: Unused department
- **WHEN** an administrator deletes a department no user is assigned to
- **THEN** the response is `204` and its code can be used again
