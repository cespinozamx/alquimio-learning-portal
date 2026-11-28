import { useTranslations } from 'next-intl';
import type { ReactElement } from 'react';
import { Link } from '../../i18n/navigation';

/** Localized 404 inside the shell (lang, skip link, header, footer), for any unknown page of a locale. */
export default function NotFoundPage(): ReactElement {
  const t = useTranslations('NotFoundPage');

  return (
    <article>
      <h1>{t('title')}</h1>
      <p>{t('body')}</p>
      <p>
        <Link href="/">{t('home')}</Link>
      </p>
    </article>
  );
}
