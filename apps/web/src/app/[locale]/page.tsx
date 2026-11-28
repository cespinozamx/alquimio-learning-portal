import type { Metadata } from 'next';
import { hasLocale } from 'next-intl';
import { getTranslations, setRequestLocale } from 'next-intl/server';
import { notFound } from 'next/navigation';
import type { ReactElement } from 'react';
import { pageMetadata } from '../../i18n/page-metadata';
import { routing } from '../../i18n/routing';

interface HomePageProps {
  readonly params: Promise<{ locale: string }>;
}

export async function generateMetadata({ params }: HomePageProps): Promise<Metadata> {
  const { locale } = await params;
  return hasLocale(routing.locales, locale) ? pageMetadata(locale, '/', 'HomePage') : {};
}

/** "Hello learner" page (ST-1.24): the first page of the app shell. */
export default async function HomePage({ params }: HomePageProps): Promise<ReactElement> {
  const { locale } = await params;
  if (!hasLocale(routing.locales, locale)) {
    notFound();
  }

  setRequestLocale(locale);
  const t = await getTranslations({ locale, namespace: 'HomePage' });

  return (
    <article>
      <h1>{t('title')}</h1>
      <p className="lead">{t('lead')}</p>
    </article>
  );
}
