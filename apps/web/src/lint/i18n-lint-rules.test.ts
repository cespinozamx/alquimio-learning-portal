// @vitest-environment node
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { ESLint } from 'eslint';
import { beforeAll, describe, expect, it } from 'vitest';

// ST-1.03 / NFR-I18N-01 / CLAUDE.md rule 7: no literal UI strings; every text comes from i18n messages.
const webRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const eslint = new ESLint({
  cwd: webRoot,
  overrideConfigFile: path.join(webRoot, 'eslint.config.mjs'),
});

async function ruleIdsFor(code: string): Promise<string[]> {
  const [result] = await eslint.lintText(code, {
    filePath: path.join(webRoot, 'src/lint-fixture.tsx'),
  });
  return (result?.messages ?? []).map((message) => message.ruleId ?? 'fatal');
}

describe('i18n lint rules', () => {
  // Loading the Next.js/TypeScript ESLint plugins is slow on a cold start (CI included).
  beforeAll(async () => {
    await eslint.calculateConfigForFile(path.join(webRoot, 'src/lint-fixture.tsx'));
  }, 120_000);

  it('ST-1.03 a literal string in JSX fails lint', async () => {
    const ruleIds = await ruleIdsFor(
      'export function Title() {\n  return <h1>Bienvenido</h1>;\n}\n',
    );

    expect(ruleIds).toContain('react/jsx-no-literals');
  });

  it('ST-1.03 a literal string expression in JSX fails lint', async () => {
    const ruleIds = await ruleIdsFor(
      "export function Title() {\n  return <h1>{'Welcome'}</h1>;\n}\n",
    );

    expect(ruleIds).toContain('react/jsx-no-literals');
  });

  it('ST-1.03 a literal accessible name fails lint', async () => {
    const ruleIds = await ruleIdsFor(
      'export function Close() {\n  return <button type="button" aria-label="Cerrar" />;\n}\n',
    );

    expect(ruleIds).toContain('no-restricted-syntax');
  });

  it.each([
    ['a string expression', '<button type="button" aria-label={\'Cerrar\'} />'],
    ['a template literal', '<abbr title={`Organización`} />'],
    ['a ternary of literals', "<img src=\"/a.png\" alt={dark ? 'Logo oscuro' : 'Logo claro'} />"],
    ['a concatenation', "<input placeholder={'Buscar ' + scope} />"],
  ])('ST-1.03 a translatable attribute with %s fails lint', async (_form, element) => {
    const ruleIds = await ruleIdsFor(
      `export function C({ dark, scope }: { dark: boolean; scope: string }) {\n  void dark;\n  void scope;\n  return ${element};\n}\n`,
    );

    expect(ruleIds).toContain('no-restricted-syntax');
  });

  it.each([
    ['a ternary of literals', "<p>{done ? 'Listo' : 'Pendiente'}</p>"],
    ['a fallback literal', "<p>{name ?? 'Anónimo'}</p>"],
    ['a template literal', '<p>{`Hola ${name}`}</p>'],
  ])('ST-1.03 children with %s fail lint', async (_form, element) => {
    const ruleIds = await ruleIdsFor(
      `export function C({ done, name }: { done: boolean; name?: string }) {\n  void done;\n  return ${element};\n}\n`,
    );

    expect(
      ruleIds.some((id) => id === 'react/jsx-no-literals' || id === 'no-restricted-syntax'),
    ).toBe(true);
  });

  it('ST-1.03 literals in non-text props and conditions pass lint', async () => {
    const ruleIds = await ruleIdsFor(
      [
        'export function C({ on, kind, t }: { on: boolean; kind: string; t: (key: string) => string }) {',
        '  return (',
        "    <div className={on ? 'is-on' : 'is-off'}>",
        "      {kind === 'admin' && <span className={on ? 'a' : 'b'}>{t('role.admin')}</span>}",
        "      <button type=\"button\" aria-label={on ? t('menu.close') : t('menu.open')} />",
        '    </div>',
        '  );',
        '}',
        '',
      ].join('\n'),
    );

    expect(ruleIds).toEqual([]);
  });

  it('ST-1.03 translated text and non-text props pass lint', async () => {
    const ruleIds = await ruleIdsFor(
      [
        'export function Title({ t }: { t: (key: string) => string }) {',
        '  return (',
        '    <h1 className="title" aria-label={t(\'home.title\')}>',
        "      {t('home.title')}",
        '    </h1>',
        '  );',
        '}',
        '',
      ].join('\n'),
    );

    expect(ruleIds).toEqual([]);
  });
});
