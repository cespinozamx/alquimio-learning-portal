import { describe, expect, it } from 'vitest';
import { alternateLanguages, htmlLang } from './alternates';

// ST-1.24 / NFR-I18N-03 / doc 07 §1: locale is the first URL segment (/es, /en), slugs are localized,
// and every page announces its equivalent in the other language (hreflang).
describe('alternateLanguages', () => {
  it('ST-1.24 maps the home page to both locales and x-default', () => {
    expect(alternateLanguages('/')).toEqual({ 'es-419': '/es', en: '/en', 'x-default': '/es' });
  });

  it('ST-1.24 maps a page with localized slugs to its equivalent', () => {
    expect(alternateLanguages('/about')).toEqual({
      'es-419': '/es/acerca-de',
      en: '/en/about',
      'x-default': '/es/acerca-de',
    });
  });
});

describe('htmlLang', () => {
  it('ST-1.24 uses the BCP 47 tag, not the URL prefix', () => {
    expect(htmlLang('es-419')).toBe('es-419');
    expect(htmlLang('en')).toBe('en');
  });
});
