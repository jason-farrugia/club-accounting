---
type: reference
title: Login and bearer authentication
description: Login response codes, token lifetimes, refresh storage and default JWT validation for API clients.
tags: [authentication, login, jwt, api]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-30T14:16:43.064Z
sources:
  - id: openwiki-source-07c0fdc5ade249c36898ab16
    resource: repo://backend/src/ClubAccounting.Api/Authentication/AuthenticationController.cs
  - id: openwiki-source-c173e164b68847c07f64013c
    resource: repo://backend/src/ClubAccounting.Api/Authentication/BearerConfiguration.cs
  - id: openwiki-source-0ec02eb03588574dab99402f
    resource: repo://backend/src/ClubAccounting.Application/Authentication/LoginHandler.cs
  - id: openwiki-source-e9ae0e63ac9ded430bed8cc0
    resource: repo://backend/src/ClubAccounting.Infrastructure/Authentication/JwtTokenIssuer.cs
  - id: openwiki-source-4257cfafe3e8c57ecc1c269c
    resource: repo://backend/src/ClubAccounting.Infrastructure/Authentication/PasswordService.cs
  - id: openwiki-source-9a077eb9102031e4dcd7ed27
    resource: repo://backend/src/ClubAccounting.Infrastructure/Authentication/TokenSettings.cs
  - id: openwiki-source-76126fe87c1b5a2d9ec1d30d
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Repositories/RefreshTokenStore.cs
  - id: openwiki-source-b113f4048cb3e8fe65b8af71
    resource: repo://backend/tests/ClubAccounting.Api.Tests/BearerTests.cs
generated: { by: "copilot", at: "2026-12-30T14:16:43.064Z" }
---
# Login and bearer authentication

## Client contract

Send `POST /api/auth/login` with `Content-Type: application/json` and string fields `username` and `password`. Login explicitly allows anonymous requests.

| Status | Meaning | Client action |
| --- | --- | --- |
| 400 | A field is missing, null or empty. | Correct the input. |
| 403 | Unknown username or incorrect password. Both return the same ProblemDetails title, `Invalid username or password.`, without tokens. | Show one credential error. |
| 200 | JSON includes `accessToken`, `refreshToken` and `expiresIn` (900 seconds). | Send only the access token as `Authorization: Bearer <accessToken>`. |

Reserve **401** handling for protected requests with absent or invalid bearer tokens. There is no refresh exchange endpoint yet; sign in again when access expires.

## What login stores

`LoginHandler` looks up the user and asks `PasswordService` to verify the password. A missing user still incurs a `PasswordHasher<User>` check against a dummy hash, but cannot authenticate. Failure stops before issuance.

On success `JwtTokenIssuer` produces a signed JWT and a separate opaque refresh value from 32 random bytes encoded as Base64url. The handler waits for the store to save the user ID, SHA-256 hash of the encoded refresh value and 30-day expiry before returning the pair. The [database](architecture.md) does not store the raw refresh value.

## Adding protected endpoints

The fallback policy requires an authenticated caller when an endpoint has no explicit policy. Leave that default in place unless public access is intentional. Bearer validation checks HS256 signatures, issuer `ClubAccounting.Api`, audience `ClubAccounting.Client` and lifetime with zero clock skew. Claims retain their JWT names: `sub` is the user ID as a string and `name` supplies the username. See [startup configuration](quickstart.md) if tokens stop working after a restart.
