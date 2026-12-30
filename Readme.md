# Club Accounting

A simple accounting tool for clubs and societies: track members, fees, income and expenses, and produce reports for the committee.

## Features

- Member list with membership fees and payment status
- Income and expense records with categories
- Balance and cash-flow overview
- Yearly reports for the annual general meeting

## Backend setup

Install the .NET 11 SDK (11.0.101 or newer 11.0 feature band). From the repository root:

```bash
cd backend
dotnet restore
dotnet tool restore
```

### Prepare SQL Server

Use an existing SQL Server or run SQL Server Developer locally with Docker on x86-64. In Bash, supply a strong local SA password at the prompt:

```bash
read -rs -p 'Local SA password: ' MSSQL_SA_PASSWORD; echo
export MSSQL_SA_PASSWORD
docker run --name club-sql -e ACCEPT_EULA=Y -e MSSQL_PID=Developer -e MSSQL_SA_PASSWORD \
  -p 127.0.0.1:1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
unset MSSQL_SA_PASSWORD
docker logs club-sql
```

Wait for readiness. Use `docker start club-sql` for subsequent starts. Prepare a SQL Server connection string for `localhost,1433`, database `ClubAccountingDev`, SQL login `sa` and your supplied password (trust the self-signed server certificate only locally). Use a dedicated least-privilege account for deployment. The migration account needs schema permissions and permission to create the database if absent.

From `backend/`, configure the connection and apply migrations **before** starting the API:

```bash
export ASPNETCORE_ENVIRONMENT=Development
read -rs -p 'Database connection string: ' ConnectionStrings__ClubAccounting; echo
export ConnectionStrings__ClubAccounting
dotnet ef database update --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api
```

### Configuration and first administrator

| Environment variable | Configuration / user-secret name | Behavior |
|---|---|---|
| `ConnectionStrings__ClubAccounting` | `ConnectionStrings:ClubAccounting` | Required SQL Server connection |
| `Jwt__SigningKey` | `Jwt:SigningKey` | Base64 of at least 32 random bytes; required outside Development |
| `Admin__Password` | `Admin:Password` | Initial password outside Development; absent or empty logs a warning and skips creation |

For a new local signing key use `export Jwt__SigningKey="$(openssl rand -base64 32)"`. Persist a shared key securely across deployment instances and restarts. Only Development can omit the key; its temporary key invalidates issued access tokens on restart. Supply deployment settings via your secret manager as environment variables, never tracked files.

Development also reads user secrets, for example `dotnet user-secrets set ConnectionStrings:ClubAccounting "$ConnectionStrings__ClubAccounting" --project src/ClubAccounting.Api`. Use the same command with the other configuration names as needed. Environment variables take precedence.

Development always seeds `admin` / `pass` on first creation. Keep this database isolated: startup never replaces an existing password, even after changing environments or configuration. Seed settings do not rotate credentials.

### Run and sign in locally

In the same Development shell, from `backend/`:

```bash
dotnet run --project src/ClubAccounting.Api --urls http://127.0.0.1:5080
```

From another terminal, on the same machine:

```bash
curl -i http://127.0.0.1:5080/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"username":"admin","password":"pass"}'
```

Expect `200` with `accessToken`, `refreshToken` and `expiresIn` (900 seconds). Stop with Ctrl+C, repeat the run command against the same database and sign in again. There should still be just one `admin` with its original ID and hash. Use HTTPS outside local testing and keep returned tokens private.

Missing or empty fields yield `400`; invalid credentials yield `403` with title `Invalid username or password.` Protected routes expect `Authorization: Bearer <accessToken>` and reject missing or invalid tokens with `401`. Only login is implemented; refresh exchange is not yet available.

### Build and test without services

From `backend/`, no SQL Server, Docker or secrets are needed. HTTP tests use isolated in-memory SQLite databases.

```bash
dotnet build
dotnet test
```

## Contributing

Pull requests are welcome. For larger changes, please open an issue first to discuss what you would like to change.

## License

[MIT](LICENSE)
