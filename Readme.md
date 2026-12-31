# Club Accounting

A simple accounting tool for clubs and societies: track members, fees, income and expenses, and produce reports for the committee.

## Features

- Member list with membership fees and payment status
- Income and expense records with categories
- Balance and cash-flow overview
- Yearly reports for the annual general meeting

## Getting started

The back-end API is in `backend/` and the web application (Angular) in `frontend/`. So far the web application signs the admin in and shows a greeting.

### Prerequisites

- .NET SDK 11.0.x (11.0.101 or later)
- SQL Server, to run the API (not needed to build or test)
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

Without Docker, install SQL Server Developer or Express edition, or use LocalDB on Windows, and adjust the connection string below.

### Configure

Store the connection string in user secrets, which are loaded in Development only:

    dotnet user-secrets set "ConnectionStrings:ClubAccounting" "Server=localhost,1433;Database=ClubAccounting;User Id=sa;Password=<your-sql-password>;TrustServerCertificate=True" --project src/ClubAccounting.Api

With LocalDB, use `Server=(localdb)\MSSQLLocalDB;Database=ClubAccounting;Integrated Security=True` as the connection string instead.

| Setting | Environment variable | In Development | In other environments |
| --- | --- | --- | --- |
| `ConnectionStrings:ClubAccounting` | `ConnectionStrings__ClubAccounting` | Required | Required |
| `Jwt:SigningKey` (at least 32 bytes) | `Jwt__SigningKey` | Optional | Required |
| `Admin:Password` | `Admin__Password` | Ignored | Needed to create the admin |

Without a signing key in Development, a temporary one is generated at each start, so access tokens stop working after a restart. To keep them valid, set `Jwt:SigningKey` with `dotnet user-secrets set` as above.

### Migrate

Create or update the database, after setting the connection string:

    dotnet ef database update --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api

The API does not apply migrations at startup.

### Run

    dotnet run --project src/ClubAccounting.Api

The API listens on `http://localhost:5171` in Development. On first start it creates the user `admin` with password `pass`. Log in with:

    curl -i http://localhost:5171/api/auth/login -H "Content-Type: application/json" -d '{"username":"admin","password":"pass"}'

The response holds `accessToken`, `refreshToken` and `expiresIn` (seconds). Send the access token to protected endpoints as `Authorization: Bearer <accessToken>`.

> **Warning:** a database first used in Development keeps `admin` / `pass`, because an existing admin is never changed. Do not reuse it in any other environment.

### Other environments

Set the environment variables from the table above; user secrets are not loaded. For example, in a POSIX shell:

    export ASPNETCORE_ENVIRONMENT=Production
    export ConnectionStrings__ClubAccounting="<connection-string>"
    export Jwt__SigningKey="<random-value-of-at-least-32-bytes>"
    export Admin__Password="<admin-password>"
    dotnet ef database update --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api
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
