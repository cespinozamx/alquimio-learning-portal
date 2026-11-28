import type { Metadata } from 'next';
import { getTranslations } from 'next-intl/server';
import { alternateLanguages } from './alternates';
import { getPathname } from './navigation';
import type { AppLocale, AppPathname } from './routing';

/** Message namespaces that hold a page's `metaTitle` and `metaDescription`. */
export type PageNamespace = 'HomePage' | 'AboutPage';

/** Localized title and description, canonical URL and hreflang alternates for one page (NFR-I18N-03, SEO). */
export async function pageMetadata(
  locale: AppLocale,
  href: AppPathname,
  namespace: PageNamespace,
): Promise<Metadata> {
  const t = await getTranslations({ locale, namespace });
  return {
    title: t('metaTitle'),
    description: t('metaDescription'),
    alternates: {
      canonical: getPathname({ locale, href }),
      languages: alternateLanguages(href),
    },
  };
}
