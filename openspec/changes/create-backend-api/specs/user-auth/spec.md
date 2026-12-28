# Spec Delta

## Purpose

Enables secure authentication for users via an API, supporting login with username and password and retrieving an access token upon success. Initial implementation supports an admin user in SQL Server but is extensible for additional users in the future.

## ADDED Requirements

### Requirement: User login via API
The system SHALL provide an endpoint that accepts a username and password, validates them against the SQL Server database, and issues an access token upon successful authentication.

#### Scenario: Successful admin login
- **WHEN** the admin user submits correct username and password to the login endpoint
- **THEN** the system returns an access token

#### Scenario: Invalid credentials
- **WHEN** a user submits an incorrect username or password
- **THEN** the system responds with an authentication failure and does NOT return an access token
