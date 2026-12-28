# Tasks

## 1. Solution and Project Setup

- [ ] 1.1 Scaffold new .NET solution in standard layout. Verify solution can be loaded and built.
- [ ] 1.2 Add API project/cards to solution. Verify dotnet new and solution add commands succeed.

## 2. SQL Server Integration

- [ ] 2.1 Define EF Core DbContext and User entity. Verify model builds.
- [ ] 2.2 Set up migrations to create database and seed admin user ('admin'/'pass'). Verify DB and user creation by querying.

## 3. Authentication Endpoint

- [ ] 3.1 Implement /login endpoint accepting username/password, checking DB, issuing access token on success. Verify endpoint returns token with correct credentials.
- [ ] 3.2 Handle and test invalid login attempts; verify authentication failure returns no token.

## 4. End-to-End and Integration Tests

- [ ] 4.1 Add and run integration tests for successful and failed admin logins.

## Workflow follow-up
- Archive change after verification.
- Document required production password update for seeded admin.
