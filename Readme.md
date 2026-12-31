# Club Accounting

A simple accounting tool for clubs and societies: track members, fees, income and expenses, and produce reports for the committee.

## Features

- Member list with membership fees and payment status
- Income and expense records with categories
- Balance and cash-flow overview
- Yearly reports for the annual general meeting

## Getting started

The back-end API is in `backend/` and the web application (Angular) in `frontend/`. So far the web application signs the admin in, shows a greeting and lets an administrator maintain roles.

### Prerequisites

- .NET SDK 11.0.x (11.0.101 or later)
- SQL Server, to install the database and run the API (not needed to build or test)
- Node.js `^22.22.3 || ^24.15.0 || >=26.0.0` with npm, for the web application

### Get the code

    git clone https://github.com/jason-farrugia/club-accounting.git
    cd club-accounting/backend
    dotnet tool restore
    dotnet restore

All commands below run in `backend/`, except those under [Web application](#web-application).

### Local SQL Server

With Docker, choose your own `sa` password (at least 8 characters from three of: upper case, lower case, digits, symbols):

    docker run -d --name club-accounting-sql -p 1433:1433 -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<your-sql-password>" mcr.microsoft.com/mssql/server:2022-latest

Without Docker, install SQL Server Developer or Express edition, or use LocalDB on Windows, and adjust the connection strings below.

### Configure

The committed `appsettings.json` files of the API and the database installer use `localhost`, the database `ClubAccounting` and Windows authentication. If that matches your SQL Server, no connection string setup is needed. Otherwise (for example with Docker, on Linux or with LocalDB), store your connection string in user secrets, which the API loads in Development only. The database installer reads the same secret:

    dotnet user-secrets set "ConnectionStrings:ClubAccounting" "Server=localhost,1433;Database=ClubAccounting;User Id=sa;Password=<your-sql-password>;TrustServerCertificate=True" --project src/ClubAccounting.Api

With LocalDB, use `Server=(localdb)\MSSQLLocalDB;Database=ClubAccounting;Integrated Security=True` as the connection string instead.

| Setting | Environment variable | In Development | In other environments |
| --- | --- | --- | --- |
| `ConnectionStrings:ClubAccounting` | `ConnectionStrings__ClubAccounting` | Defaults to local SQL Server | Defaults to local SQL Server; set it to your server |
| `Jwt:SigningKey` (at least 32 bytes) | `Jwt__SigningKey` | Optional | Required |
| `Admin:Password` | `Admin__Password` | Ignored | Needed to create the admin |

Without a signing key in Development, a temporary one is generated at each start, so access tokens stop working after a restart. To keep them valid, set `Jwt:SigningKey` with `dotnet user-secrets set` as above.

### Create the database

Create or update the database with the installer:

    dotnet run --project src/ClubAccounting.DbInstaller

It creates the database if it does not exist, applies the pending migrations and prints the server and database. It never drops a database and adds no users. It needs no signing key or admin password, and exits with a non-zero code on failure.

The installer reads one setting, `ConnectionStrings:ClubAccounting`, from the first of these that has it:

1. the environment variable `ConnectionStrings__ClubAccounting`;
2. .NET user secrets, shared with the API, in every environment;
3. `src/ClubAccounting.DbInstaller/appsettings.json`.

The committed `appsettings.json` uses `localhost`, the database `ClubAccounting` and Windows authentication. Edit its connection string to change the target, but never put a user name or password in it. A user secret or environment variable overrides the file.

**With Docker, on Linux or with LocalDB, you need an override.** Use the user secret from [Configure](#configure), which holds a SQL login (or the LocalDB string), or set the environment variable, for example in a POSIX shell:

    export ConnectionStrings__ClubAccounting="Server=localhost,1433;Database=ClubAccounting;User Id=sa;Password=<your-sql-password>;TrustServerCertificate=True"

The API does not read the installer's `appsettings.json`; it has its own in `src/ClubAccounting.Api/`. Point both at the same server and database, with the user secret or the environment variable as in [Configure](#configure), or by editing both files.

The EF Core tools still work, using the API's configuration:

    dotnet ef database update --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api

The API does not apply migrations at startup.

**Upgrading an existing database:** run the installer before starting a new version of the API. The version with roles fails to start on a database without the role tables.

### Run

    dotnet run --project src/ClubAccounting.Api

The API listens on `http://localhost:5171` in Development. On first start it creates the user `admin` with password `pass`. On every start, in every environment, it creates the `ADMIN` role when it is missing and gives it to an existing `admin` user, without changing the password. Log in with:

    curl -i http://localhost:5171/api/auth/login -H "Content-Type: application/json" -d '{"username":"admin","password":"pass"}'

The response holds `accessToken`, `refreshToken` and `expiresIn` (seconds). Send the access token to protected endpoints as `Authorization: Bearer <accessToken>`.

`GET /api/auth/me` returns the signed-in user's username and role codes. The role endpoints under `/api/roles` (list, get, create, update, delete) are for users with the `ADMIN` role; others get `403`.

> **Warning:** a database first used in Development keeps `admin` / `pass`, because an existing admin is never changed. Do not reuse it in any other environment.

### Other environments

Set the environment variables from the table above; the API does not load user secrets (the installer still does). For example, in a POSIX shell:

    export ASPNETCORE_ENVIRONMENT=Production
    export ConnectionStrings__ClubAccounting="<connection-string>"
    export Jwt__SigningKey="<random-value-of-at-least-32-bytes>"
    export Admin__Password="<admin-password>"
    dotnet run --project src/ClubAccounting.DbInstaller
    dotnet run --no-launch-profile --project src/ClubAccounting.Api

`--no-launch-profile` stops `dotnet run` from switching to Development. The API then listens on `http://localhost:5000` unless `ASPNETCORE_URLS` says otherwise. Startup fails without a signing key. Without `Admin:Password`, no admin is created and a warning is logged.

### Build and test

    dotnet build
    dotnet test

The tests use SQLite, so they need neither SQL Server nor Docker.

### Web application

These commands run in `frontend/`. Install the dependencies:

    npm ci

To use the application, start the API as described under [Run](#run), then in a second terminal:

    npm start

Open `http://localhost:4200` and sign in. The dev server forwards `/api` requests to the API on `http://localhost:5171` (see `frontend/proxy.conf.json`).

An administrator finds **Roles** in the side menu (behind the menu button on a phone). A role has a code of at most 10 characters, unique ignoring letter case, and a description of at most 100 characters. The `ADMIN` role cannot be deleted or have its code changed, and a role that a user holds cannot be deleted.

Run the unit tests (headless, no API needed) and make a production build (written to `frontend/dist/`):

    npm test -- --watch=false
    npm run build

## Usage

1. Add your club's members.
2. Record fees and other income as they come in.
3. Record expenses with receipts.
4. Run the yearly report before the AGM.

## Contributing

Pull requests are welcome. For larger changes, please open an issue first to discuss what you would like to change.

## License

[MIT](LICENSE)
