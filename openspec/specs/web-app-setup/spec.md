# web-app-setup Specification

## Purpose

Defines how a developer installs, runs, tests and builds the web application, and how it reaches the local API during development.

## Requirements

### Requirement: Reproducible install, build and tests
The web application in `frontend/` SHALL install its dependencies from a committed lock file, produce a production build and run its unit tests headless without a running API. Installed packages and build output SHALL be ignored by version control.

#### Scenario: Clean checkout
- **WHEN** a developer installs, builds and tests a clean checkout with no API running
- **THEN** all three succeed and leave no untracked packages or build output to commit

### Requirement: Local development against the API
When started in development, the web application SHALL forward its `/api` requests to the local API, so that no cross-origin setting in the API is needed.

#### Scenario: Signing in locally
- **WHEN** the API runs in Development and the web application is started as `Readme.md` describes
- **THEN** signing in with `admin` / `pass` succeeds

### Requirement: Documented web application setup
`Readme.md` SHALL state the Node.js prerequisite and give the commands to install, run together with the API, test and build the web application.

#### Scenario: Following the Readme
- **WHEN** a developer with the stated prerequisites follows the Readme
- **THEN** they can install, test, build and run the web application and sign in
