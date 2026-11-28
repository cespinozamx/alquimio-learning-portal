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
  },
});
