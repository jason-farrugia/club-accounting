# web-user-maintenance Specification

## Purpose

Defines the screens on which an administrator lists, creates, edits, deactivates and reactivates users, including their roles and photo.

## Requirements

### Requirement: Users list
`/users` SHALL show, as in the approved "Users" design, the title `Users`, a `New user` button, a `Search users` box and a grid of photo, username, first name, last name, email and status (an `Active` or `Inactive` badge). Empty values SHALL show a dash. All columns but the photo SHALL be sortable, by username ascending at first.

#### Scenario: Opening the list
- **WHEN** an administrator opens `/users` on a database with only the seeded `admin`
- **THEN** one row shows `admin`, dashes for names and email, and `Active`

### Requirement: Users list on phones
Below 600 pixels wide each user SHALL be a card, as in the "Phone - Users" design, with photo, username, full name, email and status badge, the same actions and a `Sort by` control. Nothing SHALL scroll sideways down to 360 pixels.

#### Scenario: Phone width
- **WHEN** the list is shown 360 pixels wide
- **THEN** users appear as cards that can be searched, sorted, edited, deleted and reactivated

### Requirement: User row actions
Each row SHALL offer edit, plus delete for an active user or reactivate for an inactive one, as icons with accessible names. The `admin` row and the signed-in user's own row SHALL have no delete action. Reactivate SHALL act without a confirmation and update the row. A refused action SHALL show the server's message above the list in a dismissible banner.

#### Scenario: Protected rows
- **WHEN** an administrator who is not `admin` views the list
- **THEN** neither the `admin` row nor their own offers delete

#### Scenario: Reactivate
- **WHEN** reactivate is pressed on an inactive user
- **THEN** the user is shown as `Active`

### Requirement: Delete deactivates after confirmation
Delete SHALL open a dialog titled `Delete user?` saying `<username> will be deactivated and can no longer sign in. The record is kept and the user can be reactivated later.` with `Cancel` and `Delete`. Only `Delete` SHALL deactivate.

#### Scenario: Confirmed
- **WHEN** an administrator confirms the dialog
- **THEN** the user stays in the list, shown as `Inactive` with a reactivate action

#### Scenario: Cancelled
- **WHEN** `Cancel` is pressed
- **THEN** nothing is requested

### Requirement: User form
`/users/new` (title `New user`) and `/users/<id>` (title `Edit user`) SHALL show, as in the approved "User form" designs, the photo, `Username`, `First name` and `Last name` side by side on wide screens, `Email address`, a masked `Password` and `Roles`. On edit the password SHALL start empty with the hint `Leave blank to keep the current password.`

#### Scenario: Create a user
- **WHEN** an administrator fills the new form correctly and presses `Save`
- **THEN** the list is shown with the new user

#### Scenario: Unknown user
- **WHEN** `/users/<id>` is opened for a user that does not exist
- **THEN** a message says the user was not found and the user can return to the list

#### Scenario: Phone width
- **WHEN** the form is shown 360 pixels wide, as in "Phone - User form"
- **THEN** it is one column with the photo first, scrolls vertically and has no sideways scrolling

### Requirement: User form messages
Each invalid field SHALL show its message, and nothing SHALL be sent while one is invalid: `<Field> is required.`, `Enter a valid email address.`, or `At least 8 characters with upper case, lower case, a digit and a symbol.` A duplicate refused by the server SHALL be shown at the username or email field, keeping the entered values.

#### Scenario: Invalid input
- **WHEN** the first name is empty, the email is `taylor@example` and the password has 5 characters
- **THEN** each field shows its message and nothing is sent

#### Scenario: Username taken
- **WHEN** a save is refused because the username exists
- **THEN** `A user with this username already exists.` is shown at the username

### Requirement: Role selection
`Roles` SHALL be a multi-select offering every existing role with its code and description, showing the chosen ones as chips that can be removed, as in the "User form - choose roles" design.

#### Scenario: Add and remove
- **WHEN** an administrator ticks one role, removes another's chip and saves
- **THEN** the user holds the new set of roles

### Requirement: Protected fields on the form
For `admin` the username SHALL be read-only with the hint `The username of the admin account cannot be changed.`, and `ADMIN` SHALL not be removable, with the hint `The admin account always has the ADMIN role.` On the signed-in user's own account `ADMIN` SHALL not be removable either, also after they rename themselves.

#### Scenario: Editing admin
- **WHEN** the `admin` account is edited
- **THEN** the username cannot be changed and `ADMIN` cannot be removed by its chip or the list

#### Scenario: Editing oneself
- **WHEN** another administrator edits their own account
- **THEN** `ADMIN` cannot be removed

### Requirement: Photo on the form
The form SHALL show a preview with `Choose photo` and, when there is a photo to remove, `Remove photo`, and the hint `JPEG or PNG, at most 2 MB.` Choosing or removing SHALL change only the preview. `Save` SHALL store the fields and the photo change; `Cancel` SHALL discard both.

#### Scenario: Cancel
- **WHEN** a photo is chosen or removed and `Cancel` is pressed
- **THEN** the stored photo is unchanged

#### Scenario: Wrong file
- **WHEN** a chosen file is not a JPEG or PNG or is larger than 2 MB
- **THEN** `Choose a JPEG or PNG image of at most 2 MB.` is shown at the photo and the preview is unchanged

### Requirement: Failed photo step
When the fields are saved but storing or removing the photo fails, the form SHALL stay open on the now existing user with a message at the photo and keep the photo change, so that saving again retries it without creating a second user or being refused as stale.

#### Scenario: Upload fails for a new user
- **WHEN** a new user is created and the photo upload fails, and `Save` is pressed again
- **THEN** there is one user and the photo is uploaded

### Requirement: Photo placeholder
Wherever a user's photo is shown (list, form and top bar), a user without one, or whose photo cannot be loaded, SHALL be shown with a person icon. Initials SHALL NOT be used.

#### Scenario: No photo
- **WHEN** a user without a photo is shown
- **THEN** the person icon appears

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
