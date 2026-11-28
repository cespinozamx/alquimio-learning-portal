# 08 — UX/UI Design Strategy (initial direction)

> Draft v0.1 · Phase 0 · [Index](README.md)
> This sets the **direction**. The full token set, component specs and Figma library are Phase 2 deliverables
> (doc 09 DESIGN_SYSTEM), after brand direction **D-09** is approved.

## 1. Brand identity: "Modern Alchemy"

**Concept:** alchemy was the original discipline of *turning knowledge into transformation* through
experiment, which is a direct metaphor for "learning by doing". The brand borrows its **geometry** (circles,
triangles, hexagons, transmutation glyphs), **materials** (glass, light, gold leaf) and **ritual of progress**
(stages of the Magnum Opus as level names), and expresses them through a contemporary, engineering-grade UI.

**Personality:** wise, precise, encouraging, quietly magical. The brand is never childish, never mystical-for-its-own-sake.

**Voice & tone (ES/EN):** clear and direct, second person (tú / you), technically exact, with a light touch of
wonder in mentor moments only. Spanish copy is **written**, not translated, and reviewed by a native editor.
Variant: **neutral Latin-American Spanish (es-419), confirmed (Q-04)**.

**Brand moments vs. working surfaces:** magic lives in onboarding, achievements, certificates, empty
states and the mentor. Reading, coding and lab surfaces stay calm and high-contrast.

## 2. Color palette (proposed; contrast ratios computed against WCAG 2.x formula)

| Token | Dark theme | Light theme | Use |
|---|---|---|---|
| `bg/base` | Deep Navy `#0B1426` | Mist `#F7F8FB` | Page background |
| `bg/surface` | `#111C33` | `#FFFFFF` | Cards, panels |
| `bg/raised` | `#1A2747` | `#EEF1F7` | Popovers, code blocks |
| `text/primary` | `#E6EAF2` | `#0B1426` | Body text |
| `text/muted` | `#9AA6BF` | `#4A5670` | Secondary text |
| `brand/primary` (Electric Blue) | `#2F7BFF` (4.7:1 on base ✓ text) | `#1F5FD6` (5.7:1 on white ✓ text) | Links, primary actions |
| `brand/arcane` (Magical Purple) | `#7C4DFF` (3.8:1 → UI/large text only) | `#6A3DE8` | Mentor, AI features, highlights |
| `brand/gold` (Accent) | `#E3B341` (9.5:1 on base ✓) | `#9A6B00` (4.7:1 on white ✓) | Achievements, certificates, small accents (≤ 5 % of surface) |
| `state/success · warning · danger · info` | defined in Phase 2 | defined in Phase 2 | Feedback |

Rules: gold is never used for body text in light theme at the bright value. Purple is reserved for
AI/mentor surfaces so users learn "purple = Alquimio is speaking". All final pairs are verified by an automated contrast test on tokens (NFR-A11Y-04).

## 3. Typography (two candidate directions, choose in D-09)

| Role | Direction A, "Modern Alchemist" (recommended) | Direction B, "Pure Tech" |
|---|---|---|
| Display (hero, certificates, level-ups) | **Fraunces** (variable serif, OFL), used sparingly | **Space Grotesk** |
| Headings & UI | **Inter** | **Space Grotesk / Inter** |
| Body | **Inter** (16–18 px, 1.6 line height for reading) | Inter |
| Code | **JetBrains Mono** (ligatures off by default) | JetBrains Mono |

All candidates are open-licensed, self-hostable (no third-party font CDN, which is good for privacy and CSP) and cover Spanish diacritics.
A modular scale of 1.25 is used, with a reading measure of 65–75 characters for articles.

## 4. Iconography & illustration

- UI icons: **Lucide** (ISC licence, consistent 1.5 px stroke), plus a small **custom glyph set** for brand concepts
  (flask = labs, transmutation circle = learning path, spark = tip, scroll = article, crucible = mentor).
- Technology logos only where licences permit, shown as monochrome by default.
- Illustration: geometric line art with glow, built from the same glyph geometry.

## 5. Layout, motion & responsiveness

- **Grid:** 12-column, max content width 1280 px, reading column ≤ 720 px. Spacing scale on a 4 px base.
- **Cards:** subtle 1 px border plus inner glow on hover in dark mode; a "glass" effect only on overlays (with an opaque fallback).
- **Motion:** 150–250 ms ease-out for UI; 400–600 ms for celebratory brand moments; everything is disabled under `prefers-reduced-motion`.
- **Breakpoints:** 360 / 768 / 1024 / 1280 / 1536. Mobile-first. Lab and lesson views switch from side-by-side (≥ 1024) to stacked tabs.

## 6. Alquimio, the Mentor avatar (original character concept)

**Archetype guardrails (to stay clearly original):** no pointed hat, no long white beard, no staff-and-robe
silhouette associated with famous fictional wizards. The design is commissioned from an illustrator under a
work-for-hire agreement with full IP assignment, and a trademark/likeness check is done before launch (R-09).

**Concept:** *Alquimio* is an ageless **modern alchemist** (gender presentation is a design decision for D-09) wearing
a deep-navy hooded mantle with fine gold geometric embroidery that resembles both constellations and circuit traces,
with calm, attentive eyes. Alquimio carries **the Crucible**, a floating hexagonal glass flask whose inner light is the avatar's main expressive
channel:

| State | Crucible / pose | Trigger |
|---|---|---|
| Idle | Slow blue shimmer | Default |
| Greeting | Raises crucible, light brightens | Session start, onboarding |
| Explaining | Purple glow, glyphs orbit | Mentor message open |
| Thinking | Particles swirl (L2+) | Awaiting AI response |
| Hint | Points; single gold spark | Lab step stuck > N min |
| Celebrating | Gold burst, brief | Lesson/lab/course completion, badge |
| Concerned | Dimmed amber | Errors, failed validation (supportive copy) |

**Implementation direction:** vector character built as a **Rive** state machine (small runtime, interactive states),
with a static SVG fallback and reduced-motion variant. A compact "crucible-only" icon version is used in the mentor button.

**Interaction patterns:**
1. Docked button (bottom-right) → slide-in panel (desktop) / bottom sheet (mobile).
2. Contextual nudge: a small speech bubble near the button that appears at most once per page, can be dismissed, and is rate-limited.
3. The mentor never auto-opens over content, except during first-run onboarding (skippable).
4. Every mentor message is plain text in the DOM, announced via an `aria-live="polite"` region, and fully keyboard-reachable.
5. User controls: mute nudges, hide avatar (crucible-only), turn animation off.

## 7. Key screens (to be wireframed in Phase 2)

Home · Topic hub · Course overview · Lesson player · Lab runner (instructions + checkpoints) · Tip · Article ·
Search · Learner dashboard · Achievements · Certificate & verification page · Onboarding with mentor ·
Studio editor (split Markdown/preview, locale tabs) · Review queue · Admin users/audit.

## 8. ECC support for this track

`ecc:a11y-architect` (WCAG 2.2 review of tokens and components), `ecc:design-system` / `ecc:frontend-design-direction`
skills, `/ui-canvas` and `/gan-design` for iterated visual prototypes, and `ecc:frontend-a11y` checks.
