---
type: feature
title: Login, access tokens and role policies
description: How POST /api/auth/login and GET /api/auth/me work, how access tokens are validated, how inactive users are refused, the Administrator and Department Accountant policies, department scoping, when 401 or 403 is returned, and how the JWT signing key is configured.
tags: [authentication, authorization, roles, departments, jwt, api]
verified:
  - by: openwiki/0.9.0
    at: 2026-12-31T17:48:42.725Z
sources:
  - id: openwiki-source-c6d84c2a1458225d3e84ae3f
    resource: repo://backend/src/ClubAccounting.Api/Authentication/AuthenticationRegistration.cs
  - id: openwiki-source-72e60713139a7e8c1328d2e7
    resource: repo://backend/src/ClubAccounting.Api/Authentication/CurrentUserEndpoint.cs
  - id: openwiki-source-272d7b7d07be6e3a97809d3d
    resource: repo://backend/src/ClubAccounting.Api/Authentication/JwtBearerSetup.cs
  - id: openwiki-source-28f4eae072aa756c4e933db9
    resource: repo://backend/src/ClubAccounting.Api/Authentication/LoginEndpoint.cs
  - id: openwiki-source-3e9518673f2c6a1a0f772f23
    resource: repo://backend/src/ClubAccounting.Api/Authorization/AdministratorHandler.cs
  - id: openwiki-source-37056702bd1f53207688707f
    resource: repo://backend/src/ClubAccounting.Api/Authorization/AdministratorOrDepartmentAccountantHandler.cs
  - id: openwiki-source-f93ee791969a62bae4a33167
    resource: repo://backend/src/ClubAccounting.Api/Authorization/AdministratorOrSelfHandler.cs
  - id: openwiki-source-735dd51a39683409300c9f18
    resource: repo://backend/src/ClubAccounting.Api/Departments/DepartmentEndpoints.cs
  - id: openwiki-source-df80a1f0d7093e7599edabf3
    resource: repo://backend/src/ClubAccounting.Application/Authentication/IsUserActiveHandler.cs
  - id: openwiki-source-731d93f09c45a4197306beac
    resource: repo://backend/src/ClubAccounting.Application/Authentication/JwtSettings.cs
  - id: openwiki-source-0ec02eb03588574dab99402f
    resource: repo://backend/src/ClubAccounting.Application/Authentication/LoginHandler.cs
  - id: openwiki-source-5f7314d59d4096bc482e7aa5
    resource: repo://backend/src/ClubAccounting.Application/Departments/GetDepartmentHandler.cs
  - id: openwiki-source-8aaf7395b8f491e1a1c863d0
    resource: repo://backend/src/ClubAccounting.Infrastructure/Authentication/JwtSettingsSetup.cs
  - id: openwiki-source-cc3cb1091a62905aff307a55
    resource: repo://backend/src/ClubAccounting.Infrastructure/Authentication/JwtSettingsValidator.cs
  - id: openwiki-source-e9ae0e63ac9ded430bed8cc0
    resource: repo://backend/src/ClubAccounting.Infrastructure/Authentication/JwtTokenIssuer.cs
  - id: openwiki-source-92c5bcdd048924f6dea791b8
    resource: repo://backend/src/ClubAccounting.Infrastructure/Persistence/Repositories/DepartmentRepository.cs
  - id: openwiki-source-d40d2b94800ad8ce30f758cc
    resource: repo://frontend/src/app/core/auth/authentication.ts
  - id: openwiki-source-837826a5d44dd16ce2e2f9d2
    resource: repo://frontend/src/app/core/auth/bearer-interceptor.ts
  - id: openwiki-source-b885b73a7a64db1551907bec
    resource: repo://frontend/src/app/core/auth/forbidden-interceptor.ts
generated: { by: "copilot", at: "2026-12-31T17:48:42.725Z" }
---

# Login, access tokens and role policies

## Endpoint

`POST /api/auth/login` is anonymous and takes `{ "username", "password" }`.

| Outcome | Response |
| --- | --- |
| Correct credentials | `200` with `accessToken`, `refreshToken`, `expiresIn` (seconds) |
| Missing or blank username or password | `400` validation problem |
| Unknown username, wrong password or inactive user | `403` ProblemDetails, title `Invalid username or password.` |

The endpoint returns `403` itself rather than calling `Forbid()`, which would go through the bearer handler and write no body. `401` is reserved for a session that is not valid (no usable access token, or a user that no longer exists or is inactive), so a client can treat it that way.

The [web application](web-app.md) calls this endpoint. It keeps the tokens in `sessionStorage`, sends the access token on its other `/api/` requests and signs out on `401`. On a `403` from any request other than login it forgets the cached roles, loads them again (except when the refused request was `/api/auth/me` itself) and goes to `/dashboard`. It does not use the refresh token.

## Flow

`LoginHandler` looks up the user (case-insensitively, see [persistence](persistence.md)) and verifies the password. For an unknown user it verifies against a dummy hash, so both failures take comparable time. An inactive user is refused only after the password has been verified, so the response and its timing match a wrong password. On success it issues both tokens and stores only the refresh token's hash and expiry.

## Tokens

- **Access token:** an HS256 JWT with issuer and audience `ClubAccounting` and claims `sub` (user id), `unique_name` and `jti`. Default lifetime 15 minutes (`Jwt:AccessTokenLifetime`).
- **Refresh token:** 32 random bytes, base64url encoded; its SHA-256 hex digest is stored. Default lifetime 7 days (`Jwt:RefreshTokenLifetime`).

There is no refresh exchange, logout or revocation yet, so an issued refresh token cannot currently be used for anything.

Passwords are hashed with ASP.NET Core's `PasswordHasher<T>` (salted); full Identity is not used.

## Protected endpoints

A fallback authorization policy requires an authenticated user on every endpoint without its own authorization metadata. New endpoints are therefore protected by default; anonymous ones need `AllowAnonymous()`. Validation checks signature, algorithm, issuer, audience and lifetime with no clock skew. Inbound claim mapping is off, and `unique_name` is the identity name.

## Inactive users

[User maintenance](architecture.md#user-maintenance) deactivates users instead of deleting them. An inactive user cannot sign in, and an access token they already hold is rejected: after the token passes validation, `JwtBearerSetup` loads the user on every request (`IsUserActiveHandler`) and fails authentication with `401` when the user is inactive or gone. The web application then signs them out.

Nothing revokes tokens, so a reactivated user's unexpired access token works again. A password change does not end existing sessions.

## ADMIN role and the Administrator policy

A user can hold several roles (see [persistence](persistence.md)). The access token carries no roles, and the login response is unchanged by them.

The named policy `Administrator` requires an authenticated user who holds the role code `ADMIN`. `AdministratorHandler` takes the user id from the `sub` claim and reads the user's roles from the database on every request, so granting or removing the role takes effect without a new sign-in. The `/api/roles` and `/api/users` endpoints and department create, update and delete use this policy (see [architecture](architecture.md)); a new admin-only endpoint adds `RequireAuthorization(AuthorizationPolicies.Administrator)`.

| Caller of an admin-only endpoint | Response |
| --- | --- |
| No token, an invalid or expired one, or an inactive or missing user | `401` |
| Valid token, user without ADMIN | `403` |
| Valid token, user with ADMIN | handled |

A second policy, `AdministratorOrSelf`, also admits the user whose id is the route's `id`. It protects `GET /api/users/{id}/photo`, so every signed-in user can read their own photo.

## Department Accountant policy and department scoping

The policy `AdministratorOrDepartmentAccountant` requires an authenticated user who holds `ADMIN` or `DEPTACC`. Its handler reads the roles from the database on every request, like `AdministratorHandler`. It guards the whole `/api/departments` group; `POST`, `PUT` and `DELETE` also require `Administrator`, so an accountant is read-only.

The policy only says who may call. Which rows they see comes from the Application service `DepartmentAccess`, also read on every request: all departments for `ADMIN` (even if the user also has `DEPTACC`), only the assigned ones for `DEPTACC`, none otherwise. The list is filtered before search, count and paging, so totals do not reveal other departments, and reading a department outside the scope answers `404`, not `403`.

| Caller | Read departments | Write departments |
| --- | --- | --- |
| No valid token | `401` | `401` |
| Neither role | `403` | `403` |
| `DEPTACC` only | assigned ones (`404` for others) | `403` |
| `ADMIN` | all | allowed |

Role and assignment changes therefore apply on the user's next request without a new sign-in.

## Signed-in user

`GET /api/auth/me` needs only a valid token and returns `{ "id", "username", "roles": [codes] }` as stored now. It answers `401` when the token has no usable user id or the user no longer exists or is inactive. The web application uses it to decide what to show; the API still checks each request itself.

## Signing key

`Jwt:SigningKey` must be at least 32 bytes. In Development, a missing key is replaced by a random one at each start, so tokens do not survive a restart. Elsewhere startup fails. Options are validated at startup.

## Known limits

Login has no rate limiting or account lockout. Users cannot change or reset their own password.
