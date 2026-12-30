# Proposal

## Why

Club Accounting has no backend or accounts. The upcoming Angular client needs a way to sign in and distinguish rejected credentials from an invalid access token before accounting features are added.

## What Changes

- Introduce a C# .NET 11 Web API with a repeatable local setup and automated tests that need neither SQL Server nor Docker.
- Provide a committed initial EF Core migration for SQL Server and persist only salted password hashes and hashed refresh tokens.
- Seed `admin` once, using `pass` in Development and requiring explicit password configuration for creation elsewhere.
- Accept anonymous `POST /api/auth/login` requests. Return a signed access token and opaque refresh token on success, `400` for incomplete credentials and a uniform `403` for invalid credentials.
- Protect endpoints by default and reserve `401` for missing or invalid bearer tokens.

## Capabilities

### New Capabilities

- `backend-setup`: Reproducible builds, database preparation, runtime configuration and initial administrator provisioning.
- `user-authentication`: Login outcomes, token issuance and storage, and authenticated access to protected endpoints.

### Modified Capabilities

None.

## Impact

The backend occupies one solution under `backend/`, leaving room for the frontend. Project boundaries are part of the request: `src/ClubAccounting.Api` owns HTTP and composition, `Application` owns login and its interfaces, `Domain` owns framework-independent entities, and `Infrastructure` provides persistence and authentication implementations. Each source project uses the `ClubAccounting.` prefix. Dependencies point inward: Domain references nothing, Application references Domain, Infrastructure references both, and Api wires them together. Keep one responsibility per file, separate tests under `backend/tests/`, and add .NET ignore rules.

`Readme.md` will document the SDK, local SQL Server and configuration workflow. Assume operators apply the migration before startup; startup seeds the migrated database. A test-only protected endpoint suffices to demonstrate bearer validation.

No UI, accounting features, registration, user management, password changes, roles, refresh exchange, logout or revocation are included.
