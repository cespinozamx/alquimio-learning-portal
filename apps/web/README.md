# @alquimio/web — web app and BFF

**Purpose:** the Next.js web app and Backend-for-Frontend (ADR-003, ADR-014). Today it is the **app shell** (ST-1.24):
es-419 / en routing, language switcher, system / light / dark themes, layout and the "hello learner" page. BFF auth arrives in ST-1.15.

## Commands (from the repository root)

```bash
npm install                 # npm workspaces (R-4); exact versions, no registry URLs in the lockfile (.npmrc)
npm run lint                # ESLint (Next.js core-web-vitals + TypeScript + i18n rules), 0 warnings allowed
npm run typecheck           # tsc, strict (tsconfig.base.json)
npm run test                # Vitest (jsdom) + Testing Library
npm run format:check        # Prettier
npm run dev -w @alquimio/web        # http://localhost:3000 → redirects to /es or /en
npm run build -w @alquimio/web      # static pages for both locales (SSG)
npm run test:e2e -w @alquimio/web   # Playwright against next build + next start (port 3100)
```

First E2E run on a machine: `npx -w @alquimio/web playwright install chromium`.

## Routing and i18n (doc 07 §1, NFR-I18N-02/03)

| Topic | Implementation |
|---|---|
| Locales | `src/i18n/routing.ts`: internal BCP 47 locales `es-419` (default) and `en`; URL prefixes `/es` and `/en` (`localePrefix: always`) |
| Localized slugs | `pathnames` in `routing.ts` (e.g. `/about` → `/es/acerca-de`, `/en/about`); always navigate with `Link` / `usePathname` from `src/i18n/navigation.ts` |
| Negotiation | `src/proxy.ts` (Next.js 16 proxy): `/` → locale cookie or `Accept-Language`; also sends `Link` hreflang headers |
| Messages | `messages/es-419.json`, `messages/en.json`; `src/i18n/messages.test.ts` fails on a missing or empty key |
| SEO | `src/i18n/page-metadata.ts`: localized title/description, canonical and hreflang alternates (+ `x-default`); `SITE_URL` sets absolute URLs |
| Add a page | add its `pathnames` entry, a `src/app/[locale]/<route>/page.tsx` with `setRequestLocale` and `pageMetadata`, and its messages in both catalogs |

## Themes (FR-PLT-02, doc 08 §2)

`system` follows `prefers-color-scheme`; `light` / `dark` set `<html data-theme>` and are stored in `localStorage` (`alquimio-theme`).
Tokens in `src/app/globals.css` use `light-dark()`. A fixed inline script in `<head>` (`THEME_BOOTSTRAP_SCRIPT`) applies a stored theme before
the first paint; ST-1.25 allows it in the CSP by hash. Fonts use the system stack until the typography direction (D-09).

## i18n lint rules (NFR-I18N-01, CLAUDE.md rule 7)

| Rule | Blocks |
|---|---|
| `react/jsx-no-literals` (`noStrings`, `ignoreProps`) | Text in JSX children: `<h1>Hola</h1>`, `<h1>{'Hola'}</h1>` |
| `no-restricted-syntax` (attributes) | Literal text in attributes people read (`alt`, `title`, `placeholder`, `aria-label`, `aria-description`, `aria-placeholder`, `aria-roledescription`, `aria-valuetext`): `"x"`, `{'x'}`, template literals, `{c ? 'a' : 'b'}`, `{'a' + b}` |
| `no-restricted-syntax` (children) | Text chosen or built in children: `{c ? 'a' : 'b'}`, `{x ?? 'a'}`, `{x || 'a'}`, `{'a' + b}` |

Non-text props (`className`, `href`, `type`) and conditions (`kind === 'admin'`) may use literals. **Known limits:** ternaries nested more than one level and `createElement` calls in `.ts` files are not checked. The rules are tested in `src/lint/i18n-lint-rules.test.ts`.

## Public contracts

| Export | Purpose |
|---|---|
| `components/skip-link` → `SkipLink({ targetId, label })` | Skip-to-content link (WCAG 2.2 SC 2.4.1); `label` comes already translated |
| `components/theme/theme-select` → `ThemeSelect({ labels })` | Native select for system / light / dark; labels already translated |
| `components/shell/language-switcher` → `LanguageSwitcher()` | Links to the same page in every locale (autonyms with `lang`, `aria-current`) |
| `i18n/navigation` → `Link`, `usePathname`, `getPathname`, … | Locale-aware navigation (use instead of `next/link`) |

**Data owned:** the theme preference in the browser's `localStorage` (no personal data). **Stories:** ST-1.03 (baseline), ST-1.15 (BFF auth), ST-1.24 (app shell, i18n), ST-1.26 (accessibility checks).
