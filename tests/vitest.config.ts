import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    include: ['src/**/*.test.ts'],
    globalSetup: ['src/global-setup.ts'],
    testTimeout: 30_000,
    hookTimeout: 240_000,
    // One AppHost for the whole run; tests share it, so run files one after another.
    fileParallelism: false,
  },
});
