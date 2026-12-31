# user-management Specification

## Purpose

Defines what a user is, the rules for user data and passwords, the API through which administrators maintain users, and which accounts are protected.

## Requirements

### Requirement: User data
A user SHALL have a username (at most 256 characters), first name and last name (at most 100 each), email address (at most 256), password, active state and zero or more existing roles. Username, names and email SHALL be required when saved. Leading and trailing spaces SHALL be removed from them before checking and storing. A new user SHALL be active.

#### Scenario: Valid user
- **WHEN** an administrator creates a user with all required fields and two roles
- **THEN** the user is stored as active and holds both roles

#### Scenario: Missing and too long values
- **WHEN** a user is saved with an empty first name and a 101-character last name
- **THEN** the response is `400` with a message for each of the two fields and nothing is stored

#### Scenario: Unknown role
- **WHEN** a user is saved with a role that does not exist
- **THEN** the response is `400` and nothing is stored

### Requirement: Email address format
An email address SHALL have the form `name@domain`, with no spaces, exactly one `@`, and a domain that contains a dot with text on both sides. Any other value SHALL get `400` with a message for the email field.

#### Scenario: Domain without a dot
- **WHEN** a user is saved with the email `taylor@example`
- **THEN** the response is `400` with a message for the email field

### Requirement: Unique username and email
No two users SHALL have the same username or the same email address, ignoring letter case, whether active or not. A conflicting create or update SHALL respond `409`, change nothing, and have the title `A user with this username already exists.` or `A user with this email address already exists.`

#### Scenario: Duplicate in another case
- **WHEN** `jcarter` exists and `JCarter` is created
- **THEN** the response is `409` with the username title

#### Scenario: Email of an inactive user
- **WHEN** a user is saved with the email of a deactivated user, in any letter case
- **THEN** the response is `409` with the email title

#### Scenario: Users without an email
- **WHEN** several users stored before this change have no email address
- **THEN** they do not conflict with each other

### Requirement: Password rule
A new or changed password SHALL have at least 8 characters including an upper case letter, a lower case letter, a digit and a symbol (any character that is neither letter nor digit). Otherwise the response SHALL be `400` with a message for the password field. The rule SHALL NOT apply to the seeded admin password.

#### Scenario: Weak password
- **WHEN** a password is shorter than 8 characters or lacks one of the four kinds of character
- **THEN** the response is `400` and nothing is stored

#### Scenario: Strong password
- **WHEN** a user is created with the password `Abcdef1!`
- **THEN** the user can sign in with exactly that password

### Requirement: Password on create and edit
A password SHALL be required when creating a user. When updating, an absent, empty or all-space password SHALL keep the current one; any other value SHALL replace it.

#### Scenario: Blank on edit
- **WHEN** a user is updated with a blank password
- **THEN** the old password still signs the user in

#### Scenario: New password on edit
- **WHEN** a user is updated with a valid new password
- **THEN** the new password signs in and the old one does not

### Requirement: Passwords stay secret
No API response SHALL contain a password or password hash, and neither SHALL be written to a log. Passwords SHALL be stored only as salted hashes.

#### Scenario: Reading users
- **WHEN** users are listed, read, created or updated
- **THEN** no response holds a password or hash

### Requirement: User endpoints
The system SHALL offer under `/api/users` listing, getting one user, creating (`201`), updating, deactivating and reactivating. A returned user SHALL carry id, username, first name, last name, email, active state, roles and a version string. An unknown id SHALL get `404`. There SHALL be no permanent removal.

#### Scenario: Create and read back
- **WHEN** an administrator creates a user and then gets it
- **THEN** the create responds `201` and the get returns the same values and roles

#### Scenario: Replacing roles
- **WHEN** an update holds a different set of roles
- **THEN** the user holds exactly those roles

#### Scenario: Unknown user
- **WHEN** an id that does not exist is read, updated, deactivated or reactivated
- **THEN** the response is `404`

### Requirement: User endpoints are for administrators
Every user endpoint, including those for photos, SHALL require a valid access token (`401` otherwise) of a user holding `ADMIN` (`403` otherwise), and SHALL then read and change nothing. The only exception SHALL be that a signed-in user can read their own photo.

#### Scenario: Signed-in user without the role
- **WHEN** a user without `ADMIN` lists, creates, updates or deactivates users
- **THEN** the response is `403` and nothing changes

### Requirement: Server-side user list
The list SHALL take the same parameters, limits, result shape and `400` answers as the role list. `sort` SHALL be `username` (default), `firstName`, `lastName`, `email` or `status`. Search SHALL match part of the username, first name, last name or email, ignoring letter case. Active and inactive users SHALL both be listed.

#### Scenario: Search by email
- **WHEN** `search` is part of one user's email address
- **THEN** that user is returned and users matching in no searched field are not

#### Scenario: One page
- **WHEN** 12 users exist and page 2 with page size 10 is asked for
- **THEN** `items` holds the last 2 by username and `totalCount` is 12

### Requirement: Stale user updates are refused
An update SHALL carry the version that was read; without it the response SHALL be `400`. When the user has changed since, the response SHALL be `409` with the title `This user was changed by someone else. Reload it and try again.` and nothing SHALL be overwritten.

#### Scenario: Changed in the meantime
- **WHEN** an update carries a version older than the stored user's
- **THEN** the response is `409` with that title and the stored values are kept

### Requirement: Deactivate and reactivate
Deactivating SHALL mark the user inactive and keep the record, roles, photo, username and email. Reactivating SHALL make the user active again with the same password. Both SHALL respond `204`, also when the user already is in that state.

#### Scenario: Deactivate then reactivate
- **WHEN** an administrator deactivates a user and later reactivates them
- **THEN** the user keeps their data and roles and can sign in again with the same password

### Requirement: Own account protection
A user MUST NOT be able to deactivate themselves or remove their own `ADMIN` role. Such a request SHALL get `409` with the title `You cannot deactivate your own account.` or `You cannot remove your own ADMIN role.` and change nothing.

#### Scenario: Deactivating oneself
- **WHEN** an administrator deactivates their own account
- **THEN** the response is `409` and they stay active

#### Scenario: Removing one's own role
- **WHEN** an administrator updates their own account without the `ADMIN` role
- **THEN** the response is `409` and no field or role changes

### Requirement: Existing users after migration
Migrating an existing database SHALL keep every user, active and with the same password, without a name or email. Such a user SHALL be able to sign in, and the names and email SHALL be required the next time the user is updated.

#### Scenario: Seeded admin after migration
- **WHEN** an existing database is migrated
- **THEN** `admin` is active and signs in with the same password

#### Scenario: Next save
- **WHEN** such a user is updated without a first name
- **THEN** the response is `400` with a message for that field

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
