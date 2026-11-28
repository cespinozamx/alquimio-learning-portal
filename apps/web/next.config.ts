import type { NextConfig } from 'next';
import createNextIntlPlugin from 'next-intl/plugin';

// Next.js web app and BFF (ADR-003, ADR-014). Security headers and CSP arrive with ST-1.25.
const withNextIntl = createNextIntlPlugin('./src/i18n/request.ts');

const nextConfig: NextConfig = {
  poweredByHeader: false,
  reactStrictMode: true,
};

export default withNextIntl(nextConfig);
