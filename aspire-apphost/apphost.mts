// Aspire TypeScript AppHost: the one place every resource is registered.
// Resource names are kebab-case and match the service folder under services/ (see CLAUDE.md, Naming).
// No data volumes: every `aspire run` and every test run starts clean.

import { createBuilder } from './.aspire/modules/aspire.mjs';

const builder = await createBuilder();

// Placeholder service from the template skeleton. Fixed proxied port so the test harness can find it.
await builder
    .addNodeApp('sample-api', '../services/sample-api', 'src/index.ts')
    .withRunScript('dev')
    .withHttpEndpoint({ port: 5101, env: 'PORT' })
    .withHttpHealthCheck({ path: '/health' });

await builder.build().run();
