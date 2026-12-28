# Design

## Context

See proposal.md for motivation. The project currently does not include a .NET API or SQL Server integration. This change introduces a new backend API, sets up standard solution scaffolding per the dotnet-new-solution skill, and integrates with SQL Server using seeded data.

## Goals / Non-Goals

**Goals:**
- Add a .NET API solution using latest LTS or stable SDK (11.0.101 preferred if not prerelease, else 10.0.116)
- Integrate SQL Server for user authentication
- Provide login endpoint for admin user that returns an access token on success

**Non-Goals:**
- No user registration or management beyond initial admin seeding
- No non-API (UI) surface—API only

## Decisions
- Structure: Solution will use recommended folder layout (src/, tests/) and central package management
- .NET SDK 11.0.101 is preferred (stable), fallback 10.0.116 if required
- SQL Server set up with user 'admin', password 'pass', seeded at migration
- Authentication: Implement JWT bearer tokens, with credentials checked via DB lookup
- Sensitive values (such as connection string) in config, not committed
- Use Entity Framework Core for DB access and migrations

## Risks / Trade-offs
- [Risk] DB or migration failure → Mitigation: Local dev uses SQL Server Express/localdb; provide robust migration/test scripts.
- [Risk] Weak seeded admin credentials → Mitigation: For demo only, docs to prompt immediate password update in production.

## Migration Plan
- Add solution structure and configs
- Scaffold API and DbContext, run first migration to seed admin
- Test locally, validate login endpoint end-to-end
- Deployment scripts for DB creation and seeding

