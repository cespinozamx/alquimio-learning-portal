import { describe, expect, it } from 'vitest';
import { siteUrl } from './site-url';

// ST-1.24 review H1: canonical and hreflang URLs are absolute and baked into static pages at build time, so a
// production build must never fall back to localhost.
describe('siteUrl', () => {
  it('ST-1.24 uses SITE_URL when it is set', () => {
    expect(siteUrl({ SITE_URL: 'https://alquimio.net', NODE_ENV: 'production' }).href).toBe(
      'https://alquimio.net/',
    );
  });

  it('ST-1.24 falls back to localhost outside production builds', () => {
    expect(siteUrl({ NODE_ENV: 'development' }).href).toBe('http://localhost:3000/');
  });

  it('ST-1.24 a production build without SITE_URL fails', () => {
    expect(() => siteUrl({ NODE_ENV: 'production' })).toThrow(/SITE_URL/);
  });
});
