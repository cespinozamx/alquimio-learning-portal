import { describe, expect, it } from 'vitest';
import en from '../../messages/en.json';
import es419 from '../../messages/es-419.json';
import { routing } from './routing';

// ST-1.24 / NFR-I18N-01 / CLAUDE.md rule 7: every key exists in es-419 and en, and no message is empty.
function flatten(messages: object, prefix = ''): Map<string, unknown> {
  const entries = new Map<string, unknown>();
  for (const [key, value] of Object.entries(messages)) {
    const path = prefix ? `${prefix}.${key}` : key;
    if (value !== null && typeof value === 'object') {
      for (const [nested, nestedValue] of flatten(value, path)) {
        entries.set(nested, nestedValue);
      }
    } else {
      entries.set(path, value);
    }
  }
  return entries;
}

const catalogs = { 'es-419': flatten(es419), en: flatten(en) } as const;

describe('message catalogs', () => {
  it('ST-1.24 there is one catalog per supported locale', () => {
    expect(Object.keys(catalogs).sort()).toEqual([...routing.locales].sort());
  });

  it('ST-1.24 es-419 and en define exactly the same keys', () => {
    expect([...catalogs.en.keys()].sort()).toEqual([...catalogs['es-419'].keys()].sort());
  });

  it.each(Object.entries(catalogs))(
    'ST-1.24 every %s message is a non-empty string',
    (_, catalog) => {
      const invalid = [...catalog].filter(
        ([, value]) => typeof value !== 'string' || value.trim() === '',
      );
      expect(invalid).toEqual([]);
    },
  );

  it.each(Object.entries(catalogs))(
    'ST-1.24 the %s catalog names every locale in the language switcher',
    (_, catalog) => {
      for (const locale of routing.locales) {
        expect(catalog.has(`LanguageSwitcher.names.${locale}`)).toBe(true);
      }
    },
  );
});
