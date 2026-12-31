---
okf_version: "0.2"
---

# Files

- [Back-end architecture](architecture.md) - Projects of the ClubAccounting .NET 11 solution, their dependency direction, the composition root and where new code belongs.
- [Login and access tokens](authentication.md) - How POST /api/auth/login works, what it returns, how access tokens are validated and how the JWT signing key is configured.
- [Persistence and admin seeding](persistence.md) - The SQL Server schema through EF Core, how migrations are applied by the database installer or EF Core tools, audit columns, and how the default admin account is seeded.
- [Quickstart](quickstart.md) - Entry point to the Club Accounting repository, covering what exists, how to build and run the API and web application, and where to read next.
- [Testing](testing.md) - How the back-end and web application tests run without SQL Server or a live API, the SQLite test host, and what remains unverified.
- [Web application](web-app.md) - The Angular app in frontend/, covering its structure, routes, app-wide look, login and dashboard screens, session lifecycle, route guards, HTTP interceptor and dev proxy.
