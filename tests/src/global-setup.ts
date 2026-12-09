import { spawn, type ChildProcess } from 'node:child_process';
import { homedir } from 'node:os';
import { delimiter, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import treeKill from 'tree-kill';
import { resources, urlOf, type ResourceName } from './resources.ts';

// The TypeScript stand-in for Aspire.Hosting.Testing: start the whole AppHost once per test run,
// wait until every resource answers /health, and tear it down afterwards. This is the automated
// `aspire run` health check in the standard Definition of Done (WOW.md).

const repoRoot = fileURLToPath(new URL('../../', import.meta.url));
const startupTimeoutMs = 180_000;

let aspire: ChildProcess | undefined;
let log = '';

async function isHealthy(name: ResourceName): Promise<boolean> {
  try {
    const res = await fetch(urlOf(name, '/health'), { signal: AbortSignal.timeout(2_000) });
    return res.ok;
  } catch {
    return false;
  }
}

async function waitForAllHealthy(): Promise<void> {
  const deadline = Date.now() + startupTimeoutMs;
  const names = Object.keys(resources) as ResourceName[];
  while (Date.now() < deadline) {
    if (aspire?.exitCode != null) {
      throw new Error(`aspire run exited early with code ${aspire.exitCode}.\n${log.slice(-4000)}`);
    }
    const results = await Promise.all(names.map(isHealthy));
    if (results.every(Boolean)) return;
    await new Promise((r) => setTimeout(r, 1_000));
  }
  const down = [];
  for (const name of names) if (!(await isHealthy(name))) down.push(name);
  throw new Error(`Resources not healthy after ${startupTimeoutMs / 1000}s: ${down.join(', ')}\n${log.slice(-4000)}`);
}

export async function setup(): Promise<void> {
  // The Aspire installer puts the CLI in ~/.aspire/bin; add it so a shell opened before the
  // install (stale PATH) still finds it.
  const aspireBin = join(homedir(), '.aspire', 'bin');
  const PATH = [aspireBin, process.env.PATH ?? process.env.Path ?? ''].join(delimiter);
  const exe = process.platform === 'win32' ? 'aspire.exe' : 'aspire';
  aspire = spawn(exe, ['run', '--non-interactive', '--nologo'], {
    cwd: repoRoot,
    env: { ...process.env, PATH, Path: PATH, ASPIRE_CLI_TELEMETRY_OPTOUT: 'true' },
  });
  aspire.on('error', (err) => (log += `\nspawn failed: ${err.message}`));
  aspire.stdout?.on('data', (d) => (log += d));
  aspire.stderr?.on('data', (d) => (log += d));
  await waitForAllHealthy();
}

export async function teardown(): Promise<void> {
  const pid = aspire?.pid;
  if (pid === undefined || aspire?.exitCode != null) return;
  await new Promise<void>((resolve) => treeKill(pid, 'SIGTERM', () => resolve()));
}
