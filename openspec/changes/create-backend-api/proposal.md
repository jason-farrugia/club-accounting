# Proposal

## Why

The system currently lacks an API and secure authentication, which are required for backend integration and user access control. Introducing these capabilities enables a secure admin login and future extensibility for additional users and endpoints.

## What Changes

- Add a .NET backend API.
- Integrate with a SQL Server database.
- Implement user authentication, initially seeding an `admin` user with password `pass`.
- Provide a login method to validate credentials.
- Return an access token upon successful login.

## Capabilities

### New Capabilities
- user-auth: Authentication for users via an API, including login and token issuance.

### Modified Capabilities
- 

## Impact

- Backend .NET API
- SQL Server backend database
- Authentication endpoints
- Future API integrations
