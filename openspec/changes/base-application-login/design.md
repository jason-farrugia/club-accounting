# Design

## Context

The project is a new basic .NET API with a SQL database backend. It will implement user authentication where users are validated against a "users" table.

## Goals / Non-Goals

**Goals:**
- Implement a login API endpoint that authenticates users with username and password.
- Validate credentials securely against the SQL database.
- Seed a default user 'Admin' with password 'pass' into the database.

**Non-Goals:**
- No advanced security mechanisms such as OAuth or JWT tokens in this initial version.
- No user registration or management endpoints.

## Decisions

- Use ASP.NET Core Web API for the API implementation.
- Use Entity Framework Core or any lightweight ORM for database interaction, based on project standards.
- Store passwords in plaintext in the database initially for simplicity, as per spec, to be enhanced later.
- Seed default user in database migrations or startup initialization.
- API login endpoint accepts JSON with username and password, returns success or failure.

## Risks / Trade-offs

- [Security] Storing passwords in plaintext is insecure 12 Intentional trade-off for MVP, to be changed later.
- [Simplicity] Minimal authentication flow without tokens or session management 12 Limits production readiness.

## Migration Plan

- Deploy API and database with initial user seeding.
- Monitor login attempts to validate functionality.
- Rollback by restoring prior database state if deployment fails.
