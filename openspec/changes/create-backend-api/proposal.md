# Proposal

## Why

Club Accounting has no application yet — only a product description — so there is no way to sign in or reach any accounting data. A backend API with a known administrator account is the foundation everything else (members, fees, income, expenses, reports) will sit on.

## What Changes

- Introduce a backend API that the club accounting client can call over HTTP.
- Introduce a SQL Server database that the API uses to store its data.
- Seed one administrator account with username `admin` and password `pass`, so a first user exists without a registration flow.
- Add a login method that checks the supplied username and password and, when they match, returns an access token.

## Capabilities

### New Capabilities

- `user-authentication`: Signing in with a username and password and receiving an access token, including the seeded administrator account that can do so.

### Modified Capabilities

- None. There are no existing specifications.

## Impact

- New backend API surface: a login method that accepts a username and password and returns an access token.
- New SQL Server database that holds at least the administrator account. The database is created with a SQL login named `admin` and password `pass` so the API can connect to it.
- No existing code, APIs or data are changed. Members, fees, income, expenses and reports are out of scope for this change.

## Assumptions

- The seeded account username is `admin` and the password is `pass`, matching the requested database login. These credentials are for a local development database only.
- A successful login returns an access token the caller can present later. What the token authorises beyond proving the login succeeded is out of scope until further endpoints exist.
- Login fails, without returning a token, when the username is unknown or the password does not match. The failure response does not reveal which of the two was wrong.
- Only the seeded administrator can log in. There is no registration, password change, or logout in this change.
