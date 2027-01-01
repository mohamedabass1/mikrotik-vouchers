# Roadmap

Status: **Approved**

## Rules for every task

A task is written when its code, tests and docs are complete and OpenAPI is up to date. It is done only when the user confirms that its acceptance criteria are met, its test passes and all earlier tests still pass. Anything learned about RouterOS is recorded in `routeros.md`.

Router writes run against the CHR test VM only. A physical router needs explicit approval each time.

Tests are automated unless marked **(CHR)** or **(manual)**.

**Change approved for browser-based building:** code for T04 to T26 is written before T01 to T03 run. The T02 gate moves from "before writing the adapter" to **"before any write to a real router"**. See `CLAUDE.md`, Build mode. Risk accepted: the adapter, resume and status logic may need rework after the experiments.

## M0. Remove the biggest risks

T01 to T03 decide whether the design holds. M1 may run in parallel; See the change above.

| ID | Task | Acceptance criteria | Test |
|---|---|---|---|
| T01 | Build the lab: CHR v6, User Manager, Hotspot and a test client | A test user logs in through RADIUS and usage appears in User Manager | (CHR) One successful login |
| T02 | Experiments E1 to E4 | Documented: exact commands, `name` vs `username`, how to detect an assigned profile, how first use and expiry appear. Replies saved as fixtures | (CHR) Each result reproduced twice. **Gate:** if assignment or expiry cannot be detected, redesign before continuing |
| T03 | Experiments E5 to E8 | Documented: disable behaviour, rate direction, case sensitivity, timing for 2,000 users | (CHR) Results recorded |

## M1. Foundation

| ID | Task | Acceptance criteria | Test |
|---|---|---|---|
| T04 | Solution skeleton, health, OpenAPI, `ProblemDetails` errors | Builds and runs; OpenAPI lists `/health` | Integration test calls both |
| T05 | DbContext, entities, first migration | Schema matches `database.md`; foreign keys enforced | Migrate an empty file; unique and restrict violations fail |
| T06 | Admin console command, login, logout, password change, throttling (FR-A1 to A3) | No default account; only token hashes stored; password change revokes tokens | Wrong password, expired, revoked and throttled cases |
| T07 | Secret encryption with a persisted key ring | No plaintext secret in the database or logs | Round trip after restart; inspect the raw database |

## M2. Routers

| ID | Task | Acceptance criteria | Test |
|---|---|---|---|
| T08 | `IRouterGateway`, neutral models, fake gateway | No RouterOS types outside `Vouchers.RouterOs`; fake can fail at any chosen step | Architecture test on references |
| T09 | v6 connection with `tik4net`: login, pinned TLS, timeouts, error mapping, development allow-list | Each FR-R2 failure has its own error code; writes to unlisted hosts are refused | Unit tests for mapping; (CHR) plain and API-SSL |
| T10 | Router endpoints, connection test, settings (FR-R1 to R5) | Version, package and clock offset reported; password never returned | Fake gateway tests; (CHR) add the router |

## M3. Plans

| ID | Task | Acceptance criteria | Test |
|---|---|---|---|
| T11 | Plans and versioning (FR-P1, P4, P7) | Unused plan edits in place; used plan gets a new version; old vouchers unchanged | Both paths, plus concurrent edit and batch creation |
| T12 | Ensure profile (FR-P5, P6, P8) | Creates, completes a partial profile, and stops on changed values | Fake failure after each step; (CHR) change a value in Winbox |

## M4. Batches

| ID | Task | Acceptance criteria | Test |
|---|---|---|---|
| T13 | Code generator and format rules (FR-B2 to B5) | Secure random, no look-alikes, weak formats rejected | Unit tests on boundaries and collisions |
| T14 | Create batch | All vouchers saved in one transaction; repeated request ID returns the same batch | Forced failure leaves nothing; duplicate request |
| T15 | Provisioning worker and progress (FR-B6, B7, B9) | One operation per router; conflicts are never overwritten | Fake gateway: traps and conflicts |
| T16 | Resume, cancel, regenerate failed (FR-B8) | No duplicate user or assignment, no lost voucher; no automatic resume | Interrupt at **every** step, including lost replies; (CHR) kill the app and unplug the network mid-batch |

## M5. Status and actions

| ID | Task | Acceptance criteria | Test |
|---|---|---|---|
| T17 | Translate v6 data into facts and status | Matches `routeros.md` §4 as corrected by T02 | Unit tests from real fixtures |
| T18 | Refresh, schedule, `operations` (FR-S2, S3) | A failed or partial read changes no status; read time returned | Fail halfway through a list |
| T19 | Search and filter (FR-S1) | All filters and cursor paging work; no passwords in lists | Query tests; indexes confirmed with the query plan |
| T20 | Disable, enable, delete (FR-S4 to S7) | Per-voucher results; fails clearly when unreachable | Unreachable and already-missing cases; (CHR) verify on router |

## M6. PDF and import

| ID | Task | Acceptance criteria | Test |
|---|---|---|---|
| T21 | A4 PDF with Arabic labels (FR-E1 to E4) | Only usable vouchers; works offline; QuestPDF licence reviewed | Selection tests; generate 2,000 cards; (manual) print sample pages and check legibility |
| T22 | Import preview (FR-I1, I5, I6) | Writes nothing to router or vouchers; unmapped users listed with reasons | Fake data with every unsupported case |
| T23 | Import apply (FR-I2 to I4) | Running twice adds nothing | Repeat import; (CHR) import hand-made users |

## M7. Release

| ID | Task | Acceptance criteria | Test |
|---|---|---|---|
| T24 | Backup and restore | Daily backup with keys; documented restore | (manual) Restore on a clean machine and decrypt |
| T25 | Packaging: service install, HTTPS certificate, install guide | Runs after reboot with no internet | (manual) Install on a clean offline machine |
| T26 | Load test with 500,000 vouchers | Record search and refresh times and database size; proposed target: search under 1 s | Seeded database |
| T27 | Spare physical router, then the live router | E8 and E9 repeated on hardware; on live: connect and import preview first, then a 5-voucher batch, **each step approved** | (manual) One card sold to yourself works end to end |

## After the MVP: RouterOS v7

Repeat the experiments on a v7 CHR, add a second `IRouterGateway`, and run the same gateway tests against both.

## Assumptions

1. One developer working through tasks in order; no time estimates are given.
2. A test client for T01 can be a second VM.
3. A spare physical router will be available before T27.
4. The 1 s search target is a proposal, not a stated requirement.
