// Every project resource in the AppHost and the fixed port its HTTP endpoint is proxied on.
// Add a row in the same spec that registers a new service in aspire-apphost/apphost.mts.
export const resources = {
  'sample-api': 'http://localhost:5101',
} as const satisfies Record<string, string>;

export type ResourceName = keyof typeof resources;

export function urlOf(name: ResourceName, path = '/'): string {
  return new URL(path, resources[name]).toString();
}
