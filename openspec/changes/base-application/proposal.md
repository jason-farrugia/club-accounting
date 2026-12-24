# Proposal

## Why

A basic API is needed to authenticate users against a SQL database to ensure secure access.

## What Changes

- Add a login API method.
- Connect the API to an SQL database.
- Implement user authentication validating against a users table.
- Provide a default 'Admin' user with password 'pass' for initial login.

## Capabilities

### New Capabilities
- `user-auth`: Covers user authentication via API against SQL database user records.

### Modified Capabilities


## Impact

- Adds new API endpoint for login.
- Introduces database dependency for user management.
- Changes authentication logic within the API.
