# Spec Delta

## MODIFIED Requirements

### Requirement: Login screen
The web application SHALL show at `/login` a centred card with the content and layout of the approved "Login" design and the appearance defined by `web-look`: the title `Club Accounting`, the line `Sign in to continue`, a Username field, a masked Password field and a `Sign in` button. The fields SHALL start empty.

#### Scenario: Opening the login screen
- **WHEN** a signed-out user opens `/login`
- **THEN** the card is shown in the shared look, with both fields empty, the password masked when typed and no message

### Requirement: Rejected credentials
On a `403` response the application SHALL show `Invalid username or password.` above the button in the error colour, placed as in the approved "Login - wrong credentials" design, stay on `/login` and store no session.

#### Scenario: Wrong password or unknown username
- **WHEN** a user submits a wrong password or an unknown username
- **THEN** the message is shown above the button, the user stays on `/login` and nothing is stored
