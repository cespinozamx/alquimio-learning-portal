import { describe, expect, it, vi } from 'vitest';
import en from '../../messages/en.json';
import es from '../../messages/es-419.json';

// The real catalogs stand in for next-intl's server runtime, so the test reads the shipped titles.
vi.mock('next-intl/server', () => ({
  getTranslations: ({
    locale,
    namespace,
  }: {
    locale: 'es-419' | 'en';
    namespace: 'HomePage' | 'AboutPage';
  }) => {
    const catalog = locale === 'en' ? en : es;
    return Promise.resolve((key: 'metaTitle' | 'metaDescription') => catalog[namespace][key]);
  },
}));

const { pageMetadata } = await import('./page-metadata');

// ST-1.24 / NFR-I18N-03: every page gets its localized title, description, canonical URL and hreflang alternates.
describe('pageMetadata', () => {
  it('ST-1.24 localizes title and description and points the canonical URL at the localized slug', async () => {
    const metadata = await pageMetadata('es-419', '/about', 'AboutPage');

    expect(metadata.title).toBe(es.AboutPage.metaTitle);
    expect(metadata.description).toBe(es.AboutPage.metaDescription);
    expect(metadata.alternates?.canonical).toBe('/es/acerca-de');
    expect(metadata.alternates?.languages).toEqual({
      'es-419': '/es/acerca-de',
      en: '/en/about',
      'x-default': '/es/acerca-de',
    });
  });

  it('ST-1.24 uses the English catalog and slug for en', async () => {
    const metadata = await pageMetadata('en', '/', 'HomePage');

    expect(metadata.title).toBe(en.HomePage.metaTitle);
    expect(metadata.alternates?.canonical).toBe('/en');
  });
});
