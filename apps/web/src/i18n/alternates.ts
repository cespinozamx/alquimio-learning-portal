import { getPathname } from './navigation';
import { routing, type AppLocale, type AppPathname } from './routing';

/**
 * `hreflang` alternates for a page (NFR-I18N-03): its equivalent URL in every locale, plus `x-default` pointing to the
 * default locale. Used by each page's `generateMetadata` (`alternates.languages`).
 */
export function alternateLanguages(href: AppPathname): Record<AppLocale | 'x-default', string> {
  const languages = Object.fromEntries(
    routing.locales.map((locale) => [locale, getPathname({ locale, href })]),
  ) as Record<AppLocale, string>;
  return { ...languages, 'x-default': languages[routing.defaultLocale] };
}

/** Value of `<html lang>`: the BCP 47 tag (`es-419`), never the URL prefix (`es`). */
export function htmlLang(locale: AppLocale): string {
  return locale;
}
