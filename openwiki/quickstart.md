---
type: overview
title: Quickstart
description: Entry point to the Club Accounting repository, covering what exists, how to build and run the API and web application, and where to read next.
tags: [quickstart, overview]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T17:48:42.725Z
sources:
  - id: openwiki-source-f74a41dac35965d52eba820d
    resource: repo://backend/ClubAccounting.slnx
  - id: openwiki-source-0072a37cd18715379956d10b
    resource: repo://backend/global.json
  - id: openwiki-source-a1ca6013fb07c90bca95dc3a
    resource: repo://backend/src/ClubAccounting.Api/Properties/launchSettings.json
  - id: openwiki-source-fd1519e71675c22f79e6bb20
    resource: repo://backend/src/ClubAccounting.DbInstaller/appsettings.json
  - id: openwiki-source-25ce0a71b5694e3176f5061c
    resource: repo://frontend/src/app/app.routes.ts
  - id: openwiki-source-b5d5ef88bfe4705b37d3cce5
    resource: repo://frontend/src/app/core/auth/department-guard.ts
  - id: openwiki-source-75bb66ad241bd23ef980bbba
    resource: repo://Readme.md
generated: { by: "copilot", at: "2026-12-31T17:48:42.725Z" }
---

# Quickstart

Club Accounting is intended to track members, fees, income, expenses and reports for clubs. Today it has a back-end API in `backend/`, offering login with a seeded admin account, a console [database installer](persistence.md#database-installer), and an Angular web application in `frontend/` that signs that admin in, shows a greeting and lets an administrator maintain [roles](web-app.md#role-screens), [users](web-app.md#user-screens) (including their roles, departments, profile photo and deactivation) and [accounting departments](web-app.md#department-screens). Maintenance is for users with the `ADMIN` role; a user with the `DEPTACC` (Department Accountant) role sees their assigned departments read-only. Department maintenance is the first accounting feature; accounts, account types, bank accounts, members, fees and reports are not built.

## Back end

You need .NET SDK 11.0.101 or later 11.0.x. From `backend/`:

    dotnet tool restore
    dotnet build
    dotnet test

Running the API also needs SQL Server and a migrated database; its connection string [defaults to local SQL Server](persistence.md). The simple way to prepare the database is the installer, which creates and migrates it:

    dotnet run --project src/ClubAccounting.DbInstaller

Run it again before starting a new API version on an existing database: the API fails to start without the current schema. By default it targets `localhost` with Windows authentication; with Docker, Linux or LocalDB, override the connection string first ([details](persistence.md#database-installer)). `Readme.md` has the exact commands. Then:

    dotnet run --project src/ClubAccounting.Api

In Development it listens on `http://localhost:5171` and seeds `admin` / `pass` with the `ADMIN` role.

## Web application

You need Node.js `^22.22.3 || ^24.15.0 || >=26.0.0` with npm. From `frontend/`:

    npm ci
    npm start
    npm test -- --watch=false
    npm run build

`npm start` serves `http://localhost:4200` and forwards `/api` to the API, which must be running to sign in.

## Where to read next

- [Web application](web-app.md): screens, layout, session handling, adding a screen.
- [Back-end architecture](architecture.md): projects, dependency rules, adding a feature.
- [Login, access tokens and role policies](authentication.md): the login contract and endpoint protection.
- [Persistence, departments, roles and seeding](persistence.md): schema, migrations, seeded roles and account.
- [Testing](testing.md): test host and gaps.

Specifications of current behaviour are in `openspec/specs/`.
