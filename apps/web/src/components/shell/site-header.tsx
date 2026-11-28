import { getTranslations } from 'next-intl/server';
import type { ReactElement } from 'react';
import { Link } from '../../i18n/navigation';
import type { AppLocale } from '../../i18n/routing';
import { ThemeSelect } from '../theme/theme-select';
import { LanguageSwitcher } from './language-switcher';

export interface SiteHeaderProps {
  readonly locale: AppLocale;
}

/** Top bar (doc 07 §3): brand and utilities. Primary navigation and sign-in arrive with their stories. */
export async function SiteHeader({ locale }: SiteHeaderProps): Promise<ReactElement> {
  const [shell, theme] = await Promise.all([
    getTranslations({ locale, namespace: 'Shell' }),
    getTranslations({ locale, namespace: 'Theme' }),
  ]);

  return (
    <header className="site-header">
      <Link href="/" className="brand" aria-label={shell('homeLink')}>
        {shell('brand')}
      </Link>
      <div className="site-header__tools">
        <LanguageSwitcher />
        <ThemeSelect
          labels={{
            label: theme('label'),
            system: theme('system'),
            light: theme('light'),
            dark: theme('dark'),
          }}
        />
      </div>
    </header>
  );
}
