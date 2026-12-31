# Spec Delta

## ADDED Requirements

### Requirement: Inactive users cannot sign in
Login for a deactivated user SHALL be answered exactly as for a wrong password, with the same `403` body and no tokens, and with comparable password verification work.

#### Scenario: Correct password of an inactive user
- **WHEN** a deactivated user posts the correct password
- **THEN** the response is `403` with the same body as for a wrong password

### Requirement: Tokens of inactive users are rejected
The system SHALL check on each request that the token's user is active. A protected endpoint called with the access token of a user who is inactive SHALL respond `401`, although the token has not expired.

#### Scenario: Deactivated while signed in
- **WHEN** a user is deactivated and then calls a protected endpoint with their token
- **THEN** the response is `401`
