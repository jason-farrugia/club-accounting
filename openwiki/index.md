---
okf_version: "0.2"
---

# Files

- [Back-end architecture](architecture.md) - Projects of the ClubAccounting .NET 11 solution, their dependency direction, the role, user and department features, the composition root and where new code belongs.
- [Login, access tokens and role policies](authentication.md) - How POST /api/auth/login and GET /api/auth/me work, how access tokens are validated, how inactive users are refused, the Administrator and Department Accountant policies, department scoping, when 401 or 403 is returned, and how the JWT signing key is configured.
- [Persistence, departments, roles and seeding](persistence.md) - The SQL Server schema through EF Core, how migrations are applied by the database installer or EF Core tools, audit columns, the user, photo, role and department tables, user deactivation, and how the ADMIN and DEPTACC roles and default admin account are seeded.
- [Quickstart](quickstart.md) - Entry point to the Club Accounting repository, covering what exists, how to build and run the API and web application, and where to read next.
- [Testing](testing.md) - How the back-end and web application tests run without SQL Server or a live API, the SQLite test host, and what remains unverified.
- [Web application](web-app.md) - The Angular app in frontend/, covering its structure, routes, signed-in layout with side menu, top bar photo, phone layout, role, user and department screens, the menu per role, reusable list and form, app-wide look, session lifecycle, guards, interceptors and dev proxy.
