# Data Vault — Project Document

Data Vault is file storage, similar in spirit to a personal or team drive, where access is controlled by a Bitcoin Lightning wallet instead of a password (source: user). A person signs in by scanning a QR code with any wallet that supports LNURL-auth. The wallet's linking public key becomes the account, so there are no emails and no passwords (source: user). They create folders, upload files, share a folder with another wallet's public key, and sign out (source: user). The MVP is built to ship quickly and gather user feedback, with agile iterations after that (source: user).

A successful demo works like this (source: user). Wallet A signs in, creates a folder, uploads a file, signs out, signs back in and downloads the same file. Wallet B signs in and sees an empty vault. A shares the folder with B. B now sees the folder and can download the file, but cannot change it.

## 1. Scope
**Services:** `auth-api` (LNURL-auth challenges and sessions), `storage-api` (folders, files, sharing), `web` (React + Vite frontend) (source: user).
**Data:** `auth-api` owns a Redis cache `auth-cache` for short-lived challenges and sessions. `storage-api` owns a Postgres database `storagedb`, with file bytes in a `bytea` column (source: user). Files are capped at 4 MB each to fit Vercel's request limit (D-08). `web` owns no store. Local data survives restarts through volumes (D-06).
**Communication:** synchronous HTTP via Aspire service discovery. No gateway, broker or events. The wallet's LNURL callback reaches `auth-api` through `web`'s proxy (source: agent: needs confirmation).
**Use cases and pages:**
| Use case | Service | Page / endpoint |
|---|---|---|
| Start sign-in (show QR) | `auth-api` | `/` → `POST /challenges` |
| Wallet signs the challenge | `auth-api` | wallet → `GET /lnurl-auth` |
| Browser learns sign-in finished | `auth-api` | `/` polls `GET /challenges/{k1}` |
| Sign out | `auth-api` | any page → `DELETE /sessions/{token}` |
| List own and shared folders, create, delete | `storage-api` | `/vault` → `/folders` |
| List, upload, download, delete files | `storage-api` | `/vault/:folderId` → `/folders/{id}/files`, `/files/{id}` |
| Share a folder with a pubkey, list and remove shares | `storage-api` | `/vault/:folderId` → `/folders/{id}/shares` |

**Out of scope:** payments of any kind in the MVP (see Open questions), and identity beyond the wallet pubkey: no email, profile, account recovery or second factor (source: user). **In scope by user decision, overriding the CLAUDE.md default:** login through LNURL-auth (D-01), and deployment to Vercel (D-04, §10) (source: user).

### Deliberately left out
Encryption beyond TLS (at rest or client-side), file versioning, nested folders, renaming, public or anonymous links, quotas and billing, search, previews and thumbnails, admin screens, rate limiting, retries, and resumable or chunked uploads (source: agent: needs confirmation).

## 2. Architecture
```
Browser ──► web (only external endpoint; proxies /api/auth/*, /api/storage/*, /lnurl-auth)
              ├─► auth-api ──► Redis auth-cache
              └─► storage-api ──► Postgres storagedb
                     └─► auth-api (GET /sessions/{token})
Wallet ──► web /lnurl-auth ──► auth-api
```
- `web → auth-api`, `web → storage-api`, `storage-api → auth-api`. `auth-api` calls nobody (source: user).
- Only the frontend has external endpoints (`withExternalHttpEndpoints()`).
- Each consumer declares its own request/response types. No shared contracts package.

### Architecture rules (checked by the spec-compliance reviewer)
1. `auth-api` calls no other service.
2. `storage-api` calls only `auth-api`, and only `GET /sessions/{token}`.
3. Every `storage-api` route except `/health` resolves the bearer token through `auth-api` before touching data. An unknown token gives 401.
4. Only a folder's owner can upload, delete or share. Share grantees can only list and download (source: agent: needs confirmation).
5. No service receives, stores or logs a private key or seed. Only pubkeys, `k1` values and signatures are handled.
6. Only `web` has `withExternalHttpEndpoints()`. When deployed, `web` reaches the APIs only through its `vercel.json` rewrites (D-05).

## 3. Repository layout
| Path | Type | Notes |
|---|---|---|
| `aspire-apphost/` | AppHost (TypeScript) | Wires every resource (§4) |
| `services/sample-api/` | placeholder | Template skeleton. Remove in the first service spec |
| `services/auth-api/` | Hono API | LNURL-auth, sessions (Redis) |
| `services/storage-api/` | Hono API | Folders, files, shares (Postgres) |
| `services/web/` | React + Vite | Sign-in, vault, folder pages |
| `tests/` | Vitest + Playwright | AppHost health harness, API and e2e tests |

## 4. AppHost wiring
```ts
// aspire-apphost/apphost.mts
const cache = await builder.addRedis('auth-cache').withDataVolume();                   // D-06
const storagedb = await builder.addPostgres('pg').withDataVolume().addDatabase('storagedb'); // D-06

const auth = await builder.addNodeApp('auth-api', '../services/auth-api', 'src/index.ts')
    .withRunScript('dev').withHttpEndpoint({ env: 'PORT' }).withHttpHealthCheck({ path: '/health' })
    .withReference(cache).waitFor(cache);

const storage = await builder.addNodeApp('storage-api', '../services/storage-api', 'src/index.ts')
    .withRunScript('dev').withHttpEndpoint({ env: 'PORT' }).withHttpHealthCheck({ path: '/health' })
    .withReference(storagedb).waitFor(storagedb)
    .withReference(auth).waitFor(auth);

await builder.addViteApp('web', '../services/web')
    .withReference(auth).withReference(storage).waitFor(auth).waitFor(storage)
    .withExternalHttpEndpoints();
```
Postgres and Redis keep their data between local runs through named volumes (D-06). Hosting integrations are added with `aspire add <name>` (recorded in `aspire.config.json`). `auth-api` builds LNURL callback URLs from `PUBLIC_BASE_URL`, which is `web`'s public URL: the tunnel URL locally (D-07) or the Vercel URL when deployed.

The AppHost is the local runtime only. Vercel does not run Aspire or containers, so the deployment is wired separately (D-04, D-05).

## 5. Service design
### 5.1 auth-api (owns Redis `auth-cache`)
**Data:** `challenge:{k1}` → `{status: "pending" | "done", pubkey?, token?}`, TTL 5 min. `session:{token}` → `{pubkey, createdAt}`, TTL 24 h (source: agent: needs confirmation). `k1` is 32 random bytes in hex. The token is 32 random bytes in base64url.
**Startup:** none (Redis is empty).
| Method | Route | Behaviour |
|---|---|---|
| GET | `/health` | 200 `{status:"ok"}` (every service) |
| POST | `/challenges` | 201 `{k1, lnurl, expiresAt}`. `lnurl` is the bech32 `LNURL…` of `PUBLIC_BASE_URL/lnurl-auth?tag=login&k1=<k1>&action=login` (LUD-04) |
| GET | `/lnurl-auth?tag=login&k1&sig&key` | Verifies the DER `sig` over `k1` with the compressed secp256k1 `key`. On success: marks the challenge done, creates a session, returns `{status:"OK"}`. Unknown, expired or used `k1`, or a bad signature: `{status:"ERROR", reason}` (LUD-04) |
| GET | `/challenges/{k1}` | 200 `{status:"pending"}` or `{status:"done", token}`. The token is returned once, then the challenge is deleted. 404 if unknown or expired |
| GET | `/sessions/{token}` | 200 `{pubkey}`, 404 if unknown or expired |
| DELETE | `/sessions/{token}` | 204 (also when already gone) |

### 5.2 storage-api (owns Postgres `storagedb`)
**Data:**
- `folders(id uuid pk, owner_pubkey text, name text 1–100 chars, created_at timestamptz)`.
- `files(id uuid pk, folder_id uuid fk on delete cascade, name text 1–255 chars, content_type text, size_bytes int ≤ 4194304 (D-08), content bytea, created_at timestamptz)`.
- `shares(folder_id uuid fk on delete cascade, grantee_pubkey text, created_at timestamptz, pk(folder_id, grantee_pubkey))`.

**Startup:** create the tables if they do not exist. No seed.
All routes except `/health` need `Authorization: Bearer <token>`, resolved through `auth-api` (rule 3). "Can read" means owner or grantee. "Owner" means `owner_pubkey` equals the caller.
| Method | Route | Behaviour |
|---|---|---|
| GET | `/health` | 200 `{status:"ok"}` (every service) |
| GET | `/folders` | 200 `[{id, name, ownerPubkey, role:"owner"|"viewer", createdAt}]`: own folders and folders shared with the caller |
| POST | `/folders` | `{name}` → 201 folder. 400 if the name is invalid |
| DELETE | `/folders/{id}` | Owner only → 204, with its files and shares. 403 for a non-owner who can read, 404 if the caller cannot read it |
| GET | `/folders/{id}/files` | Can read → 200 `[{id, name, contentType, sizeBytes, createdAt}]` |
| POST | `/folders/{id}/files` | Owner, multipart `file` → 201 file metadata. 413 over 4 MB |
| GET | `/files/{id}` | Can read → 200 bytes with `Content-Type` and `Content-Disposition: attachment` |
| DELETE | `/files/{id}` | Owner → 204 |
| GET | `/folders/{id}/shares` | Owner → 200 `[{granteePubkey, createdAt}]` |
| POST | `/folders/{id}/shares` | Owner, `{pubkey}` → 201. 400 if the pubkey is invalid or is the owner's own, 409 if already shared |
| DELETE | `/folders/{id}/shares/{pubkey}` | Owner → 204 |

## 6. Cross-service flows
**Sign-in:**
1. `/` calls `POST /challenges` and shows `lnurl` as a QR code and a `lightning:` link.
2. The wallet decodes it and calls `GET /lnurl-auth` (through `web`) with `sig` and `key`.
3. `/` polls `GET /challenges/{k1}` every 2 s, gets `{status:"done", token}` and stores the token in `sessionStorage`.
4. The browser goes to `/vault`.

If the challenge expires, `/` shows "Expired" with a button for a new QR code.

**Authorized request:**
1. `web` sends `Authorization: Bearer <token>` to `storage-api`.
2. `storage-api` calls `auth-api GET /sessions/{token}`: a 404 gives 401, and if `auth-api` is unreachable `storage-api` returns 503. No retries or cache.
3. On a 401, `web` clears the token and returns to `/`.

## 7. Frontend
- `/`: title, QR code (`data-testid="lnurl-qr"`), the raw `lnurl` in a copyable field (`data-testid="lnurl-value"`), and a status line ("Waiting for wallet…", "Expired"). Redirects to `/vault` when signed in.
- `/vault`: own and shared folders (shared folders are marked), a create-folder form, delete on own folders, sign-out button, and the caller's pubkey shown shortened.
- `/vault/:folderId`: file list with download. For the owner, also upload, delete, and a share panel (add a pubkey, list and remove grantees). A viewer sees a "Shared with you" label and no write controls.
- Error states: upload too large, invalid pubkey, session expired (back to `/`).

## 8. Cross-cutting rules
- TypeScript strict, ESM, Hono APIs, `/health` and OpenTelemetry in every service (CLAUDE.md).
- Nothing beyond Aspire defaults for retries, fallbacks or failure handling, unless stated here.
- Ids are UUID v4. Pubkeys are 66-char lowercase hex of a 33-byte compressed secp256k1 key, validated on input. Timestamps are ISO-8601 UTC strings in JSON. JSON fields are camelCase.
- Errors are JSON `{error: string}` with 400, 401, 403, 404, 409, 413 or 503. LNURL routes use the LUD-04 `{status, reason}` shape instead.
- Never log tokens, signatures or file contents.

## 9. End-to-end test
Playwright against the running AppHost. The test acts as the wallet: it generates secp256k1 keys A and B, reads `k1` from `data-testid="lnurl-value"`, signs it and calls the `lnurl-auth` callback.
1. Wallet A signs in and lands on `/vault`. It creates folder "Docs", opens it and uploads `hello.txt`, which appears in the list.
2. A signs out and is back on `/`. A signs in again, opens "Docs" and downloads `hello.txt`. The bytes are the same.
3. A signs out. Wallet B signs in and sees no folders.
4. B signs out. A signs in and shares "Docs" with B's pubkey.
5. B signs in, sees "Docs" marked shared, downloads `hello.txt`, and sees no upload, delete or share controls.

A Vitest API test checks that a bad signature returns LUD-04 `ERROR` and that `storage-api` returns 401 without a token.

The data volumes keep data between runs (D-06), so no test may assume an empty database. Each run generates new keys, which means new accounts, so "B sees no folders" still holds.

## 10. Verification (project definition of done)
- `npm run build` succeeds.
- `npm test` passes: every resource healthy, the §9 test green.
- On Vercel (D-04), the `web` URL serves `/`, each API project answers `/health`, and the §9 flow passes against the deployed `web` URL (source: user).
- A real phone wallet signs in through the tunnel (D-07) or a Vercel preview URL (manual check).

## 11. Decision log
This section records how the architecture is decided and changed. A decision is never edited in place once Accepted. A change adds a new row, and the old row becomes `Superseded by D-xx`. Specs cite the D-id they rely on. A new or changed decision is a PROJECT.md edit in its own improvement item or spec, never a silent change in code. **Status** is either `Accepted` (source: user) or `Proposed` (agent: needs confirmation, waiting for a user yes or no).

| ID | Decision | Source | Status | Revisit when |
|---|---|---|---|---|
| D-01 | Sign-in is LNURL-auth (LUD-04): the wallet signs `k1`, and its linking pubkey is the account. No payment at sign-in | user | Accepted | Paid access is decided (D-11) |
| D-02 | Three services: `auth-api` (Redis), `storage-api` (Postgres, `bytea`), `web` (React + Vite) | user | Accepted | Files outgrow Postgres (see D-08) |
| D-03 | Owners can share a folder with another wallet pubkey. MVP grantees are read-only | user (sharing), agent: needs confirmation (read-only) | Proposed | Users ask to co-edit |
| D-04 | Deployment target is Vercel: `web` as a Vite static site and each Hono API as its own Vercel project (zero-config Hono, Node runtime). Managed through the Vercel MCP | user (Vercel), agent: needs confirmation (one project per service) | Proposed | Cost, cold starts, or a need for containers or long-running jobs. AWS is the stated alternative |
| D-05 | Deployed `web` routes `/api/auth/*`, `/api/storage/*` and `/lnurl-auth` to the API projects with `vercel.json` rewrites. The APIs still have their own public `*.vercel.app` URLs, so they rely on bearer tokens, not network isolation. `storage-api` reads `auth-api`'s URL from the same `services__auth-api__http__0` env var, set by hand in Vercel | agent: needs confirmation | Proposed | Real isolation is needed (private networking) |
| D-06 | Local Postgres and Redis use data volumes, so test data survives restarts. This overrides the CLAUDE.md "no volumes" rule for this project. Tests never assume an empty database | user | Accepted | Tests become flaky from leftover data |
| D-07 | Real-wallet testing on local runs uses a Cloudflare quick tunnel (`cloudflared tunnel --url http://localhost:<web port>`, no account needed) with `PUBLIC_BASE_URL` set to the tunnel URL. Vite's `server.allowedHosts` must accept the tunnel host. Vercel preview URLs work without a tunnel | user (tunnel), agent: needs confirmation (cloudflared over ngrok) | Proposed | The tunnel is unreliable |
| D-08 | Files are capped at 4 MB, because Vercel Functions reject request bodies over 4.5 MB by default | agent: needs confirmation | Proposed | Users need bigger files: move bytes to Vercel Blob client uploads, or opt into the 20 MiB beta |
| D-09 | Deployed stores come from the Vercel Marketplace: Neon Postgres for `storagedb` and Upstash Redis for `auth-cache`, each still owned by one service | agent: needs confirmation | Proposed | Pricing or limits |
| D-10 | Sessions last 24 h and challenges 5 min. The browser keeps the token in `sessionStorage` | agent: needs confirmation | Proposed | UX review (low-friction sign-in) |
| D-11 | Paid access (refundable deposit or pay-to-sign-in) waits until after MVP feedback. It would make payments in scope and needs a Lightning node | user (later), agent: needs confirmation (shape) | Proposed | After first user feedback |
| D-12 | The UX flow is reviewed for the least friction at full security before the `web` specs are written | user | Accepted | — |

## Open questions
Every `Proposed` row in §11 waits for a yes or no: D-03, D-04 (one project per service), D-05, D-07 (cloudflared), D-08, D-09, D-10, D-11. Also open:
1. **CLAUDE.md "no volumes" rule.** D-06 overrides it. Change the template line to "unless PROJECT.md says otherwise" in an improvement item? (agent: needs confirmation)
2. **Deliberately left out list** and the frontend pages (§7). They will be revisited in the UX review (D-12).
