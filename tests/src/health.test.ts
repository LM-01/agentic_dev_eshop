import { describe, expect, it } from 'vitest';
import { resources, urlOf, type ResourceName } from './resources.ts';

describe('smoke', () => {
  it.each(Object.keys(resources) as ResourceName[])('%s answers /health with 200', async (name) => {
    const res = await fetch(urlOf(name, '/health'));
    expect(res.status).toBe(200);
  });
});
