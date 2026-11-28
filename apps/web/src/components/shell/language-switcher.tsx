'use client';

import { useLocale, useTranslations } from 'next-intl';
import type { ReactElement } from 'react';
import { Link, usePathname } from '../../i18n/navigation';
import { routing } from '../../i18n/routing';

/**
 * ES / EN switcher (FR-PLT-01): links to the **same page** in the other locale, with its localized slug
 * (`/es/acerca-de` ↔ `/en/about`). Each name is shown in its own language (`lang`) and the current one is marked.
 */
export function LanguageSwitcher(): ReactElement {
  const t = useTranslations('LanguageSwitcher');
  const current = useLocale();
  const pathname = usePathname();

  return (
    <nav aria-label={t('label')} className="language-switcher">
      <ul>
        {routing.locales.map((locale) => (
          <li key={locale}>
            <Link
              href={pathname}
              locale={locale}
              hrefLang={locale}
              lang={locale}
              aria-current={locale === current ? 'page' : undefined}
            >
              {t(`names.${locale}`)}
            </Link>
          </li>
        ))}
      </ul>
    </nav>
  );
}
