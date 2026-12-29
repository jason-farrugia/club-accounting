# Spec Delta

## Purpose

Lets a caller sign in to the club accounting API with a username and password and receive an access token, starting from a seeded administrator account.

## ADDED Requirements

### Requirement: Seeded administrator can sign in
The system SHALL provide a seeded administrator account with username `admin` and password `pass` that can sign in and receive an access token.

#### Scenario: Administrator signs in with the seeded credentials
- **WHEN** a caller submits username `admin` and password `pass` to login
- **THEN** the system accepts the credentials and returns an access token

### Requirement: Login returns an access token only for valid credentials
The system SHALL return an access token only when the submitted username and password match a known account.

#### Scenario: Unknown username is rejected
- **WHEN** a caller submits a username that does not match any account
- **THEN** the system rejects the login and does not return an access token

#### Scenario: Wrong password is rejected
- **WHEN** a caller submits a known username with a password that does not match
- **THEN** the system rejects the login and does not return an access token

#### Scenario: Failed login does not reveal which field was wrong
- **WHEN** a caller submits a username or password that does not match
- **THEN** the system rejects the login without indicating whether the username or the password was incorrect

### Requirement: Missing credentials are rejected
The system SHALL reject a login attempt that omits the username or the password, and SHALL NOT return an access token.

#### Scenario: Username is missing
- **WHEN** a caller submits a login without a username
- **THEN** the system rejects the login and does not return an access token

#### Scenario: Password is missing
- **WHEN** a caller submits a login without a password
- **THEN** the system rejects the login and does not return an access token

### Requirement: API data is stored in SQL Server
The system SHALL store its data in a SQL Server database that the API can reach using a SQL login named `admin` with password `pass`.

#### Scenario: API can reach the database as the seeded login
- **WHEN** the API starts against a prepared local environment
- **THEN** it can connect to the SQL Server database using the login `admin` and password `pass`
