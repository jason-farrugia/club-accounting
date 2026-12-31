# role-access Specification

## Purpose

Defines which signed-in users may use administrative endpoints and how the signed-in user's roles are reported to clients.

## Requirements

### Requirement: Role endpoints are for administrators
Every role endpoint SHALL require a valid access token of a user who holds the `ADMIN` role. A missing, expired or tampered token SHALL get `401`; a valid token of a user without the role SHALL get `403`, and nothing SHALL be read or changed.

#### Scenario: Administrator
- **WHEN** a user holding `ADMIN` calls a role endpoint
- **THEN** the request is carried out

#### Scenario: Signed-in user without the role
- **WHEN** a user without `ADMIN` calls any role endpoint
- **THEN** the response is `403`

#### Scenario: No valid token
- **WHEN** a role endpoint is called without a valid access token
- **THEN** the response is `401`

### Requirement: Roles are checked on each request
The system SHALL decide from the user's currently stored roles on every request, so a change takes effect without a new sign-in.

#### Scenario: Role removed while signed in
- **WHEN** a user's `ADMIN` role is removed and the user calls a role endpoint with the same token
- **THEN** the response is `403`

### Requirement: Signed-in user information
`GET /api/auth/me` SHALL return the `username` and the role codes (`roles`) of the user the access token belongs to, and `401` without a valid token or when that user no longer exists. It SHALL NOT require any role. The login response SHALL NOT change.

#### Scenario: Administrator asks
- **WHEN** `admin` calls the endpoint
- **THEN** it returns `admin` and roles containing `ADMIN`

#### Scenario: User without roles
- **WHEN** a user with no role calls the endpoint
- **THEN** it returns the username and an empty role list
