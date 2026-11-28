# 15 — Data Model

> Draft v0.1 · Phase 0 close-out · [Index](README.md) · **Scope: Phase 1 schemas (`iam`, `platform`) in full; later modules reserved.**
> Database: Azure SQL (ADR-006). Access: EF Core, one `DbContext` per module (ADR-001). Depends on ADR-015, 016, 018, 019.

## 1. Conventions

| Topic | Convention |
|---|---|
| Schemas | One per module: `iam`, `platform` (Phase 1); `content`, `academy`, `labs`, `engagement`, `mentor` reserved |
| Keys | `uniqueidentifier` generated in the application (`IIdGenerator`), with the creation timestamp placed where **SQL Server sorts `uniqueidentifier` first** (its last 6 bytes), so inserts are sequential and the clustered index does not fragment (D-20 = a). A plain RFC 9562 UUIDv7 would not be sequential in SQL Server, which sorts `uniqueidentifier` from its last bytes. `bigint identity` only for append-only logs |
| Time | `datetimeoffset(3)`, always UTC; column suffix `At` (`CreatedAt`) |
| Strings | `nvarchar` with explicit length; locale codes `varchar(10)` (`es-419`, `en`) |
| Enums | Stored as `varchar(32)` strings (readable, migration-safe) with a CHECK constraint |
| JSON | `nvarchar(max)` with `ISJSON` CHECK, only for genuinely schemaless data |
| Concurrency | `rowversion` column `Version` on mutable aggregates (optimistic concurrency) |
| Soft delete | **Not used for PII** (erasure is real, ADR-019); used only where business history is needed |
| Cross-module references | By ID only, **no cross-schema foreign keys** (keeps modules extractable) |
| Migrations | EF Core migrations per module, applied by the pipeline before the new revision receives traffic; backwards-compatible (expand → migrate → contract) |
| Permissions | One SQL user (mapped to the API managed identity) with per-schema grants; `platform.AuditEvent`: INSERT, SELECT only |

## 2. Phase 1 entity–relationship diagram

```mermaid
erDiagram
  USER_PROFILE ||--o{ ROLE_ASSIGNMENT : has
  USER_PROFILE ||--o{ CONSENT : records
  USER_PROFILE ||--o{ DATA_SUBJECT_REQUEST : submits
  USER_PROFILE {
    uniqueidentifier Id PK
    nvarchar ExternalSubject UK "Auth0 sub"
    nvarchar Email "nullable after erasure"
    nvarchar DisplayName "nullable after erasure"
    varchar PreferredLocale "es-419 | en"
    varchar Theme "system | light | dark"
    varchar ExperienceLevel "nullable"
    nvarchar InterestsJson "technology tag IDs"
    bit IsPublicProfile
    datetimeoffset AgeAttestedAt
    varchar Status "PendingAttestation | Active | Erased (D-28)"
    datetimeoffset CreatedAt
    datetimeoffset UpdatedAt
    rowversion Version
  }
  ROLE_ASSIGNMENT {
    uniqueidentifier Id PK
    uniqueidentifier UserId FK
    varchar Role "Author | Reviewer | ContentAdmin | PlatformAdmin"
    uniqueidentifier AssignedBy
    datetimeoffset AssignedAt
    uniqueidentifier RevokedBy "nullable"
    datetimeoffset RevokedAt "nullable"
  }
  CONSENT {
    uniqueidentifier Id PK
    uniqueidentifier UserId FK
    varchar ConsentType "Terms | Privacy | MarketingEmail | ReengagementEmail"
    varchar PolicyVersion
    bit Granted
    datetimeoffset RecordedAt
  }
  DATA_SUBJECT_REQUEST {
    uniqueidentifier Id PK
    uniqueidentifier UserId FK
    varchar RequestType "Export | Delete"
    varchar Status "Submitted | InProgress | Completed | Rejected"
    datetimeoffset RequestedAt
    uniqueidentifier HandledBy "nullable"
    datetimeoffset CompletedAt "nullable"
    nvarchar Notes "no PII"
  }
```

```mermaid
erDiagram
  AUDIT_EVENT {
    bigint Id PK
    datetimeoffset OccurredAt
    uniqueidentifier ActorId "nullable for system"
    varchar Action "e.g. iam.role.assigned"
    varchar TargetType
    nvarchar TargetId
    nvarchar BeforeJson "no PII"
    nvarchar AfterJson "no PII"
    varchar CorrelationId "trace id"
  }
  OUTBOX_MESSAGE {
    uniqueidentifier Id PK
    datetimeoffset OccurredAt
    varchar Type
    nvarchar PayloadJson
    datetimeoffset ProcessedAt "nullable"
    int Attempts
    datetimeoffset NextAttemptAt
    nvarchar LastError "nullable"
    bit DeadLettered
  }
  PROCESSED_MESSAGE {
    uniqueidentifier MessageId PK
    varchar Handler PK
    datetimeoffset ProcessedAt
  }
  FEATURE_FLAG {
    varchar FlagKey PK
    bit Enabled
    nvarchar RulesJson "roles / environments"
    datetimeoffset UpdatedAt
  }
```

## 3. Constraints and indexes (Phase 1)

| Table | Constraint / index | Purpose |
|---|---|---|
| `iam.UserProfile` | UNIQUE(`ExternalSubject`) | JIT provisioning idempotent (ADR-015) |
| `iam.UserProfile` | Filtered UNIQUE(`Email`) WHERE `Email IS NOT NULL` | One account per email; erased rows excluded |
| `iam.UserProfile` | CHECK `PreferredLocale IN ('es-419','en')` | Valid locales (extensible by migration, NFR-I18N-04) |
| `iam.UserProfile` | CHECK `Status <> 'Active' OR AgeAttestedAt IS NOT NULL` (D-28) | 18+ attestation required for active accounts (FR-IAM-08); JIT provisioning creates `PendingAttestation` profiles (ST-1.16), `POST /me/age-attestation` activates them |
| `iam.RoleAssignment` | Filtered UNIQUE(`UserId`,`Role`) WHERE `RevokedAt IS NULL` | No duplicate active role |
| `iam.Consent` | INDEX(`UserId`,`ConsentType`,`RecordedAt` DESC) | Current consent lookup |
| `iam.DataSubjectRequest` | INDEX(`Status`,`RequestedAt`) | Admin queue |
| `platform.AuditEvent` | INDEX(`TargetType`,`TargetId`,`OccurredAt`), INDEX(`ActorId`,`OccurredAt`) | Audit viewer filters |
| `platform.OutboxMessage` | Filtered INDEX(`NextAttemptAt`) WHERE `ProcessedAt IS NULL AND DeadLettered = 0` | Efficient dispatch polling (ADR-016) |

## 4. Erasure mapping (ADR-019)

| Field | On erasure |
|---|---|
| `Email`, `DisplayName`, `InterestsJson`, `ExperienceLevel` | Set to NULL |
| `Status` | `Erased` |
| `ExternalSubject` | Replaced by `erased:{Id}` (Auth0 account deleted separately) |
| Role assignments | Revoked (rows kept, IDs only) |
| Consent | Kept, pseudonymous (lawyer to confirm) |
| Audit events | Untouched (IDs only by design) |

## 5. Reserved schemas for later phases (structure defined in their phase)

| Schema | Phase | Main tables (indicative) |
|---|---|---|
| `content` | 3 | ContentItem, LocaleVariant, Revision, TaxonomyTerm, ItemTerm, ItemRelation, MediaAsset, ReviewComment |
| `academy` | 5 | CourseSnapshot, SnapshotLesson, Enrollment, LessonProgress, Quiz, Question(Version), QuizAttempt, Certificate |
| `labs` | 5 | LabDefinition (from content), LabSession, CheckpointResult |
| `engagement` | 6 | XpEntry, Level, Badge, BadgeAward, Bookmark, Feedback |
| `mentor` | 6 / 8 | MessageCatalog (L1), Conversation, Message, UsageLedger (ADR-018), PromptTemplateVersion |
