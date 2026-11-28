# @alquimio/web — web app and BFF

**Purpose:** the Next.js web app and Backend-for-Frontend (ADR-003, ADR-014). Today it is the **tooling baseline** (ST-1.03).
The app shell, `next-intl` routing (es-419 / en) and pages arrive in ST-1.24, and BFF auth in ST-1.15.

## Commands (from the repository root)

```bash
npm install                 # npm workspaces (R-4); exact versions, no registry URLs in the lockfile (.npmrc)
npm run lint                # ESLint (Next.js core-web-vitals + TypeScript + i18n rules), 0 warnings allowed
npm run typecheck           # tsc, strict (tsconfig.base.json)
npm run test                # Vitest (jsdom) + Testing Library
npm run format:check        # Prettier
```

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

**Data owned:** none yet. **Stories:** ST-1.03 (baseline), ST-1.15 (BFF auth), ST-1.24 (app shell, i18n), ST-1.26 (accessibility checks).
