# 01 — Product Vision · Alquimio Learning Platform

> Draft v0.1 · Phase 0 · [Index](README.md)

## 1. Vision statement

**Alquimio Learning Platform transforms technical knowledge into practical experience.** It is a bilingual (ES/EN)
learning platform where professionals and newcomers learn a technology, practice it in guided labs,
solve real problems with focused tips and deep-dive articles, and are guided throughout by
*Alquimio*, an original AI mentor.

**Tagline:** *Transform Knowledge into Experience.* · ES: *Transforma el conocimiento en experiencia.*

## 2. The problem

| Problem observed in the market | Consequence for learners |
|---|---|
| Technical content is fragmented across blogs, docs, videos and courses | Learners spend time curating instead of learning |
| Most quality technical content is English-first; Spanish content is often translated late or poorly | Spanish-speaking professionals face a language barrier on advanced topics |
| Courses teach concepts but rarely make learners *do* the work | Low knowledge retention and weak job-readiness |
| Generic AI chatbots answer confidently without grounding | Learners can't tell trustworthy guidance from hallucination |
| Gamified platforms often feel juvenile | Senior professionals disengage |

## 3. Value proposition

For **technology professionals and aspiring technologists in Spanish- and English-speaking markets**
who need to build practical, current skills, **Alquimio Learning Platform** is a learning platform that **joins
structured courses, hands-on labs and quick-reference knowledge in one bilingual experience, with a
mentor whose answers are grounded in curated content.** Unlike MOOCs or generic video platforms, the
learning loop (*learn → practice → validate → apply*) is the product, and both languages are
first-class from day one.

## 4. Product pillars

| Pillar | What it means in practice |
|---|---|
| **Learning by doing** | Every course ends in practice: a lab, challenge or exercise with validation |
| **Bilingual by design** | ES and EN are equal citizens in UI, content metadata, search, SEO and the mentor |
| **Grounded AI mentoring** | The mentor answers from approved platform content, cites its sources, and says when it doesn't know |
| **Premium, professional identity** | A distinctive "modern alchemy" visual language, with restrained motion and accessible, content-first layouts |
| **Content-driven, modular platform** | One content core serves Academy, Labs, Tips and Articles; new formats are added as modules |

## 5. Functional domains

1. **Training Academy**: learning paths, courses, modules, lessons, assessments, progress, certificates.
2. **Interactive Labs**: guided, validated hands-on exercises, with execution models that evolve over time.
3. **Tips & Tricks**: short, searchable, actionable technical recommendations.
4. **Technical Articles**: long-form deep dives, patterns, comparisons, reference guides.
5. **Alquimio Mentor**: an original avatar that evolves from contextual guide to grounded AI mentor to voice.
6. **Gamification & Learning Journey**: XP, levels, badges, streaks and a personal dashboard, all in a professional register.
7. **Content Management** (enabling domain): bilingual authoring, review workflow, versioning.
8. **Identity & Platform** (enabling domain): accounts, RBAC, i18n, notifications, administration.

## 6. Success measures (proposed, to validate in D-01)

| Outcome | Leading indicator | Target (12 months after MVP launch, assumption) |
|---|---|---|
| Learners reach practical skill | Lab completion rate among course starters | ≥ 35 % |
| Content is discoverable | Organic search sessions / month | Baseline at launch, +15 % MoM in first 6 months |
| Bilingual parity | Share of published items available in both languages | ≥ 80 % |
| Mentor is trustworthy (L3) | Answers with ≥1 valid citation; thumbs-up rate | ≥ 95 %; ≥ 80 % |
| Engagement without gimmicks | 4-week retention of registered learners | ≥ 25 % |

## 7. Non-goals (for the MVP and first year, unless approved otherwise)

- A marketplace of third-party instructors with revenue sharing.
- Live classes or video conferencing.
- Native mobile apps **in the MVP**. The MVP web app is responsive and PWA-capable; a **React Native (Expo) app ships in R2** (D-03, D-03a = B, [doc 25](25_DECISION_LOG.md)).
- Server-side execution of learner code (in-browser execution is in the MVP per D-08; it runs on the learner's device).
- Users under 18 (Q-15).
- Languages beyond ES/EN (the architecture will allow more locales).

## 8. Guiding principles for decisions

1. **Learner value before platform breadth.** Ship a coherent learn→practice loop before adding modules.
2. **Buy or adopt commodity capabilities, build differentiators.** Identity, email, video hosting and
   search are commodities; the learning model, bilingual content model, labs and mentor are differentiators.
3. **Cost scales with usage.** Prefer consumption-priced, scale-to-zero services until traffic justifies reserved capacity.
4. **Security and accessibility are acceptance criteria**, not a final phase.
