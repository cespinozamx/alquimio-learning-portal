# 05 — User Personas & RBAC Model

> Draft v0.1 · Phase 0 · [Index](README.md)
> Personas are **hypotheses** built from the brief. They must be validated with 5–8 interviews (Q-07) before UX work in Phase 2.

## 1. Key finding: roles ≠ personas

Of the 8 requested personas, **4 are operator roles** (Platform Admin, Content Admin, Author, and implicitly Reviewer) and
**4 are learner segments** (Developer, Data Engineer, Cloud Architect, Beginner), plus the generic Professional Learner.
Learner segments share **one role** (`Learner`) and differ only in **profile data** (interests, level, goals) that drives
recommendations and mentor tone. Modelling them as separate roles would add authorization complexity with no benefit.

## 2. Personas

### 2.1 Platform Administrator, "Lucía"
- **Goals:** platform is secure, available and within budget; users and roles are managed correctly.
- **Needs:** user/role admin, audit log, feature flags, health and cost dashboards.
- **Permissions:** all administrative functions; **cannot** publish content without the Content Admin role (separation of duties).
- **Main activities:** assign roles, review audit events, toggle features, respond to alerts, handle data-subject requests.
- **Pain points:** opaque systems, manual role changes, surprise cloud bills.
- **Expected experience:** a quiet, dense admin console. Everything is traceable and nothing is magical.

### 2.2 Content Administrator, "Marco"
- **Goals:** a consistent, high-quality bilingual catalog published on schedule.
- **Needs:** editorial dashboard (status by item × locale), taxonomy management, approval queue, translation gaps report.
- **Permissions:** manage taxonomy, approve/publish/archive any content, assign reviewers, manage badges and XP rules.
- **Main activities:** plan the editorial calendar, review and approve, fix metadata, track translation parity.
- **Pain points:** untracked translation drift; content published without review.
- **Expected experience:** kanban/table views of the pipeline and a clear "what's blocked" signal.

### 2.3 Technical Author / Instructor, "Diego"
- **Goals:** write excellent technical content quickly; get credit; see impact.
- **Needs:** a fast Markdown editor with live preview, code blocks, diagrams, media upload, lab-step builder, quiz builder, revision history, author analytics.
- **Permissions:** create/edit own drafts; submit for review; view own analytics. Optionally `Reviewer` on others' content.
- **Main activities:** draft → self-preview in both locales → submit → respond to review → see performance.
- **Pain points:** clunky WYSIWYG editors that mangle code; maintaining two language versions by hand.
- **Expected experience:** feels like writing in a good IDE/Markdown tool, with AI-assisted translation drafts (R2).

### 2.4 Professional Learner, "Andrea" (umbrella learner persona)
- **Goals:** stay current; earn credentials that matter; learn efficiently around a full-time job.
- **Needs:** clear paths, realistic time estimates, resume anywhere, certificates, practical labs.
- **Permissions:** `Learner`.
- **Journey (summary):** discovers an article via search → reads → mentor suggests related path → registers → onboarding (interests/level) → enrolls → lessons + quiz → guided lab → certificate → shares on LinkedIn.
- **Pain points:** courses padded with filler; no practice; English-only advanced content.
- **Expected experience:** respectful of time, focused, and premium.

### 2.5 Developer, "Sam" (segment of Learner)
- Wants copy-paste-ready snippets, troubleshooting tips, and code-first labs. Uses Tips & Tricks and search heavily; values dark mode and keyboard navigation.
- Pain: verbose explanations before the code. Experience: code first, explanation on demand ("why it works").

### 2.6 Data Engineer, "Priya" (segment of Learner)
- Wants pipeline patterns, SQL/Spark/lakehouse labs with sample datasets, and performance comparisons.
- Pain: labs that need costly cloud setups. Experience: downloadable datasets, in-browser SQL (R2), cost notes in labs.

### 2.7 Cloud Architect, "Tomás" (segment of Learner)
- Wants architecture patterns, decision trade-offs, reference architectures, diagrams, and well-architected reviews.
- Pain: shallow "click here" tutorials. Experience: deep-dive articles, architecture exercises (design → compare to reference solution), Mermaid/C4 diagrams.

### 2.8 Beginner / Technology Enthusiast, "Valeria" (segment of Learner)
- Wants a guided starting point, plain-language explanations in Spanish, and encouragement.
- Pain: jargon, not knowing where to start, intimidation. Experience: mentor-led onboarding, "Fundamentals" paths, glossary tooltips, gentle gamification.

## 3. RBAC authorization model

### 3.1 Roles

| Role | Assigned by | MFA | Description |
|------|-------------|-----|-------------|
| `Anonymous` | — | — | Unauthenticated visitor |
| `Learner` | Self (registration) | Optional | Default authenticated role |
| `Author` | Content Admin | Required | Creates/edits own content |
| `Reviewer` | Content Admin | Required | Reviews and comments on submitted content (cannot publish) |
| `ContentAdmin` | Platform Admin | Required | Full editorial control and taxonomy |
| `PlatformAdmin` | Platform Admin (min. 2 holders) | Required | Users, roles, configuration; no publishing |
| `OrgManager` (R3) | Platform Admin | Required | Manages seats and reports for one organization |

Roles are additive. Authorization is **policy-based** (ASP.NET Core authorization policies) combining role +
resource ownership + content state (e.g., *an Author may edit an item only if they are its author and the
locale variant is in Draft*).

### 3.2 Permission matrix (MVP)

| Permission | Anon | Learner | Author | Reviewer | ContentAdmin | PlatformAdmin |
|---|:-:|:-:|:-:|:-:|:-:|:-:|
| Read published public content | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Enroll, track progress, take quizzes, labs | — | ✅ | ✅ | ✅ | ✅ | ✅ |
| Bookmark / feedback / mentor | — | ✅ | ✅ | ✅ | ✅ | ✅ |
| Create content draft | — | — | ✅ | — | ✅ | — |
| Edit own draft | — | — | ✅ | — | ✅ | — |
| Edit any draft | — | — | — | — | ✅ | — |
| Submit for review | — | — | ✅ (own) | — | ✅ | — |
| Comment in review / request changes | — | — | — | ✅ | ✅ | — |
| Approve & publish / unpublish / archive | — | — | — | — | ✅ | — |
| Manage taxonomy, badges, XP rules | — | — | — | — | ✅ | — |
| Manage users & roles | — | — | — | — | — | ✅ |
| Feature flags, system settings | — | — | — | — | — | ✅ |
| View audit log | — | — | — | — | own scope | ✅ |
| View platform analytics | — | — | own content | — | ✅ | ✅ |

**Separation of duties:** nobody can approve their own submission (enforced even for ContentAdmin when they are the author).
