# Iam module — identity & access

**Purpose:** user profiles, staff roles, consent and data-subject requests (FR-IAM-*). Authentication itself is Auth0 (ADR-005);
this module owns everything the platform stores about a user.

| Project | Contents |
|---|---|
| `Alquimio.Modules.Iam.Domain` | `UserProfile` (D-28 lifecycle `PendingAttestation → Active → Erased`), `RoleAssignment`, `Consent`, `DataSubjectRequest` |
| `Alquimio.Modules.Iam.Infrastructure` | `IamDbContext` (schema `iam`), EF configurations with the doc 15 §3 constraints, migrations (including the application-role grants, ST-1.12). It also maps `platform.AuditEvent` and the outbox tables, excluded from its migrations, to audit changes and publish events in the same transaction (ST-1.12, ST-1.13) |
| `Alquimio.Modules.Iam.Endpoints` | `IamModule` (composition root). HTTP endpoints arrive with ST-1.16..ST-1.21 under `/api/v1/iam` |

## Public contracts

None yet. Other modules will use `Alquimio.Modules.Iam.Contracts` when it exists (ADR-001); never the tables.

## Data owned (schema `iam`, doc 15)

| Table | Notes |
|---|---|
| `UserProfile` | UNIQUE `ExternalSubject`; filtered UNIQUE `Email`; CHECK locale ∈ {`es-419`,`en`}; CHECK `Status <> 'Active' OR AgeAttestedAt IS NOT NULL` (D-28); `InterestsJson` (JSON array, ISJSON); `Version` rowversion |
| `RoleAssignment` | Filtered UNIQUE (`UserId`,`Role`) WHERE `RevokedAt IS NULL`; revocation keeps the row |
| `Consent` | Append-only; INDEX (`UserId`,`ConsentType`,`RecordedAt` DESC) |
| `DataSubjectRequest` | INDEX (`Status`,`RequestedAt`) for the admin queue |

Enums are stored by name in `varchar(32)` with a CHECK; times are `datetimeoffset(3)` UTC; keys come from `IIdGenerator`
(`SqlServerOrderedIdGenerator`, D-20). The migrations history table is `iam.__EFMigrationsHistory`.

## Migrations

```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/Modules/Iam/Alquimio.Modules.Iam.Infrastructure --output-dir Persistence/Migrations
dotnet ef migrations bundle --project src/Modules/Iam/Alquimio.Modules.Iam.Infrastructure --self-contained -r linux-x64 -o artifacts/migrations/iam-efbundle
./artifacts/migrations/iam-efbundle --connection "<target connection string>"
```

Migrations must stay backwards-compatible with the previous revision (expand → migrate → contract, doc 15 §1). The integration
test `ST-1.11 each module model has no change missing from its migrations` fails when a model change lacks a migration.

**Stories:** ST-1.11 (persistence). Next: ST-1.16 (JIT provisioning), ST-1.17 (roles), ST-1.18..21.
