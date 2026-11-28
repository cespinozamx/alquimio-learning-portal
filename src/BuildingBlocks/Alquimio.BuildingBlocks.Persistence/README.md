# Alquimio.BuildingBlocks.Persistence

**Purpose:** EF Core / Azure SQL primitives that every module's Infrastructure needs (ST-1.11, ADR-006, doc 15 §1). Two modules
(Iam, Platform) use it, as CLAUDE.md rule 3 requires.

| Type | Role |
|---|---|
| `PersistenceServiceCollectionExtensions.AddModuleDbContext<T>` | Registers a module context on `ConnectionStrings:Alquimio`, with its own schema history table, transient-fault retries and a `sql-{schema}` readiness check (tags `ready`, `sql`) |
| `DbContextReadinessCheck<T>` | `/health/ready`: Unhealthy when the database is unreachable **or not configured** (503, never 500); reports no details |
| `ModelBuilding.SqlServerModelExtensions` | `datetimeoffset(3)`, enums as `varchar(32)` + CHECK, allowed-value CHECKs, JSON text + ISJSON |
| `ModuleDesignTimeDbContextFactory<T>` | Lets `dotnet ef` (R-5) build a context without the host; the real target comes from `--connection` |
| `Outbox.*` | `OutboxMessage`, `ProcessedMessage` and `AddOutboxTables` (ADR-016). ST-1.13 adds the dispatcher |

**Connection string:** in Azure it uses the managed identity (`Authentication=Active Directory Managed Identity`), so it holds no
secret (doc 12). Locally and in tests it comes from user secrets, environment variables or Testcontainers — never from committed
configuration.

**Rules (ST-1.10 architecture tests):** this assembly may use EF Core but not ASP.NET Core; module Domain, Application and
Contracts layers may not reference it.
