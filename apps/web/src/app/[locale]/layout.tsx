import type { Metadata } from 'next';
import { notFound } from 'next/navigation';
import { hasLocale, NextIntlClientProvider } from 'next-intl';
import { getMessages, getTranslations, setRequestLocale } from 'next-intl/server';
import type { ReactElement, ReactNode } from 'react';
import { SiteFooter } from '../../components/shell/site-footer';
import { SiteHeader } from '../../components/shell/site-header';
import { SkipLink } from '../../components/skip-link';
import { THEME_BOOTSTRAP_SCRIPT } from '../../components/theme/theme';
import { siteUrl } from '../../config/site-url';
import { htmlLang } from '../../i18n/alternates';
import { routing } from '../../i18n/routing';
import '../globals.css';

export interface LocaleLayoutProps {
  readonly children: ReactNode;
  readonly params: Promise<{ locale: string }>;
}

const MAIN_CONTENT_ID = 'main-content';

/** Both locales are pre-rendered at build time (SSG, ADR-013). */
export function generateStaticParams(): { locale: string }[] {
  return routing.locales.map((locale) => ({ locale }));
}

export async function generateMetadata({ params }: LocaleLayoutProps): Promise<Metadata> {
  const { locale } = await params;
  if (!hasLocale(routing.locales, locale)) {
    return {};
  }

  const t = await getTranslations({ locale, namespace: 'Metadata' });
  return {
    // Absolute canonical and hreflang URLs; production builds require SITE_URL (ST-1.05).
    metadataBase: siteUrl(),
    title: { default: t('siteName'), template: `%s · ${t('siteName')}` },
  };
}

export default async function LocaleLayout({
  children,
  params,
}: LocaleLayoutProps): Promise<ReactElement> {
  const { locale } = await params;
  if (!hasLocale(routing.locales, locale)) {
    notFound();
  }

  setRequestLocale(locale);
  const [t, messages] = await Promise.all([
    getTranslations({ locale, namespace: 'Shell' }),
    getMessages({ locale }),
  ]);

  return (
    // The bootstrap script sets data-theme before hydration, so React must not flag that attribute.
    <html lang={htmlLang(locale)} suppressHydrationWarning>
      <head>
        <script dangerouslySetInnerHTML={{ __html: THEME_BOOTSTRAP_SCRIPT }} />
      </head>
      <body>
        {/* Client components get only the messages they use (LanguageSwitcher), not the whole catalog. */}
        <NextIntlClientProvider
          locale={locale}
          messages={{ LanguageSwitcher: messages.LanguageSwitcher }}
        >
          <SkipLink targetId={MAIN_CONTENT_ID} label={t('skipToContent')} />
          <SiteHeader locale={locale} />
          <main id={MAIN_CONTENT_ID} tabIndex={-1} className="page">
            {children}
          </main>
          <SiteFooter locale={locale} />
        </NextIntlClientProvider>
      </body>
    </html>
  );
}
