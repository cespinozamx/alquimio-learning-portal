const DEVELOPMENT_URL = 'http://localhost:3000';

/**
 * Public origin of the site, used for absolute canonical and hreflang URLs. Static pages bake it in at build time, so
 * a production build (`next build` sets NODE_ENV=production) must receive `SITE_URL` (set per environment, ST-1.05).
 */
export function siteUrl(env: Readonly<Record<string, string | undefined>> = process.env): URL {
  const value = env.SITE_URL;
  if (value) {
    return new URL(value);
  }

  if (env.NODE_ENV === 'production') {
    throw new Error('SITE_URL must be set for production builds (canonical and hreflang URLs).');
  }

  return new URL(DEVELOPMENT_URL);
}
