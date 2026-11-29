import { defineConfig } from 'vitest/config';

// Contract tests of the generated client (ST-1.09). Coverage gate (ST-1.07, doc 18 §3): the hand-written wrapper,
// not the generated schema types.
export default defineConfig({
  test: {
    include: ['src/**/*.test.ts'],
    coverage: {
      provider: 'v8',
      include: ['src/index.ts'],
      reporter: ['text', 'cobertura'],
      thresholds: { lines: 80 },
    },
  },
});
