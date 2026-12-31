## Why

A reviewer could not try the login because the API has no connection string in `appsettings.json`.

## What Changes

- The API's `appsettings.json` ships the same credential-free default connection string as the database installer.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `service-configuration`: the API may commit a credential-free default connection string.

## Impact

`backend/src/ClubAccounting.Api/appsettings.json` and `Readme.md`. Outside Development, an API with no configured connection string now targets `localhost` instead of reporting it as missing.
