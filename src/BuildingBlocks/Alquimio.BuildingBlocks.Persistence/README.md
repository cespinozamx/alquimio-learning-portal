# Alquimio.BuildingBlocks.Persistence

**Purpose:** EF Core / Azure SQL primitives that every module's Infrastructure needs (ST-1.11, ADR-006, doc 15 §1). Two modules
(Iam, Platform) use it, as CLAUDE.md rule 3 requires.

| Type | Role |
|---|---|
| `PersistenceServiceCollectionExtensions.AddModuleDbContext<T>` | Registers a module context on `ConnectionStrings:Alquimio`, with its own schema history table, transient-fault retries and a `sql-{schema}` readiness check (tags `ready`, `sql`) |
| `DbContextReadinessCheck<T>` | `/health/ready`: Unhealthy when the database is unreachable **or not configured** (503, never 500); reports no details |
| `ModelBuilding.SqlServerModelExtensions` | `datetimeoffset(3)`, enums as `varchar(32)` + CHECK, allowed-value CHECKs, JSON text + ISJSON |
| `ModuleDesignTimeDbContextFactory<T>` | Lets `dotnet ef` (R-5) build a context without the host; the real target comes from `--connection` |
| `Outbox.*` | `OutboxMessage` (retry state: `MarkProcessed`, `RecordFailure`), `OutboxRetryPolicy` (5 s doubling, max 1 h, 10 attempts, then dead-letter), `ProcessedMessage`, `AddOutboxTables` and `DbContext.AddOutboxMessage` (ADR-016, ST-1.13): a module stages the event before `SaveChanges`, so the change and the event commit together without an explicit transaction (compatible with the retry strategy) |
| `Auditing.*` | `AuditEvent`, `AuditChange`, `AddAuditTable` and `DbContext.AddAuditEvent` (ST-1.12, NFR-AUD-01). A module context maps the table with `excludeFromMigrations: true` and stages the event before `SaveChanges`, so the change and its audit row commit together. Before/after values: opaque IDs and codes only (ADR-019) |
| `Migrations.AppRoleMigrations` | Least-privilege grants (T-07): role `alquimio_app`, DML on each module schema, no DDL, no changes to `__EFMigrationsHistory`, append-only tables (`DENY UPDATE, DELETE`). Each module calls it from its own migration |

**Connection string:** in Azure it uses the managed identity (`Authentication=Active Directory Managed Identity`), so it holds no
secret (doc 12). Locally and in tests it comes from user secrets, environment variables or Testcontainers — never from committed
configuration.

**Rules (ST-1.10 architecture tests):** this assembly may use EF Core but not ASP.NET Core; module Domain, Application and
Contracts layers may not reference it.

**Application identity (ST-1.12, A-47):** the API's managed identity must be a database user whose **only** membership is the
`alquimio_app` role. Membership of `db_owner`, `db_datawriter` or any role with `CONTROL`/`ALTER` would bypass the append-only
audit table. Migrations run as a separate, privileged identity (doc 17 migration job).
