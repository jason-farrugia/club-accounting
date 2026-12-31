# Spec Delta

## MODIFIED Requirements

### Requirement: Secrets come from configuration

The system SHALL read the database connection string, the access token signing key and the non-Development admin password from configuration, such as environment variables or user secrets. No signing key, production password or connection string SHALL be committed to the repository, except the database installer's default connection string, which MUST NOT contain a user name or password.

#### Scenario: Repository content

- **WHEN** the committed files are inspected
- **THEN** they contain no signing key or production password, the only connection string in application settings is the installer's credential-free default, and the only credential is the Development default `admin` / `pass`
