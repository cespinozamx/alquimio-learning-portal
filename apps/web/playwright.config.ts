import { defineConfig, devices } from '@playwright/test';

// End-to-end tests against the production build (doc 18; ST-1.24 app shell, ST-1.26 adds axe-core).
const PORT = 3100;
const isCi = Boolean(process.env.CI);

export default defineConfig({
  testDir: './e2e',
  fullyParallel: true,
  forbidOnly: isCi,
  retries: isCi ? 1 : 0,
  reporter: isCi ? 'github' : 'list',
  use: {
    baseURL: `http://localhost:${PORT}`,
    trace: 'retain-on-failure',
  },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
  webServer: {
    command: `npm run build && npm run start -- --port ${PORT}`,
    // Production builds require SITE_URL (canonical and hreflang URLs are absolute).
    env: { SITE_URL: `http://localhost:${PORT}` },
    url: `http://localhost:${PORT}/es`,
    reuseExistingServer: !isCi,
    timeout: 180_000,
  },
});
