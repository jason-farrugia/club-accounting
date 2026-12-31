---
type: overview
title: Quickstart
description: Entry point to the Club Accounting repository, covering what exists, how to build and run the API, and where to read next.
tags: [quickstart, overview]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T10:26:33.099Z
sources:
  - id: openwiki-source-f74a41dac35965d52eba820d
    resource: repo://backend/ClubAccounting.slnx
  - id: openwiki-source-0072a37cd18715379956d10b
    resource: repo://backend/global.json
  - id: openwiki-source-a1ca6013fb07c90bca95dc3a
    resource: repo://backend/src/ClubAccounting.Api/Properties/launchSettings.json
  - id: openwiki-source-fd1519e71675c22f79e6bb20
    resource: repo://backend/src/ClubAccounting.DbInstaller/appsettings.json
  - id: openwiki-source-75bb66ad241bd23ef980bbba
    resource: repo://Readme.md
generated: { by: "copilot", at: "2026-12-31T10:26:33.099Z" }
---

# Quickstart

Club Accounting is intended to track members, fees, income, expenses and reports for clubs. Today only the back-end API in `backend/` exists, offering login with a seeded admin account, plus a console [database installer](persistence.md#database-installer); the accounting features and the user interface are not built.

## Build, test, run

You need .NET SDK 11.0.101 or later 11.0.x. From `backend/`:

    dotnet tool restore
    dotnet build
    dotnet test

Running the API also needs SQL Server, a configured connection string and a migrated database. The simple way to prepare the database is the installer, which creates and migrates it:

    dotnet run --project src/ClubAccounting.DbInstaller

By default it targets `localhost` with Windows authentication; with Docker, Linux or LocalDB, override the connection string first ([details](persistence.md#database-installer)). `Readme.md` has the exact commands. Then:

    dotnet run --project src/ClubAccounting.Api

In Development it listens on `http://localhost:5171` and seeds `admin` / `pass`.

## Where to read next

- [Back-end architecture](architecture.md): projects, dependency rules, adding a feature.
- [Login and access tokens](authentication.md): the login contract and endpoint protection.
- [Persistence and admin seeding](persistence.md): schema, migrations, admin account.
- [Testing](testing.md): test host and gaps.

Specifications of current behaviour are in `openspec/specs/`.
