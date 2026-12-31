# web-login Specification

## Purpose

Lets a user sign in to the web application with a username and password, and tells them clearly why a sign-in did not succeed.

## Requirements

### Requirement: Login screen
The web application SHALL show at `/login` a centred card with the content and layout of the approved "Login" design and the appearance defined by `web-look`: the title `Club Accounting`, the line `Sign in to continue`, a Username field, a masked Password field and a `Sign in` button. The fields SHALL start empty.

#### Scenario: Opening the login screen
- **WHEN** a signed-out user opens `/login`
- **THEN** the card is shown in the shared look, with both fields empty, the password masked when typed and no message

### Requirement: Successful sign-in
Submitting a username and password, by the button or by pressing Enter, SHALL send them to `POST /api/auth/login`. On success the application SHALL start a session and go to `/dashboard`.

#### Scenario: Valid credentials
- **WHEN** a user enters `admin` / `pass` against the Development API and presses `Sign in`
- **THEN** the application shows `/dashboard`

#### Scenario: Enter submits
- **WHEN** a user presses Enter in a filled login form
- **THEN** the sign-in is submitted as if the button had been pressed

### Requirement: Required fields
When the username or password is empty or only whitespace, the application SHALL show `Username is required.` or `Password is required.` for that field and MUST NOT send a request.

#### Scenario: Both fields empty
- **WHEN** a user submits the form with both fields empty
- **THEN** both required-field messages are shown and no request is sent

#### Scenario: One field only whitespace
- **WHEN** a user submits a username and a password of only spaces
- **THEN** `Password is required.` is shown and no request is sent

### Requirement: One sign-in at a time
While a login request is running, the `Sign in` button SHALL be disabled and no further login request SHALL be sent. When a request fails, the button SHALL be enabled again.

#### Scenario: Request in progress
- **WHEN** a login request has been sent and not yet answered
- **THEN** the button is disabled, and pressing Enter sends nothing

#### Scenario: Request failed
- **WHEN** a login request fails
- **THEN** the button is enabled again

### Requirement: Rejected credentials
On a `403` response the application SHALL show `Invalid username or password.` above the button in the error colour, placed as in the approved "Login - wrong credentials" design, stay on `/login` and store no session.

#### Scenario: Wrong password or unknown username
- **WHEN** a user submits a wrong password or an unknown username
- **THEN** the message is shown above the button, the user stays on `/login` and nothing is stored

### Requirement: Other sign-in failures
On any other login failure the application SHALL show `Sign in failed. Please try again.` in the same place, stay on `/login` and store no session. A new submission SHALL remove the previous message.

#### Scenario: API unreachable
- **WHEN** a user signs in while the API is stopped
- **THEN** `Sign in failed. Please try again.` is shown

#### Scenario: Error status
- **WHEN** the login response is `400` or a `5xx`
- **THEN** `Sign in failed. Please try again.` is shown

#### Scenario: Retrying
- **WHEN** a user submits again while a failure message is shown
- **THEN** the old message is removed
