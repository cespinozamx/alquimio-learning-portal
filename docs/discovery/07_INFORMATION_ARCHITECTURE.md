# 07 — Information Architecture

> Draft v0.1 · Phase 0 · [Index](README.md)

## 1. Principles

1. **Locale is the first URL segment.** `/es/...` and `/en/...`, with slugs localized per item (`/es/articulos/patron-outbox`, `/en/articles/outbox-pattern`).
2. **Three ways in:** *browse by format* (Academy, Labs, Tips, Articles), *browse by technology* (topic hubs), *search*. Topic hubs tie the formats together.
3. **Every content page answers "what next?"** with related items, the next lesson, and a mentor suggestion.
4. **Learner space is separate from public space** (`/me`), and authoring is separate again (`/studio`).

## 2. Sitemap

```mermaid
flowchart TB
  Home["/{locale} Home"]
  Home --> Academy["/academy"]
  Academy --> Paths["/academy/paths/{slug}"]
  Academy --> Course["/academy/courses/{slug}"]
  Course --> Lesson["/academy/courses/{slug}/{lesson}"]
  Home --> Labs["/labs"] --> Lab["/labs/{slug}"] --> Step["/labs/{slug}/steps/{n}"]
  Home --> Tips["/tips"] --> Tip["/tips/{slug}"]
  Home --> Articles["/articles"] --> Article["/articles/{slug}"]
  Home --> Topics["/topics/{technology}  (hub: all formats)"]
  Home --> Search["/search?q="]
  Home --> Authors["/authors/{slug}"]
  Home --> Verify["/certificates/{id}  (public verification)"]
  Home --> Me["/me (auth)"]
  Me --> Dash["/me/dashboard"]
  Me --> Learning["/me/learning"]
  Me --> Achievements["/me/achievements"]
  Me --> Bookmarks["/me/bookmarks"]
  Me --> Settings["/me/settings (profile, language, theme, privacy)"]
  Home --> Studio["/studio (Author+)"]
  Studio --> SContent["/studio/content"]
  Studio --> SReview["/studio/review"]
  Studio --> SMedia["/studio/media"]
  Studio --> STax["/studio/taxonomy (ContentAdmin)"]
  Home --> Admin["/admin (PlatformAdmin)"]
  Admin --> AUsers["/admin/users"]
  Admin --> AAudit["/admin/audit"]
  Admin --> AFlags["/admin/features"]
```

## 3. Global navigation

| Zone | Items |
|---|---|
| **Primary nav (top bar)** | Academy · Labs · Tips & Tricks · Articles · Topics ▾ (mega-menu by technology) |
| **Utilities (right)** | Search (⌘K / Ctrl+K command palette) · Language ES/EN · Theme · Sign in / Avatar menu |
| **Avatar menu (auth)** | Dashboard · My learning · Achievements · Bookmarks · Settings · Studio (if Author+) · Admin (if PlatformAdmin) · Sign out |
| **Mentor** | Floating, dockable Alquimio button (bottom-right); panel slides in; never covers primary content on mobile (bottom sheet) |
| **Footer** | About · Authors · Accessibility statement · Privacy · Terms · Contact · Language |
| **Mobile** | Top bar with hamburger → full-screen nav; bottom sheet for mentor; sticky "continue learning" bar inside courses |

## 4. Taxonomy (controlled vocabularies, all localized)

| Facet | Values (initial, editable by Content Admin) |
|---|---|
| Content type | Course, Learning Path, Lesson, Lab, Tip, Article |
| Article subtype | Deep dive, Architecture pattern, Tutorial, Comparison, Reference guide, Documentation, Troubleshooting |
| Tip category | Best practice, Snippet, Productivity, Troubleshooting, Mini-tutorial |
| Technology (hierarchical), **launch set from Q-06** | Data Engineering (SQL, Python, pipelines, lakehouse) · Microsoft Fabric · Azure Databricks · AI (GenAI, RAG, ML basics) · .NET (C#, ASP.NET Core) · DevOps (Git, CI/CD, IaC) · Agile Process (Scrum, Kanban) |
| Difficulty | Beginner, Intermediate, Advanced, Expert |
| Duration | Derived from estimated minutes (buckets: < 10 min, 10–30, 30–60, 1–3 h, 3 h+) |
| Language availability | ES, EN, Both |

## 5. Search model

- Per-locale index; query in the UI locale first, with an option to include the other language.
- Facets: type, technology, difficulty, duration, language availability.
- MVP: database full-text search (ADR-006). Upgrade path to a dedicated search service with hybrid (keyword + vector) ranking in R2, shared with mentor retrieval.
