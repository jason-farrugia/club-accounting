# Design for base-application Change

## Overview
Create a basic .NET API with a single login method. This login method authenticates users against a SQL database users table.

## Architecture
- API Layer: .NET Web API exposing a login endpoint.
- Data Layer: Connects to an SQL database, targeting a `Users` table.

## Authentication
- Implement a login method that accepts username and password.
- Validate credentials against the `Users` table.
- For initial setup, seed the database with a default user: username `Admin` and password `pass`.

## Assumptions
- The API is stateless.
- Passwords are stored as plaintext for this initial setup; secure storage (hashing) is left for future changes.
- Database connection is configured in appsettings or environment.

## Security
- Basic authentication only for initial delivery.
- No session or token handling included yet.

## Testing
- Unit tests for login logic.
- Integration tests for the API endpoint.

## Tools and Frameworks
- .NET 6 or later Web API template.
- Entity Framework Core or ADO.NET for database access.

## Open Questions
- Should password hashing be included now or delayed to a later change?
- What database provider (SQL Server, SQLite, etc.) is preferred for implementation?