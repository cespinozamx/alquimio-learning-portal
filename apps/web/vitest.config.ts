import react from '@vitejs/plugin-react';
import { defineConfig } from 'vitest/config';

// Unit and component tests (ST-1.03, doc 18 test pyramid).
export default defineConfig({
  plugins: [react()],
  test: {
    environment: 'jsdom',
    setupFiles: ['./vitest.setup.ts'],
    include: ['src/**/*.test.{ts,tsx}'],
    restoreMocks: true,
    // next-intl's ESM build imports `next/navigation` without an extension; let Vite resolve it (ST-1.24).
    server: { deps: { inline: ['next-intl'] } },
    // The lint-rule tests load the full Next.js ESLint config; keep CI under load from flaking.
    testTimeout: 30_000,
    // ST-1.07 gate (doc 18 §3): server logic, i18n and utilities >= 80 % lines. Pages and components are covered by
    // the Playwright E2E suite instead.
    coverage: {
      provider: 'v8',
      // Every TypeScript module counts, so new server or BFF code is gated from its first line (review M3).
      include: ['src/**/*.ts'],
      exclude: ['src/**/*.test.{ts,tsx}', 'src/**/*.d.ts', 'src/app/**'],
      reporter: ['text', 'cobertura'],
      thresholds: { lines: 80 },
    },
  },
});
