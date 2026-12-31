# service-configuration Specification

## Purpose

Defines where the API's secrets and environment settings come from, how startup behaves when they are missing or unfit, and what setup documentation is provided.

## Requirements

### Requirement: Secrets come from configuration

The system SHALL read the database connection string, the access token signing key and the non-Development admin password from configuration, such as environment variables or user secrets. No signing key, production password or connection string SHALL be committed to the repository, except the database installer's default connection string, which MUST NOT contain a user name or password.

#### Scenario: Repository content

- **WHEN** the committed files are inspected
- **THEN** they contain no signing key or production password, the only connection string in application settings is the installer's credential-free default, and the only credential is the Development default `admin` / `pass`

### Requirement: Signing key at startup

In Development the system SHALL start without a configured signing key by generating a temporary one. Outside Development it SHALL fail to start, with a clear message, when the key is missing. In every environment it SHALL fail to start, with a clear message, when a configured key is too short to sign securely.

#### Scenario: Development without a key

- **WHEN** the API starts in Development with no signing key configured
- **THEN** it starts, and login issues access tokens that protected endpoints accept

#### Scenario: Other environment without a key

- **WHEN** the API starts outside Development with no signing key configured
- **THEN** startup fails with a message naming the missing signing key setting

#### Scenario: Key too short

- **WHEN** the API starts with a configured signing key that is too short
- **THEN** startup fails with a message saying so, without printing the key

### Requirement: Documented setup

`Readme.md` SHALL state the prerequisites and give the commands to obtain a local SQL Server and to configure, migrate, run and test the API.

#### Scenario: Following the Readme

- **WHEN** a developer with the stated prerequisites follows the Readme
- **THEN** they can run the tests, migrate a local database, start the API and log in
