# 03 — Functional Requirements

> Draft v0.1 · Phase 0 · [Index](README.md)
> Release tags: **MVP** = first public release · **R2/R3** = later releases (doc 20) · **[A]** = assumption.
> Every user-facing string and content field listed here is localized ES/EN unless stated otherwise (NFR-I18N).

## IAM — Identity, Accounts & Access

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-IAM-01 | Visitors can register and sign in with email (passwordless or password) and social providers **GitHub (required, Q-09)**, Google and Microsoft | BR-03 | MVP |
| FR-IAM-02 | Users choose a preferred language at sign-up; it drives UI, emails and mentor language and can be changed at any time | BR-01 | MVP |
| FR-IAM-03 | Users manage profile (display name, avatar, technologies of interest, experience level, public-profile toggle) | BR-03 | MVP |
| FR-IAM-04 | Users can request export and deletion of their account and personal data. **MVP: request form + admin-assisted processing (Q-16); R2: automated** | BR-09 | MVP (manual) |
| FR-IAM-05 | Platform Administrators assign and revoke roles (RBAC model in doc 05 §3); every change is audited | BR-04 | MVP |
| FR-IAM-06 | Consent capture for terms, privacy policy and optional marketing email | BR-09 | MVP |
| FR-IAM-08 | Sign-up requires attestation of being 18 or older; terms state the age policy (Q-15) | BR-09 | MVP |
| FR-IAM-07 | Organizations / teams with seat assignment and SSO | BR-10 | R3 (D-01) |

## CMS — Content Management (details in doc 14)

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-CMS-01 | Authors create content items of type Article, Tip, Course, Module, Lesson, Lab, Learning Path, Quiz | BR-04 | MVP |
| FR-CMS-02 | Each item has per-locale variants (ES, EN) with independent status and a translation-status indicator (missing / draft / outdated / current) | BR-01 | MVP |
| FR-CMS-03 | Workflow: Draft → In Review → Approved → Published → Archived, with role-gated transitions and reviewer comments | BR-04 | MVP |
| FR-CMS-04 | Every save creates an immutable revision; authors can diff and restore revisions | BR-04 | MVP |
| FR-CMS-05 | Markdown body with an allowlisted set of rich components (callout, code block with copy, tabs, diagram via Mermaid, image, video embed, quiz embed, lab step) | BR-04 | MVP |
| FR-CMS-06 | Media library: upload images/attachments with alt text per locale; automatic image resizing | BR-04 | MVP |
| FR-CMS-07 | Taxonomy management: categories, technology tags, difficulty levels, controlled vocabularies localized | BR-01 | MVP |
| FR-CMS-08 | Scheduled publication and unpublish | BR-04 | R2 |
| FR-CMS-09 | Preview of any revision in both themes and both locales before publishing | BR-04 | MVP |
| FR-CMS-10 | AI-assisted translation draft (ES↔EN) that always lands as *Draft* requiring human review | BR-01 | R2 |
| FR-CMS-11 | Related-content links (manual) and suggestions (automatic, by tags/embeddings) | BR-01 | MVP manual / R2 auto |

## ACD — Training Academy

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-ACD-01 | Public catalog of learning paths and courses filterable by technology, level, duration, language availability | BR-02 | MVP |
| FR-ACD-02 | Course structure: Course → Modules → Lessons; each with learning objectives, prerequisites, level, estimated duration | BR-01 | MVP |
| FR-ACD-03 | Lesson types: reading, video (**YouTube**, privacy-enhanced embed behind consent, Q-17), quiz, lab reference | BR-01 | MVP |
| FR-ACD-04 | Enrollment (free in MVP) and per-lesson progress tracking; resume where you left off | BR-03 | MVP |
| FR-ACD-05 | Quizzes: single/multiple choice, true/false, ordering; configurable pass mark; explanations per answer; attempt history | BR-03 | MVP |
| FR-ACD-06 | Course completion rules (all required lessons + quizzes passed + required lab completed) | BR-03 | MVP |
| FR-ACD-07 | Completion certificate (PDF + public verification page with unique ID) | BR-11 | MVP |
| FR-ACD-08 | Learning paths: ordered sequence of courses with path-level completion | BR-01 | MVP |
| FR-ACD-09 | Prerequisite enforcement: soft (warning) by default, hard (locked) optionally per course | BR-03 | R2 |
| FR-ACD-10 | Open Badges 3.0–compatible credentials | BR-11 | R3 |

## LAB — Interactive Labs (execution models in doc 10 §5, ADR-008)

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-LAB-01 | Lab definition: objectives, prerequisites, environment requirements, ordered steps with instructions, hints, expected results | BR-05 | MVP |
| FR-LAB-02 | **Guided labs (model L0)**: learner performs steps in their own environment; each step has checkpoints (quiz, expected-output match, or self-attestation). **Labs that count toward a certificate must include at least one non-self-attested checkpoint** to protect certificate credibility | BR-05 | MVP |
| FR-LAB-03 | Step-level progress and lab completion tracking; completion feeds course completion | BR-03 | MVP |
| FR-LAB-04 | Downloadable starter assets (repos, scripts, datasets) from object storage or linked Git repositories | BR-05 | MVP |
| FR-LAB-05 | **In-browser sandboxes (model L1)**: code editor + client-side runtime with automated test validation. **Moved to MVP by D-08.** MVP runtimes: **SQL (DuckDB-WASM) and Python (Pyodide), approved D-08a** | BR-05 | **MVP** |
| FR-LAB-06 | **Ephemeral server sandboxes (model L2)**: isolated, time-boxed containers for languages/tools that can't run in-browser | BR-05 | R3 |
| FR-LAB-07 | **Cloud labs (model L3)**: validation against a learner's own cloud subscription via read-only checks, or provisioned sandbox subscriptions | BR-05 | R3+ (decision later) |
| FR-LAB-08 | Mentor lab assistance: contextual hints for the current step (L1 scripted, L3 grounded AI) | BR-06 | MVP scripted |

## TIP — Tips & Tricks

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-TIP-01 | Short-form item: problem, solution, snippet(s), "why it works", technology tags, difficulty, related items | BR-01 | MVP |
| FR-TIP-02 | Browse by technology / category (best practice, productivity, troubleshooting, snippet, mini-tutorial) and difficulty | BR-02 | MVP |
| FR-TIP-03 | Copy-to-clipboard code blocks with language label | BR-01 | MVP |
| FR-TIP-04 | Learners can bookmark tips and mark "this helped" | BR-03 | MVP |

## ART — Technical Articles

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-ART-01 | Long-form articles with table of contents, reading time, code, diagrams, images | BR-01 | MVP |
| FR-ART-02 | Article types: deep dive, architecture pattern, tutorial, comparison, reference guide, documentation | BR-01 | MVP |
| FR-ART-03 | Author profile pages (bio per locale, links, list of authored content) | BR-04 | MVP |
| FR-ART-04 | Full-text search across articles, tips, courses (per locale), with filters (type, technology, difficulty) | BR-02 | MVP |
| FR-ART-05 | Related content block (manual in MVP, semantic in R2) | BR-01 | MVP |
| FR-ART-06 | SEO: canonical URLs per locale, `hreflang`, Open Graph, structured data (Article, Course, HowTo) and sitemap | BR-02 | MVP |
| FR-ART-07 | Reader feedback (helpful / not helpful + optional comment to editors). Public comments are out of scope for MVP (moderation cost) | BR-12 | MVP |

## MEN — Alquimio Mentor (details in doc 13)

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-MEN-01 | **L1**: animated avatar with state machine (idle, greet, explain, think, celebrate, hint) and contextual, scripted messages in user's locale | BR-06 | MVP |
| FR-MEN-02 | L1 onboarding flow: interests and level → recommended first path | BR-06 | MVP |
| FR-MEN-03 | L1 progress-based messages (milestones, "welcome back" after inactivity, "next step" suggestion) driven by rules. Streak nudges arrive with FR-GAM-05 in R2 | BR-06/07 | MVP |
| FR-MEN-04 | Avatar can be minimized/muted; respects reduced-motion; never blocks content | NFR-A11Y | MVP |
| FR-MEN-05 | **L2**: conversational assistant scoped to learning topics, with guardrails, rate limits and per-user quotas | BR-06 | R2 |
| FR-MEN-06 | **L3**: retrieval-augmented answers from published platform content, with citations linking to source items, page-context awareness (current lesson/lab step) | BR-06 | R2 |
| FR-MEN-07 | Feedback on every answer (helpful / not / report) routed to an evaluation queue | BR-12 | R2 |
| FR-MEN-08 | **L4**: voice input/output (ES/EN) | BR-06 | R3+ |

## GAM — Gamification & Learning Journey

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-GAM-01 | Personal dashboard: in-progress items, completed items, next recommended step, time invested | BR-03 | MVP |
| FR-GAM-02 | Experience points (XP) awarded by configurable rules for meaningful actions (lesson, quiz passed, lab completed) and not for page views | BR-07 | MVP |
| FR-GAM-03 | Levels derived from XP with professional naming (e.g., Apprentice → Practitioner → Adept → Expert → Master Alchemist) localized | BR-07 | MVP |
| FR-GAM-04 | Achievement badges (completion, mastery, consistency) with criteria defined by Content Admin | BR-07 | MVP (small set) |
| FR-GAM-05 | Learning streaks (weekly by default, to avoid daily-pressure anti-patterns), with grace days | BR-07 | R2 |
| FR-GAM-06 | Leaderboards: opt-in only, scoped (per path / per month), with no global "all-time" shaming | BR-07 | R2 |
| FR-GAM-07 | Recommendations: rules-based in MVP (path order, tags, level); behavioural/semantic in R2 | BR-03 | MVP rules |

## PLT — Platform & Administration

| ID | Requirement | Source | Release |
|----|-------------|--------|---------|
| FR-PLT-01 | Locale-prefixed routing (`/es/…`, `/en/…`) with language switcher that maps to the equivalent page | BR-01 | MVP |
| FR-PLT-02 | Dark and light themes, defaulting to system preference, persisted per user | BR-01 | MVP |
| FR-PLT-03 | Transactional email (verification, certificate issued) localized | BR-03 | MVP |
| FR-PLT-04 | In-app notifications (review requested, content approved, badge earned) | BR-04/07 | MVP basic |
| FR-PLT-05 | Admin dashboard: content status overview, audit log viewer (user/role administration is FR-IAM-05) | BR-04/12 | MVP |
| FR-PLT-06 | Analytics: content views, funnel (visit → register → enroll → complete) **and retention (week-1/week-4 return)**, with privacy-respecting tooling | BR-12 | MVP basic |
| FR-PLT-07 | Feature flags to ship modules dark and enable per environment/role | BR-08 | MVP |
| FR-PLT-09 | Re-engagement email ("continue where you left off") after N days of inactivity, consent-based, localized | BR-03 | MVP |
| FR-PLT-10 | Sign-up abuse protection (bot challenge, rate limits, disposable-email heuristics) | BR-08 | MVP |
| FR-PLT-08 | Static/legal pages (about, terms, privacy, accessibility statement) in both locales | BR-09 | MVP |
