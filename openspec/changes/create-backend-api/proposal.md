# Proposal

## Why

Today, the project lacks a backend API for user authentication and administration.
To enable secure access and management by administrators, we need a .NET API with authentication and a default admin login, with modern token-based session handling.

## What Changes

- Introduce a .NET backend API project.
- Add an SQL Server database (with user 'admin', password 'pass').
- Add authentication endpoints (login).
- Generate access token upon successful login for admin.

## Capabilities

### New Capabilities
- user-auth: Implements authentication (login endpoint), credential validation, and access token issuance.

### Modified Capabilities
- none

## Impact

- Adds a new API component (backend service), authentication flows, and database setup.
- Affects startup, auth, and API usage patterns.