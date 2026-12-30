# user-authentication Specification

## Purpose

Clients can sign in with a username and password and distinguish login failures from access token failures on protected requests.

## Requirements

### Requirement: Anonymous login
The API SHALL accept anonymous `POST /api/auth/login` requests with JSON fields `username` and `password` and issue an access token and refresh token for valid credentials.

#### Scenario: Successful login without a bearer token
- **WHEN** a client posts `{"username":"admin","password":"pass"}` for the newly seeded Development account without an Authorization header
- **THEN** the API returns `200` with nonempty JSON strings `accessToken` and `refreshToken` and a positive integer `expiresIn` giving the access token lifetime in seconds
- **AND** `accessToken` is a signed JWT carrying the authenticated user's ID and username and expiring after that lifetime
- **AND** `refreshToken` is a fresh, opaque, cryptographically random value

### Requirement: Reject incomplete credentials
The login endpoint SHALL reject missing or empty credentials with `400 Bad Request` before attempting authentication.

#### Scenario: Required field absent or empty
- **WHEN** either `username` or `password` is omitted, null or an empty string, or both are missing
- **THEN** login returns `400` and issues no tokens

### Requirement: Indistinguishable credential failures
The login endpoint SHALL return `403 Forbidden`, never `401`, for an unknown username or an incorrect password, without revealing whether the username exists.

#### Scenario: Compare rejected logins
- **WHEN** one request supplies a known username with a wrong password and another supplies an unknown username with a nonempty password
- **THEN** both return `403` with identical ProblemDetails bodies titled `Invalid username or password.`
- **AND** neither request issues access or refresh tokens

### Requirement: Protect stored credentials
The API SHALL persist passwords only as salted hashes and each issued refresh token only as a hash linked to its user and expiry.

#### Scenario: Inspect stored data after login
- **WHEN** a seeded user successfully logs in
- **THEN** the database contains the salted password hash and a hash of the returned refresh token associated with that user's ID and a future expiry
- **AND** neither the plaintext password nor the plaintext refresh token is stored

### Requirement: Bearer authentication by default
API endpoints SHALL require a valid signed JWT bearer access token by default, with login explicitly anonymous. Protected endpoints SHALL return `401 Unauthorized` for missing or invalid access tokens.

#### Scenario: Valid access token
- **GIVEN** an endpoint with no explicit authentication settings and no additional access restrictions
- **WHEN** a client sends the unexpired access token from login as `Authorization: Bearer <accessToken>`
- **THEN** the request succeeds as the user identified by the token

#### Scenario: No access token
- **WHEN** a client calls a protected endpoint without a bearer token
- **THEN** the API returns `401`

#### Scenario: Expired access token
- **WHEN** a client calls a protected endpoint with an expired but otherwise valid access token
- **THEN** the API returns `401`

#### Scenario: Tampered access token
- **WHEN** a client calls a protected endpoint with an access token whose payload or signature has been altered so that signature verification fails
- **THEN** the API returns `401`
