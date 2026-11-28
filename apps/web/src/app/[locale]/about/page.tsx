import type { Metadata } from 'next';
import { hasLocale } from 'next-intl';
import { getTranslations, setRequestLocale } from 'next-intl/server';
import { notFound } from 'next/navigation';
import type { ReactElement } from 'react';
import { pageMetadata } from '../../../i18n/page-metadata';
import { routing } from '../../../i18n/routing';

interface AboutPageProps {
  readonly params: Promise<{ locale: string }>;
}

export async function generateMetadata({ params }: AboutPageProps): Promise<Metadata> {
  const { locale } = await params;
  return hasLocale(routing.locales, locale) ? pageMetadata(locale, '/about', 'AboutPage') : {};
}

/** About page: `/es/acerca-de` ↔ `/en/about`, the first page with localized slugs (doc 07 §1). */
export default async function AboutPage({ params }: AboutPageProps): Promise<ReactElement> {
  const { locale } = await params;
  if (!hasLocale(routing.locales, locale)) {
    notFound();
  }

  setRequestLocale(locale);
  const t = await getTranslations({ locale, namespace: 'AboutPage' });

  return (
    <article>
      <h1>{t('title')}</h1>
      <p>{t('body')}</p>
    </article>
  );
}
