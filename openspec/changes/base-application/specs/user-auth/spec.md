# Spec Delta

## Purpose

Defines user authentication via API against SQL database user records.

## ADDED Requirements

### Requirement: Login authenticates valid users
The API SHALL provide a login method that authenticates users against a SQL database users table.

#### Scenario: Successful login
- **WHEN** a request is made with valid user credentials matching a user in the database
- **THEN** the user is authenticated and granted access

#### Scenario: Failed login
- **WHEN** a request is made with invalid credentials
- **THEN** authentication fails and access is denied

### Requirement: Default Admin user availability
The system SHALL provide a default user with username 'Admin' and password 'pass' available for initial login.

#### Scenario: Admin user exists
- **WHEN** the system starts
- **THEN** there is a user with username 'Admin' and password 'pass' in the database

