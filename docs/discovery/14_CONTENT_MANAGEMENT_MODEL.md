# 14 — Content Management Model

> Draft v0.1 · Phase 0 · [Index](README.md) · Build-vs-buy is **ADR-004 / D-04**.

## 1. Content types

The brief lists 8 categories. "Architecture", "Troubleshooting" and "Documentation" behave like articles
(long form) or tips (short form) with a different subtype, so they are modelled as **subtypes**, not new types.
This keeps one editor and one rendering pipeline.

| Type | Subtypes | Contains | Learner state |
|---|---|---|---|
| **Article** | Deep dive, Architecture pattern, Tutorial, Comparison, Reference, Documentation, Troubleshooting | Markdown body | Bookmark, feedback |
| **Tip** | Best practice, Snippet, Productivity, Troubleshooting, Mini-tutorial | Problem / Solution / Why / Snippets | Bookmark, "helped" |
| **Learning Path** | — | Ordered Courses | Path progress |
| **Course** | — | Modules → Lessons; final assessment | Enrollment, completion, certificate |
| **Lesson** | Reading, Video, Quiz, Lab-reference | Body, video ref, quiz ref | Progress |
| **Lab** | Guided (L0); later Browser, Container, Cloud | Steps, checkpoints, assets | Lab session |
| **Quiz** | Lesson quiz, Final assessment | Questions, answers, explanations | Attempts |

## 2. Common metadata (every content item)

| Field | Localized? | Notes |
|---|---|---|
| `id`, `type`, `subtype` | No | Stable across locales |
| `title`, `summary/description`, `slug` | **Yes** | Slug unique per locale and type |
| `body` | **Yes** | Markdown + allowlisted directives (ADR-012) |
| `learningObjectives[]` | **Yes** | Required for Course, Lesson, Lab, Path |
| `authors[]` | No | Author profiles have localized bios |
| `category`, `technologyTags[]`, `difficulty` | No (terms are localized in taxonomy) | Controlled vocabularies |
| `estimatedMinutes` | No | Displayed localized |
| `prerequisites[]`, `related[]` | No | References to other items |
| `status` | **Per locale** | See workflow |
| `version` | **Per locale** | Semantic: major = content change affecting learners; minor = edits |
| `seo` (meta title/description, OG image) | **Yes** | Defaults from title/summary |
| `translationOf` / `sourceLocale` / `translationStatus` | Per locale | `missing / draft / outdated / current`, where *outdated* = source locale has a newer major version |
| `createdAt/By`, `updatedAt/By`, `publishedAt/By` | Per locale | Audit |

## 3. Workflow

```mermaid
stateDiagram-v2
  [*] --> Draft
  Draft --> InReview: Author submits
  InReview --> Draft: Reviewer requests changes
  InReview --> Approved: Reviewer approves
  Approved --> Published: ContentAdmin publishes (now or scheduled)
  Approved --> Draft: Edited after approval
  Published --> Draft: New revision started (published version stays live)
  Published --> Archived: ContentAdmin archives
  Archived --> Draft: Restore
```

- The workflow runs **per locale variant**. ES can be published while EN is in review.
- Editing a published item creates a **new working revision**, and the live revision stays live until the new one is published.
- **Self-approval is forbidden** (separation of duties).
- **Light-weight mode** (configurable per type): Tips may skip the formal *Approved* state (Reviewer approves = publish) to keep short-form velocity high.
- Every transition emits a domain event → audit log, notifications, search/embedding indexing and cache invalidation.

## 4. Versioning

- Revisions are immutable snapshots (body + metadata), with an author and change note.
- Diff view between any two revisions, plus restore (which creates a new revision; history is never rewritten).
- Courses publish a **structure snapshot**. Enrollments bind to the snapshot, and learners on an older snapshot can finish it or are offered an "update to latest" with progress mapping.
- Quiz questions are versioned. Attempts reference the question version they answered.

## 5. Bilingual authoring flow

1. Author writes in their source locale (either language).
2. The editor shows locale tabs with a translation-status badge.
3. (R2) "Generate translation draft" with the AI produces a *Draft* in the other locale, preserving code blocks, directives and links. The draft is marked machine-assisted and must be reviewed by a human.
4. Content Admin dashboard: matrix of items × locales × status, showing gaps and outdated translations.

## 6. Media

Blob Storage, organized by item. Image variants are generated (AVIF/WebP, widths 480/960/1600). Alt text is required per locale (publish is blocked without it).
Uploads are validated for type, size and malware scanning (Defender for Storage, cost permitting).

## 7. Initial content plan (needed before launch, Q-03)

Content, not code, is likely the critical path to launch; there is no existing content (Q-03) and the team is 2 authors + 1 reviewer.
Proposed minimum for MVP, aligned to the launch technologies (Q-06): **2 learning paths (Data Engineering on Fabric/Databricks; AI for .NET developers),
4 courses (≈ 40 lessons), 6 labs (at least 3 in-browser SQL/Python, the rest guided), 30 tips, 15 articles**, all in es-419 and en. Volume to be confirmed against author availability (F-04). That is roughly 300–450 hours of authoring and review, depending on existing material.
