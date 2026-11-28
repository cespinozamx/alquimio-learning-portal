import createMiddleware from 'next-intl/middleware';
import { routing } from './i18n/routing';

/**
 * Locale negotiation (Next.js 16 `proxy`, formerly middleware): `/` redirects to `/es` or `/en` from the locale cookie
 * or Accept-Language, and `/es/...` is served by the internal `es-419` routes. It also sends `Link` hreflang headers.
 */
export default createMiddleware(routing);

export const config = {
  // Everything except Next.js internals, API routes and files with an extension (assets).
  matcher: ['/((?!api|_next|_vercel|.*\\..*).*)'],
};
