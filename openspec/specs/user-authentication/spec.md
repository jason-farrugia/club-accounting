# user-authentication Specification

## Purpose

Defines how users log in with a username and password, which tokens they receive, how credentials are stored, and how access tokens protect the API's endpoints.

## Requirements

### Requirement: Login with username and password

The system SHALL accept `POST /api/auth/login` without an access token, with a JSON body containing `username` and `password`. For valid credentials it SHALL respond `200` with `accessToken`, `refreshToken` and `expiresIn`, where `expiresIn` is the access token lifetime in seconds. Usernames SHALL be matched ignoring letter case; passwords SHALL be case-sensitive.

#### Scenario: Valid credentials

- **WHEN** a client posts the correct username and password of an existing user
- **THEN** the response is `200` with a non-empty `accessToken`, a non-empty `refreshToken` and a positive `expiresIn`

#### Scenario: Username in different letter case

- **WHEN** a client posts `Admin` with the correct password of the user `admin`
- **THEN** the response is `200`

#### Scenario: Stale token sent with login

- **WHEN** a client posts valid credentials with an expired or tampered access token in the request
- **THEN** the token is ignored and the response is `200`

### Requirement: Rejected credentials do not reveal usernames

For an unknown username or a wrong password the system SHALL respond `403` with a ProblemDetails body titled `Invalid username or password.` and no tokens. The body SHALL be identical in both cases, with no values that vary per request. The system SHALL do comparable password verification work in both cases, so that response time does not plainly reveal whether a username exists. The login endpoint SHALL never respond `401`.

#### Scenario: Wrong password

- **WHEN** a client posts an existing username with a wrong password
- **THEN** the response is `403` with the title `Invalid username or password.` and no tokens

#### Scenario: Unknown username

- **WHEN** a client posts a username that does not exist
- **THEN** the response is `403` with the same body as for a wrong password

### Requirement: Login input validation

The system SHALL respond `400`, and issue no tokens, when the username or password is missing, empty or only whitespace, or when the body is not valid JSON.

#### Scenario: Missing field

- **WHEN** a client posts a body without `username` or without `password`
- **THEN** the response is `400`

#### Scenario: Empty field

- **WHEN** a client posts an empty `username` or `password`
- **THEN** the response is `400`

### Requirement: Token contents

The access token SHALL be a signed JWT that carries the user id and username and expires after the configured lifetime (default 15 minutes). The refresh token SHALL be an opaque, cryptographically random value that expires after its configured lifetime (default 7 days). Each successful login SHALL issue a new refresh token.

#### Scenario: Access token identifies the user

- **WHEN** a user logs in
- **THEN** the access token contains that user's id and username and an expiry matching `expiresIn`

#### Scenario: Repeated logins

- **WHEN** the same user logs in twice
- **THEN** the two refresh tokens differ

### Requirement: Credentials are stored only as hashes

The system SHALL store each user with an id, a unique username, a salted password hash and a creation timestamp. It SHALL store each issued refresh token only as a hash, linked to its user, with an expiry. It MUST NOT store a plain password or a plain refresh token.

#### Scenario: Stored data after login

- **WHEN** a user has logged in
- **THEN** the database contains neither the plain password nor the plain refresh token, and holds a refresh token record for that user with an expiry

#### Scenario: Duplicate username

- **WHEN** a second user with an existing username, in any letter case, is stored
- **THEN** the database rejects it

### Requirement: Endpoints require a valid access token by default

Every endpoint SHALL require a valid access token unless it is explicitly marked anonymous; login is the only such exception in this change. A request to a protected endpoint with a missing, expired or tampered token SHALL get `401`. An expired token SHALL be rejected as soon as its expiry has passed.

#### Scenario: No token

- **WHEN** a protected endpoint is called without a token
- **THEN** the response is `401`

#### Scenario: Expired token

- **WHEN** a protected endpoint is called with an expired token
- **THEN** the response is `401`

#### Scenario: Tampered token

- **WHEN** a protected endpoint is called with a token whose content or signature was altered, or that was signed with another key
- **THEN** the response is `401`

#### Scenario: Token from login

- **WHEN** a protected endpoint is called with the access token returned by login
- **THEN** the request succeeds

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
