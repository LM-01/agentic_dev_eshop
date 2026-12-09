import { serve } from '@hono/node-server';
import { Hono } from 'hono';

// Placeholder service from the template skeleton. Replace or rename it in the first service spec.
const app = new Hono();

// Every service exposes /health; the AppHost health check and the test harness poll it.
app.get('/health', (c) => c.json({ status: 'ok' }));

// Aspire injects the port through PORT (withHttpEndpoint({ env: 'PORT' }) in the AppHost).
const port = Number(process.env.PORT ?? 3000);

serve({ fetch: app.fetch, port }, (info) => {
  console.log(`sample-api listening on http://localhost:${info.port}`);
});
