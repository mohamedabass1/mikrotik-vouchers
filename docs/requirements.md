# Requirements and Use Cases

Status: **Approved** (optional uptime limit and test environment added)

> **Verification notice.** No RouterOS behaviour in this document has been checked against official documentation or tested on a real router. Items marked ⚠ come from general knowledge of RouterOS v6 and must be verified before any write to a real router (see `routeros.md` and `pending-verification.md`).

## 1. Goal

A self-hosted ASP.NET Core Web API that lets one administrator manage User Manager plans and internet vouchers on MikroTik routers running RouterOS v6 (6.43+), with no internet connection.

## 2. Actor

**Admin**: the single authenticated user. Voucher holders never interact with this system.

## 3. Terms

| Term | Meaning |
|---|---|
| Plan | A sellable offer: speed, validity, data limit, optional uptime limit, price |
| Plan version | An immutable snapshot of a plan's terms. Vouchers always point to a version |
| Batch | Vouchers generated together from one plan version for one router |
| Voucher | A User Manager user (username, password, assigned profile) |
| Provisioning state | Has this voucher reached the router? `Pending`, `Provisioned`, `Failed` |
| Voucher status | What the router says about it (section 6) |

Provisioning state and voucher status are two separate things and are never merged.

## 4. Functional requirements

### 4.1 Routers
- **FR-R1** Add, edit, list and remove routers: name, host, API port, TLS on/off, username, password, User Manager customer (owner) ⚠.
- **FR-R2** Test a connection and report a specific failure: unreachable, TLS error, wrong credentials, insufficient permissions, unsupported version, or missing User Manager package.
- **FR-R3** Report RouterOS version, User Manager package presence and enabled state, and router clock offset from the server.
- **FR-R4** Reject RouterOS versions below 6.43, and reject v7 until it is supported.
- **FR-R5** A router with vouchers can only be archived, not deleted.

### 4.2 Plans
- **FR-P1** Create a plan with: name, download speed, upload speed, validity, data limit, uptime limit, price. Speed, data limit and uptime limit may be unlimited. Validity is required. The uptime limit counts online hours within the validity period ⚠.
- **FR-P2** The data limit counts download and upload together ⚠.
- **FR-P3** Validity starts at first login ⚠.
- **FR-P4** Editing a plan with no vouchers changes it in place. Editing a plan with vouchers creates a new version.
- **FR-P5** Each plan version gets its own router profile and limitation with a unique name. A profile that has vouchers is never modified ⚠.
- **FR-P6** A plan is created on a router the first time a batch needs it there.
- **FR-P7** A plan can be archived. Archived plans cannot generate vouchers.
- **FR-P8** Before using a profile, the system checks that it still matches the plan version. If someone changed it in Winbox, the batch stops with a clear error.

### 4.3 Voucher batches
- **FR-B1** Generate a batch from a router, plan, quantity (1 to 2,000) and code format.
- **FR-B2** Code format: prefix, random length, character set, and password mode (same as username, separate random, or empty ⚠).
- **FR-B3** Codes use a secure random generator and exclude look-alike characters (`0 O 1 l I`).
- **FR-B4** Reject formats whose code space is too small: fewer than 1,000 possible codes for every voucher that will exist with that format.
- **FR-B5** Usernames are unique per router, compared case-insensitively, against both the database and the router.
- **FR-B6** The whole batch is saved to the database before anything is sent to the router.
- **FR-B7** Provisioning runs in the background and reports progress: total, provisioned, pending, failed.
- **FR-B8** An interrupted batch can be resumed, including after an application restart. Resume is always started by the admin. Resume adds no duplicate user and **no duplicate profile assignment**, and loses no voucher ⚠.
- **FR-B9** An existing router user with the same username but not created by this batch is reported as a conflict and never overwritten.

### 4.4 PDF export
- **FR-E1** Export a batch, or a selection of its vouchers, as an A4 PDF using one fixed template.
- **FR-E2** Each card shows: network name, username, password, plan name, validity, data limit, uptime limit (if set), speed, price, serial number.
- **FR-E3** Labels are Arabic (right to left). Codes are left to right in a font that distinguishes characters clearly.
- **FR-E4** Only `Provisioned` vouchers with `Unused` status are exported, so a card that does not work is never printed. Exporting a partial batch states how many were left out.

### 4.5 Search, status and actions
- **FR-S1** Search by username or serial; filter by router, plan, batch, status, provisioning state and creation date. Results are paged.
- **FR-S2** Every status is returned with the time it was read from the router.
- **FR-S3** Refresh status on demand and on a configurable schedule.
- **FR-S4** Disable and enable one or many vouchers. Disabling may not end a session that is already open ⚠. This limitation is shown in the API documentation.
- **FR-S5** Delete one or many vouchers. They are removed from the router and kept in the database marked as deleted, excluded from default searches.
- **FR-S6** Disable, enable and delete require a reachable router. They fail clearly when it is not; they are not queued.
- **FR-S7** Bulk actions report the result for each voucher.

### 4.6 Import
- **FR-I1** Preview an import without saving: users found, profiles found, already known, conflicts.
- **FR-I2** Import users and their profiles. Import only reads from the router.
- **FR-I3** Router profiles become plans marked as imported. Price is unknown until the admin sets it.
- **FR-I4** Running import again creates no duplicates.
- **FR-I5** Users that cannot be mapped (no profile, several profiles, unsupported limits) are listed with the reason, never silently skipped or guessed.
- **FR-I6** The admin chooses which profiles to import, so that non-voucher users (for example monthly subscribers) stay out.

### 4.7 Authentication
- **FR-A1** One admin account, created at first setup. No default password.
- **FR-A2** Log in for a token, change the password, and reset it from the server console.
- **FR-A3** Every endpoint except login and health check requires a token. Repeated failed logins are throttled.

## 5. Use cases

### UC-1 Add a router
1. Admin enters connection details.
2. System connects and runs the checks in FR-R3 and FR-R4.
3. System stores the router with credentials encrypted.

Failures: any FR-R2 error is returned and nothing is stored. A clock offset is a warning, not a failure.

### UC-2 Create or edit a plan
1. Admin enters the terms.
2. System saves the plan, or a new version per FR-P4. No router connection is needed.

### UC-3 Generate a batch
1. Admin chooses router, plan, quantity and format.
2. System validates the format (FR-B4) and saves the batch and all vouchers as `Pending`.
3. System ensures the profile exists and matches (FR-P5, FR-P8).
4. System creates each user, assigns the profile, and marks it `Provisioned`.

Failures:
- Router unreachable: batch stays incomplete and can be resumed.
- Reply lost after a command: resume reads the router state first, then does only the missing step.
- Username conflict (FR-B9): the voucher is marked `Failed`. Admin may regenerate failed vouchers with new codes.
- Admin cancels: unsent vouchers are cancelled; sent ones remain.

### UC-4 Export a PDF
Admin selects a batch or vouchers. System returns the PDF per FR-E4. Works while the router is unreachable, using last known status.

### UC-5 Find and check vouchers
Admin searches. System returns cached status with its read time. If a refresh fails, the old status and time are kept and the router is reported unreachable.

### UC-6 Disable or delete
Admin selects vouchers. System applies the change on the router, then in the database. If a voucher is already gone from the router, delete succeeds and disable reports it as missing.

### UC-7 Import
Admin picks a router, reviews the preview, selects profiles and confirms.

## 6. Voucher status

Derived from router data. When several apply, the first wins.

| Status | Meaning |
|---|---|
| `Missing` | Known in the database but no longer on the router (and not deleted by us) |
| `Disabled` | Disabled on the router |
| `Expired` | Validity ended, data used up or online time used up. The reason is recorded |
| `Active` | First login happened and terms are not used up (not necessarily online now) |
| `Unused` | Never logged in |
| `Unknown` | Never read, or the router data fits none of the above |

⚠ **Highest technical risk.** v6 User Manager has, to my knowledge, no single status field. Status must be inferred from several user properties. This needs an experiment on a test router (never used, logged in, validity expired, data used up, online time used up) before the design is final.

## 7. Non-functional requirements

- **NFR-1 Offline:** no runtime dependency on the internet, including fonts and assets.
- **NFR-2 Security:** router passwords and voucher passwords are encrypted at rest. Secrets never appear in logs. The API is served over HTTPS.
- **NFR-3 Router transport:** binary API; API-SSL when configured, with certificate validation or a pinned fingerprint ⚠.
- **NFR-4 Safety:** router load is limited (controlled concurrency, paced commands) so live users are not affected.
- **NFR-5 Scale:** database searches stay responsive at 500,000 vouchers; all data is scoped by router. This applies to the application, not to what one router can hold.
- **NFR-6 Reliability:** restart at any moment loses no batch data.
- **NFR-7 Portability:** router logic sits behind an interface so v7 can be added.
- **NFR-8 Licensing:** only libraries whose licences allow later commercial sale, with any conditions recorded.
- **NFR-9 Documentation:** every endpoint appears in OpenAPI.

## 8. Risks

| Risk | Impact | Mitigation |
|---|---|---|
| Status cannot be reliably inferred on v6 | Wrong status shown, wrong cards printed | Run the experiment early |
| Router clock resets after power loss (many boards lack a battery clock, and there may be no internet for NTP) | Vouchers expire too early or never | Check offset (FR-R3), warn, recommend a local time source |
| Resume assigns a profile twice | Customer gets double validity or data (lost money) | Check existing assignment before assigning; test by interrupting |
| Small router is slow or runs out of storage with many users | Slow batches, unstable network | Measure on hardware, limit batch size, pace commands |
| No safe test environment | Damage to the live network | Use a separate test router or virtual RouterOS |

## 9. Out of scope

Frontend, resellers, financial reports, thermal printing, template designer, licensing, local Hotspot users, PPPoE, Hotspot/RADIUS configuration, RouterOS v7 (next phase). Also: payments, ending open sessions, QR codes, and backup of the router's User Manager database.

## 10. Decided questions

- Plans have an optional uptime (online hours) limit.
- Development and testing use a RouterOS v6 CHR virtual machine with the User Manager package, then a spare physical router before release. The live router is not used for testing.

## Assumptions

1. One voucher allows one device at a time (shared users = 1).
2. One currency; price is a decimal number and is stored only in the database.
3. Printed cards use Arabic labels.
4. Speed is a fixed download/upload rate: no burst, no time-of-day rules.
5. The router already has a User Manager customer (owner) that the API account may use.
6. The API account on the router has enough permissions to read and write User Manager.
7. The application is the only tool creating vouchers after import. Changes made in Winbox are detected at refresh, not prevented.
8. 2,000 vouchers per batch is enough; the limit is configurable.
