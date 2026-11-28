import { expect, test, type Page } from '@playwright/test';

// ST-1.24 / FR-PLT-01, FR-PLT-02, NFR-I18N-02/03: both locales and themes render, the switcher keeps the page,
// hreflang is present. Runs against `next build` + `next start` (playwright.config.ts).

// playwright.config.ts builds with SITE_URL set to this origin.
const ORIGIN = 'http://localhost:3100';
const DARK_BASE = 'rgb(11, 20, 38)';
const LIGHT_BASE = 'rgb(247, 248, 251)';

async function bodyBackground(page: Page): Promise<string> {
  return page.evaluate(() => getComputedStyle(document.body).backgroundColor);
}

test.describe('locale routing', () => {
  for (const [browserLocale, expectedPath] of [
    ['es-MX', '/es'],
    ['en-US', '/en'],
  ] as const) {
    test(`ST-1.24 / sends a ${browserLocale} browser to ${expectedPath}`, async ({ browser }) => {
      const context = await browser.newContext({ locale: browserLocale });
      const page = await context.newPage();

      await page.goto('/');

      await expect(page).toHaveURL(new RegExp(`${expectedPath}$`));
      await context.close();
    });
  }

  for (const { path, lang, heading } of [
    { path: '/es', lang: 'es-419', heading: 'Hola, aprendiz' },
    { path: '/en', lang: 'en', heading: 'Hello, learner' },
    { path: '/es/acerca-de', lang: 'es-419', heading: 'Acerca de Alquimio' },
    { path: '/en/about', lang: 'en', heading: 'About Alquimio' },
  ]) {
    test(`ST-1.24 ${path} renders in ${lang}`, async ({ page }) => {
      await page.goto(path);

      await expect(page.locator('html')).toHaveAttribute('lang', lang);
      await expect(page.getByRole('heading', { level: 1 })).toHaveText(heading);
    });
  }

  test('ST-1.24 every page announces its equivalent in the other language (hreflang)', async ({
    page,
  }) => {
    await page.goto('/es/acerca-de');

    const alternates = await page
      .locator('link[rel="alternate"][hreflang]')
      .evaluateAll((links) =>
        links.map((link) => [link.getAttribute('hreflang'), link.getAttribute('href')]),
      );
    // Absolute URLs on the configured origin (SITE_URL), never a localhost fallback baked into a build.
    expect(Object.fromEntries(alternates)).toEqual({
      'es-419': `${ORIGIN}/es/acerca-de`,
      en: `${ORIGIN}/en/about`,
      'x-default': `${ORIGIN}/es/acerca-de`,
    });
    await expect(page.locator('link[rel="canonical"]')).toHaveAttribute(
      'href',
      `${ORIGIN}/es/acerca-de`,
    );
  });

  for (const { path, lang, heading } of [
    { path: '/es/no-existe', lang: 'es-419', heading: 'No encontramos esta página' },
    { path: '/en/missing', lang: 'en', heading: 'We could not find this page' },
  ]) {
    test(`ST-1.24 an unknown page ${path} gets a localized 404`, async ({ page }) => {
      const response = await page.goto(path);

      expect(response?.status()).toBe(404);
      await expect(page.locator('html')).toHaveAttribute('lang', lang);
      await expect(page.getByRole('heading', { level: 1 })).toHaveText(heading);
      await expect(page.getByRole('main').getByRole('link')).toHaveAttribute(
        'href',
        lang === 'en' ? '/en' : '/es',
      );
    });
  }

  test('ST-1.24 the language switcher keeps the page (localized slug)', async ({ page }) => {
    await page.goto('/es/acerca-de');
    const switcher = page.getByRole('navigation', { name: 'Idioma' });
    await expect(switcher.getByRole('link', { name: 'Español' })).toHaveAttribute(
      'aria-current',
      'page',
    );

    await switcher.getByRole('link', { name: 'English' }).click();

    await expect(page).toHaveURL(/\/en\/about$/);
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('About Alquimio');

    await page
      .getByRole('navigation', { name: 'Language' })
      .getByRole('link', { name: 'Español' })
      .click();
    await expect(page).toHaveURL(/\/es\/acerca-de$/);
  });

  test('ST-1.24 the skip link is the first focusable element', async ({ page }) => {
    await page.goto('/es');

    await page.keyboard.press('Tab');

    await expect(page.getByRole('link', { name: 'Saltar al contenido principal' })).toBeFocused();
  });
});

test.describe('themes', () => {
  test('ST-1.24 system follows the operating system', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'dark' });
    await page.goto('/es');
    expect(await bodyBackground(page)).toBe(DARK_BASE);

    await page.emulateMedia({ colorScheme: 'light' });
    expect(await bodyBackground(page)).toBe(LIGHT_BASE);
  });

  test('ST-1.24 a chosen theme overrides the OS and survives a reload', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'light' });
    await page.goto('/en');
    const select = page.getByRole('combobox', { name: 'Theme' });

    await select.selectOption('dark');
    await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
    expect(await bodyBackground(page)).toBe(DARK_BASE);

    await page.reload();
    await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
    await expect(page.getByRole('combobox', { name: 'Theme' })).toHaveValue('dark');

    await page.getByRole('combobox', { name: 'Theme' }).selectOption('system');
    await expect(page.locator('html')).not.toHaveAttribute('data-theme', /.+/);
    expect(await bodyBackground(page)).toBe(LIGHT_BASE);
  });

  test('ST-1.24 light can be forced on a dark operating system', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'dark' });
    await page.goto('/es');

    await page.getByRole('combobox', { name: 'Tema' }).selectOption('light');

    expect(await bodyBackground(page)).toBe(LIGHT_BASE);
  });
});
