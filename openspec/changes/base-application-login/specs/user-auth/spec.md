## ADDED Requirements

### Requirement: User authentication via login endpoint

This requirement MUST ensure that users can authenticate via a login endpoint validated against database records.

#### Scenario: User can login with valid credentials
- **GIVEN** a user exists in the database with username 'Admin' and password 'pass'
- **WHEN** the user submits the correct username and password to the login API endpoint
- **THEN** the API authenticates the user successfully

#### Scenario: User cannot login with invalid credentials
- **GIVEN** a user exists in the database with username 'Admin' and password 'pass'
- **WHEN** the user submits incorrect username or password to the login API endpoint
- **THEN** the API rejects the authentication attempt
