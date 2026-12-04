import { defineConfig } from 'orval';

export default defineConfig({
  tajamarApi: {
    input: {
      target: '../specs/openapi/api.yaml',
    },
    output: {
      mode: 'split',
      target: './src/api/generated/api.ts',
      schemas: './src/api/generated/models',
      client: 'fetch',
      clean: true,
      override: {
        mutator: {
          path: './src/api/http-client.ts',
          name: 'customFetch',
        },
      },
    },
  },
});
