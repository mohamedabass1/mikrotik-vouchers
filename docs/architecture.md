# Architecture

Status: **Approved**

> ⚠ marks a claim about RouterOS, a library or a licence that has not been verified.

## 1. Shape

One ASP.NET Core process (a modular monolith) with a local database. No message broker, cache server or separate worker.

```
Client ──HTTPS──► API ──► feature code ──► SQLite
                               │
                        background worker
                               │
                        IRouterGateway ──binary API──► RouterOS v6
```

## 2. Solution structure

```
src/
  Vouchers.Api/            Host, endpoints, business logic, data access, worker, PDF
    Features/
      Auth/ Routers/ Plans/ Batches/ Vouchers/ Import/ Settings/
    Data/                  DbContext, entities, migrations
    Security/              Encryption, token handling
  Vouchers.RouterOs/       IRouterGateway, neutral models, v6 implementation (tik4net)
tests/
  Vouchers.Tests/          Unit and integration tests
```

- Code is grouped by feature. There are no repository classes, mediator, or separate Domain/Application/Infrastructure projects. EF Core is already the data access abstraction.
- `Vouchers.RouterOs` is a separate project so the compiler enforces the boundary: it knows nothing about the database or HTTP, and business code never sees a RouterOS command.

## 3. Router boundary

`IRouterGateway` speaks in domain terms. A factory picks the implementation from the detected version.

| Operation | Purpose |
|---|---|
| Get system info | Version, User Manager package, router clock |
| List profiles | Import, profile matching |
| Ensure profile | Create a profile and limits if absent; report a mismatch, never modify |
| List users / get user | Status refresh, import, resume |
| Create user | One user, no profile |
| Assign profile | Separate step, so resume can repeat only what is missing |
| Enable / disable user | |
| Delete user | |

The gateway returns **neutral facts** (exists, disabled, has profile, first login time, validity ended, data exhausted, uptime exhausted), each possibly "unknown". The API project applies the status precedence from `requirements.md` §6. Only the translation from router properties to facts is version-specific.

## 4. Technology choices

| Area | Choice | Reason | Alternative |
|---|---|---|---|
| Runtime | .NET 10 (LTS) | Long support window for a product that may be sold | .NET 11 (shorter support) |
| HTTP | Minimal APIs with route groups | Little ceremony, fits feature folders | Controllers |
| Database | SQLite in WAL mode | No server to install or maintain; enough for one application instance and 500,000 vouchers ⚠ (to be load tested) | PostgreSQL, if several instances or heavy concurrent writing appear |
| Data access | EF Core with migrations | Familiar, and eases a later PostgreSQL move | Dapper |
| RouterOS client | `tik4net`, low-level commands only, pinned version | Actively maintained, Apache 2.0, targets .NET 10, has async, cancellation and a certificate validation callback (checked in its source, not run) | Own client for the binary API, if E1 shows problems |
| Background work | `BackgroundService`, database as the queue | Batches are already persisted; nothing else to store | Hangfire |
| PDF | QuestPDF | Layout in C#, right-to-left text support ⚠ | PDFsharp/MigraDoc (MIT, weak Arabic support ⚠) |
| Fonts | Bundled open-licence Arabic and monospace fonts | Works offline and renders the same everywhere | System fonts |
| Validation | Built-in minimal API validation | No extra library | FluentValidation |
| API description | `Microsoft.AspNetCore.OpenApi` | Built in | Swashbuckle |
| Logging | Built-in `ILogger` to console and OS service log | Enough for the MVP | Serilog, when buyers need log files |
| Tests | xUnit, a fake gateway, a real temporary SQLite file | Tests the failure paths without a router | In-memory EF provider (rejected: behaves differently) |
| Deployment | Self-contained publish as a Windows service or systemd unit | Nothing to preinstall | Docker |

⚠ **QuestPDF licence:** as I recall, the free Community licence depends on annual revenue (under USD 1M). Confirm the current terms before selling. PDF code stays in one class so it can be replaced.

## 5. Key flows

### 5.1 Batch provisioning
1. One transaction saves the batch and all vouchers as `Pending`, with their codes. Codes are never regenerated on resume.
2. The worker ensures the profile exists and matches.
3. For each voucher: **read** the router user, then create it if absent, then assign the profile if absent, then mark `Provisioned`.
4. A connection failure sets the batch to `Interrupted`. The admin resumes it.

- A user that already exists counts as ours only if the batch has attempted that voucher before (recorded before sending) and the router data matches (password, owner, profile). Otherwise it is a conflict.
- A batch left `Running` by a crash or restart becomes `Interrupted` at startup. It is **not** resumed automatically (see §7).
- Creating a batch requires a client-generated request ID. A repeated HTTP request returns the same batch and does not print a second set of cards.

### 5.2 Router access
One operation at a time per router, enforced by an in-process lock, with a configurable pause between writes. Long batches release the lock between vouchers so that search refresh and single actions are not blocked. Different routers run in parallel.

This assumes a single application instance.

### 5.3 Status refresh
Read all users of a router once and match them in memory. Never one request per voucher. A failed or incomplete read changes nothing: no voucher becomes `Missing` unless the full list was read successfully.

## 6. Security

| Concern | Design |
|---|---|
| Admin password | Hashed with ASP.NET Core `PasswordHasher` |
| Admin creation and reset | Console command on the server. No setup endpoint that anyone on the LAN could claim first |
| Token | Random opaque bearer token; only its hash is stored. Expires and can be revoked. Password change revokes all. Simpler than JWT for one user on one server |
| Brute force | Built-in rate limiting on login |
| Transport to clients | HTTPS with a local certificate that clients are told to trust |
| Transport to router | API-SSL (8729) with a pinned certificate fingerprint, confirmed by the admin on first connect. Plain API (8728) is allowed with a warning, since it sends the password unencrypted |
| API-SSL without certificate | Not supported: it uses anonymous Diffie-Hellman, which .NET cannot negotiate ⚠. The router needs a certificate assigned |
| Secrets at rest | Router and voucher passwords encrypted with ASP.NET Core Data Protection; key ring stored in the data folder |
| Router account | A dedicated RouterOS user with the fewest policies that work ⚠ and an address restriction |
| Logs and errors | No passwords, tokens or command arguments containing passwords |
| Authorisation | Everything requires a token except login and health |

**Limit of the encryption:** the key ring lives on the same machine as the database. It protects a leaked database file, not someone with full access to the server. OS folder permissions must restrict the data folder. Machine-bound protection (DPAPI) is not used because it would make restore on a new machine fail.

**Write safety:** in every environment, write operations are refused unless the router host is in `RouterOs:AllowedWriteHosts`, which is empty by default. This backs up, and does not replace, the rule that nothing changes a real router without approval.

## 7. Backup and restore

Everything to back up is in one data folder plus configuration: database, Data Protection key ring, HTTPS certificate, `appsettings`.

- A daily scheduled backup uses SQLite's online backup. Copying the live database file is not safe.
- Keep the last 14 copies (configurable), and copy them to another disk or machine.
- A backup contains the keys and the data together, so store it as a secret.
- Restore: stop the service, replace the data folder, start, run a status refresh, then import to recover vouchers created after the backup.
- **Interrupted batches are not auto-resumed** because after a restore, resuming could recreate vouchers that were deleted after the backup. The admin refreshes first, then decides.
- A restore test is part of release acceptance.
- The router's User Manager database is backed up separately on the router (documented for the admin, not automated).

## 8. API design

Base path `/api/v1`. JSON. Errors use `ProblemDetails` with a stable `code` (for example `router.unreachable`, `batch.conflict`). Times are UTC ISO 8601. Lists are paged.

| Method and path | Purpose |
|---|---|
| `GET /health` | Liveness (anonymous) |
| `POST /auth/login` | Get a token (anonymous) |
| `POST /auth/logout` | Revoke the current token |
| `POST /auth/password` | Change password |
| `GET, PUT /settings` | Network name, currency |
| `GET, POST /routers` | List, add |
| `GET, PUT, DELETE /routers/{id}` | Read, edit, delete (only without vouchers) |
| `POST /routers/{id}/archive` | Archive |
| `POST /routers/test` | Test unsaved connection details; returns the certificate fingerprint |
| `POST /routers/{id}/test` | Test a saved router: version, package, clock |
| `POST /routers/{id}/refresh` | Start a status refresh |
| `GET, POST /plans` | List, create |
| `GET, PUT /plans/{id}` | Read with versions; edit (may create a version) |
| `POST /plans/{id}/archive` | Archive |
| `POST /batches` | Create and start (`202 Accepted`) |
| `GET /batches`, `GET /batches/{id}` | List, progress |
| `POST /batches/{id}/resume` | Resume |
| `POST /batches/{id}/cancel` | Cancel unsent vouchers |
| `POST /batches/{id}/regenerate-failed` | New codes for failed vouchers |
| `GET /batches/{id}/pdf` | Export batch |
| `GET /vouchers` | Search and filter, cursor paging, no passwords |
| `GET /vouchers/{id}` | Detail, including password |
| `POST /vouchers/disable`, `/enable`, `/delete` | Bulk by IDs (max 500), result per voucher |
| `POST /vouchers/pdf` | Export selected vouchers |
| `POST /routers/{id}/import/preview` | Read-only preview |
| `POST /routers/{id}/import` | Import selected profiles |

Refresh and import can be slow. They return `202` with a URL to poll (`GET /operations/{id}`).

## Assumptions

1. Exactly one application instance runs against one database.
2. The server may be Windows or Linux; both are supported.
3. The API is reachable only from the local network and is never exposed to the internet.
4. The eventual frontend sends the token in the `Authorization` header.
5. The server clock is correct; router clock offset is measured against it.
6. A few routers and one admin: no need for horizontal scaling.
