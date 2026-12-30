---
type: guide
title: Run and test the backend
description: Build the .NET 11 solution without external services, then configure SQL Server and verify a first Development login.
tags: [backend, setup, testing, sql-server]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-30T14:16:43.064Z
sources:
  - id: openwiki-source-0072a37cd18715379956d10b
    resource: repo://backend/global.json
  - id: openwiki-source-b3af627601274bb5fe76530c
    resource: repo://backend/src/ClubAccounting.Api/Authentication/SigningConfiguration.cs
  - id: openwiki-source-2425da598318df9c54f10349
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Seeding/AdminSeeder.cs
  - id: openwiki-source-69d3697e692f4a880f9a6118
    resource: repo://backend/tests/ClubAccounting.Api.Tests/ApiFactory.cs
  - id: openwiki-source-d5f11befd6097fc85871b15f
    resource: repo://backend/tests/ClubAccounting.Api.Tests/CallerController.cs
  - id: openwiki-source-e076125075a0b23e05990549
    resource: repo://backend/tests/ClubAccounting.Api.Tests/TestDatabase.cs
  - id: openwiki-source-75bb66ad241bd23ef980bbba
    resource: repo://Readme.md
generated: { by: "copilot", at: "2026-12-30T14:16:43.064Z" }
---
# Run and test the backend

## Build without SQL Server

Use a stable .NET 11 SDK (11.0.101 or a newer 11.0 feature band). Start at the repository root:

```bash
cd backend
dotnet restore
dotnet build
dotnet test
```

No Docker or deployment secrets are needed. The API test host substitutes in-memory SQLite, creates the schema from the EF model and adds a test-only protected controller. These tests do not apply the SQL Server migration.

## Start a local instance

Use an isolated SQL Server database. The [SQL Server setup guide](../Readme.md#prepare-sql-server) includes a local Docker option. Wait for readiness and use an account with schema permissions. From `backend/` in Bash:

```bash
dotnet tool restore
export ASPNETCORE_ENVIRONMENT=Development
read -rs -p 'Database connection string: ' ConnectionStrings__ClubAccounting; echo
export ConnectionStrings__ClubAccounting
dotnet ef database update --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api
dotnet run --project src/ClubAccounting.Api --urls http://127.0.0.1:5080
```

Migration comes first because [admin seeding](architecture.md) reads the user table on startup. From another terminal:

```bash
curl -i http://127.0.0.1:5080/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"username":"admin","password":"pass"}'
```

Expect [HTTP 200 and a token pair](authentication.md). Keep tokens private. To verify SQL Server behavior, confirm the configured database receives the refresh hash and restart against that same database. Check that one admin remains with unchanged ID and password hash. On a disposable database also check that duplicate usernames and orphan refresh rows are rejected.

## Configure other environments

Supply `ConnectionStrings__ClubAccounting` and `Jwt__SigningKey` through external configuration. Use HTTPS and a stable signing key shared across instances. The key must encode at least 32 random bytes as Base64. Missing keys fail startup outside Development; Development generates a temporary key when omitted, so restarting invalidates access tokens.

Set `Admin__Password` before first startup if an admin is needed outside Development. Otherwise creation is skipped with a warning. This setting never changes an existing password.
