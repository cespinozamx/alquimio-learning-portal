import { getTranslations } from 'next-intl/server';
import type { ReactElement } from 'react';
import { Link } from '../../i18n/navigation';
import type { AppLocale } from '../../i18n/routing';

export interface SiteFooterProps {
  readonly locale: AppLocale;
}

/** Footer (doc 07 §3). Privacy, terms and the accessibility statement are added with their pages. */
export async function SiteFooter({ locale }: SiteFooterProps): Promise<ReactElement> {
  const [shell, footer] = await Promise.all([
    getTranslations({ locale, namespace: 'Shell' }),
    getTranslations({ locale, namespace: 'Footer' }),
  ]);

  return (
    <footer className="site-footer">
      <nav aria-label={shell('siteLinks')}>
        <ul>
          <li>
            <Link href="/about">{footer('about')}</Link>
          </li>
        </ul>
      </nav>
      <p>{shell('copyright', { year: new Date().getFullYear() })}</p>
    </footer>
  );
}
