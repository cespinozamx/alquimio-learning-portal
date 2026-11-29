import { describe, expect, it, vi } from 'vitest';
import en from '../../messages/en.json';
import es from '../../messages/es-419.json';

// getRequestConfig only registers the callback; unwrapping it lets the test call the real loader.
vi.mock('next-intl/server', () => ({ getRequestConfig: (callback: unknown) => callback }));

type Loader = (params: {
  requestLocale: Promise<string | undefined>;
}) => Promise<{ locale: string; messages: unknown }>;
const load = (await import('./request')).default as unknown as Loader;

// ST-1.24 / NFR-I18N-02: each request gets the catalog of its locale; anything else falls back to es-419.
describe('request config', () => {
  it('ST-1.24 loads the catalog of a supported locale', async () => {
    await expect(load({ requestLocale: Promise.resolve('en') })).resolves.toEqual({
      locale: 'en',
      messages: en,
    });
  });

  it.each([['fr'], [undefined]])('ST-1.24 falls back to es-419 for %s', async (requested) => {
    await expect(load({ requestLocale: Promise.resolve(requested) })).resolves.toEqual({
      locale: 'es-419',
      messages: es,
    });
  });
});
