# Database

Status: **Approved**

SQLite through EF Core.

## 1. Conventions

- Keys are `INTEGER` auto-increment.
- Times are UTC, stored as `INTEGER` Unix milliseconds, so they sort and compare correctly.
- Money is `INTEGER` in thousandths of the currency unit (`price_milli`). SQLite has no true decimal type.
- Speeds are bits per second, data is bytes, durations are seconds. `NULL` means unlimited.
- Upload and download are named from the **customer's** point of view.
- Enums are stored as text.
- `*_enc` columns are encrypted. `*_key` columns hold a lower-cased value for comparison.

## 2. Relationships

```mermaid
erDiagram
    ROUTER ||--o{ BATCH : receives
    ROUTER ||--o{ VOUCHER : holds
    ROUTER ||--o{ ROUTER_PROFILE : has
    ROUTER ||--o{ OPERATION : runs
    PLAN ||--|{ PLAN_VERSION : has
    PLAN_VERSION ||--o{ ROUTER_PROFILE : "appears as"
    PLAN_VERSION ||--o{ BATCH : used_by
    PLAN_VERSION ||--o{ VOUCHER : defines
    BATCH |o--o{ VOUCHER : contains
    ADMIN ||--o{ AUTH_TOKEN : owns
```

## 3. Tables

### admin, auth_tokens, settings

| Table | Columns |
|---|---|
| `admin` | id, username, password_hash, created_at |
| `auth_tokens` | id, admin_id, token_hash (unique), created_at, expires_at, revoked_at |
| `settings` | id (single row), network_name, currency_code |

### routers

| Column | Notes |
|---|---|
| id, name | name is unique |
| host, port, use_tls | |
| tls_fingerprint | pinned certificate, null without TLS |
| username, password_enc | |
| um_customer | User Manager owner ⚠ |
| ros_version | last detected |
| clock_offset_seconds | |
| last_connected_at, last_error_code | |
| last_refresh_at | last **successful** full status refresh |
| archived_at | |

### plans and plan_versions

`plans`: id, name, is_imported, current_version_id, created_at, archived_at.

`plan_versions` (rows are never updated once a batch or voucher refers to them):

| Column | Notes |
|---|---|
| id, plan_id, version_no | unique (plan_id, version_no) |
| download_bps, upload_bps | nullable |
| validity_seconds | required for new plans; nullable only for imported ones |
| data_limit_bytes | nullable, download and upload together |
| uptime_limit_seconds | nullable |
| price_milli | nullable only for imported plans |
| created_at | |

The name lives on `plans`, so renaming does not create a version.

### router_profiles

Maps a plan version to what exists on one router.

| Column | Notes |
|---|---|
| id, router_id, plan_version_id | unique (router_id, plan_version_id) |
| profile_name | unique (router_id, profile_name) |
| limitation_name | null if the profile has none |
| created_at, verified_at | |

New names are `vm-{planId}-{versionNo}-{random}`. The random part avoids colliding with a profile left on the router when a restored database reuses IDs. Imported profiles keep their own names.

### batches

| Column | Notes |
|---|---|
| id | |
| client_request_id | unique |
| router_id, plan_version_id, quantity | |
| code_prefix, code_length, charset, password_mode | |
| state | `Pending`, `Running`, `Interrupted`, `Completed`, `CompletedWithFailures`, `Cancelled` |
| error_code, created_at, finished_at | |

Progress counts are queried from `vouchers`, not stored, so they cannot drift.

### vouchers

| Column | Notes |
|---|---|
| id | also the printed serial number |
| router_id, plan_version_id | |
| batch_id | null for imported vouchers |
| username, username_key | |
| password_enc | null means unknown; an empty password is an encrypted empty string |
| provisioning_state | `Pending`, `Provisioned`, `Failed`, `Cancelled` |
| send_attempted_at | committed **before** the first command for this voucher |
| failure_code | |
| status | `Unknown`, `Unused`, `Active`, `Expired`, `Disabled`, `Missing`; only meaningful when `Provisioned` |
| status_reason | `Validity`, `Data`, `Uptime` |
| status_read_at | when the router was last read |
| first_login_at | nullable; only if the router provides it ⚠ |
| used_bytes, used_seconds | nullable, last read |
| created_at, deleted_at | |

### operations

Tracks refresh and import jobs: id, router_id, type, state, result_json, error_code, created_at, finished_at. `result_json` never contains passwords. Rows older than 30 days are purged.

## 4. Indexes

| Index | Serves |
|---|---|
| vouchers unique (router_id, username_key) where deleted_at is null | uniqueness, refresh matching |
| vouchers (username_key) | search across routers |
| vouchers (batch_id, provisioning_state) | resume, progress |
| vouchers (router_id, status, id) | filtering |
| vouchers (plan_version_id) | filter by plan |
| vouchers (created_at) | date filter |
| batches (router_id, created_at) | listing |

Username search is by **prefix**, written as a range query so the index is used. A "contains" search would scan every row.

## 5. Rules that protect data

1. **Creating a batch** inserts the batch and all its vouchers in one transaction. A username collision regenerates the code before commit.
2. **Before sending** a voucher, `send_attempted_at` is committed. Without it, an existing router user with that name is a conflict.
3. **Editing a plan** checks for references and writes in the same transaction: no references means update in place, otherwise insert a new version. A batch created at the same moment cannot slip between.
4. **Deleting** is soft for vouchers. The router is changed first, then `deleted_at` is set. If the second step is lost, the next refresh shows `Missing` and deleting again succeeds.
5. **Refresh** updates in chunks and sets `routers.last_refresh_at` only when the whole run succeeds.
6. Foreign keys are enforced and use `RESTRICT`; nothing cascades.

## 6. Size and migrations

- 500,000 vouchers is expected to stay under 1 GB ⚠ (estimate; measure with seeded data).
- Migrations run at startup, after an automatic backup of the database.
- Migrations are generated with `dotnet ef`, never written by hand. A migration that is on `main` is never edited.

## Assumptions

1. One currency, with at most three decimal places.
2. Usernames differing only in letter case are treated as the same ⚠. If a router already holds such a pair, import reports a conflict.
3. Only the latest status is kept; no status history or session history.
4. An imported profile may have no validity (for example a data-only card). This is allowed for imports only.
5. A deleted voucher's username may be used again.
