import { defineRouting } from 'next-intl/routing';

/**
 * Locale routing (doc 07 §1, NFR-I18N-02): the locale is the first URL segment. Internally the locales are BCP 47 tags
 * (`es-419` drives html lang, Intl formatting and the message catalog); the URL shows the short prefix `/es`.
 * Slugs are localized per page through `pathnames`. A third locale is added here plus one catalog (NFR-I18N-04).
 */
export const routing = defineRouting({
  locales: ['es-419', 'en'],
  defaultLocale: 'es-419',
  localePrefix: { mode: 'always', prefixes: { 'es-419': '/es', en: '/en' } },
  pathnames: {
    '/': '/',
    '/about': { 'es-419': '/acerca-de', en: '/about' },
  },
});

export type AppLocale = (typeof routing.locales)[number];
export type AppPathname = keyof typeof routing.pathnames;
