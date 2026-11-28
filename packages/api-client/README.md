# @alquimio/api-client — generated Platform API client

**Purpose:** typed TypeScript client for the Platform API (doc 16 §1: no hand-written DTOs on the frontend). Only the BFF
uses it (ADR-014); the R2 Expo app will reuse it.

## How the contract flows

1. The API contract test (`tests/Alquimio.Api.Tests/OpenApiContractTests.cs`) compares `/openapi/v1.json` with
   `openapi/v1.json` here. After an intended API change, refresh it:
   `ALQUIMIO_UPDATE_OPENAPI=1 dotnet test --solution Alquimio.slnx`.
2. Regenerate the types: `npm run generate -w @alquimio/api-client` → `src/schema.d.ts` (generated; excluded from Prettier).
3. `npm run test` fails if `src/schema.d.ts` is stale; `npm run typecheck` proves it compiles with TypeScript 6.0.3.

## Public contracts

| Export | Purpose |
|---|---|
| `createApiClient({ baseUrl, ... })` | `openapi-fetch` client typed with `paths` |
| `ApiClient`, `paths` | Generated types |

**Dependencies:** `openapi-fetch` 0.17.0; dev `openapi-typescript` 7.13.0, whose `typescript ^5.x` peer is overridden to the
approved 6.0.3 in the root `package.json` (`overrides`, decision D-21 option a).

**Data owned:** none. **Stories:** ST-1.09 (generation), ST-1.07 (CI runs it), ST-1.16 (first real endpoint).
