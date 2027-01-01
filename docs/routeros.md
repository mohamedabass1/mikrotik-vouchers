# RouterOS Integration

Status: **Approved**

> **Nothing here is verified against official documentation or a router.** Each command carries a level: **Seen in code** (also found in third-party v6 code, see below), **Likely** or **Uncertain** (both from memory). Code may be written before a command is verified, but no command is used against a real router until it passes on a v6 CHR (section 7).
> Documentation to check against: the "Manual:User Manager" and "Manual:API" pages on `wiki.mikrotik.com`.

### Third-party sources (not official)

- [`phainamikaze/mktgen`](https://github.com/phainamikaze/mktgen): PHP, written in 2014, calls the v6 User Manager over the API. Old; the exact RouterOS version is not stated, and we did not run it.
- [`danikf/tik4net`](https://github.com/danikf/tik4net): C# library. Its User Manager definitions cover **v7 only**.

**Conflict to settle in E1:** `mktgen` adds a user with `=name=`, while my recollection for late 6.x is `username`. **Choice:** send `username`, accept either when reading, and confirm on CHR before any write to a real router.

## 1. Connection

| Topic | Design | Confidence |
|---|---|---|
| Ports | 8728 plain, 8729 API-SSL; both configurable | Likely |
| Protocol | Sentences of length-prefixed words; replies `!re`, `!done`, `!trap`, `!fatal` | Likely |
| Login (6.43+) | `/login` with `=name=` and `=password=` | Likely |
| TLS | Router needs a certificate on the `api-ssl` service; fingerprint pinned | Likely |
| Text encoding | Use ASCII only for names, usernames and passwords sent to the router | Uncertain how non-ASCII behaves |

One connection per operation or batch, closed afterwards. No connection pool.

## 2. Commands

Paths are in API form. In the terminal, `/tool/user-manager/user` is `/tool user-manager user`.

| Purpose | Command and main properties | Writes | Confidence |
|---|---|---|---|
| Version | `/system/resource/print` → `version` | | Likely |
| Package | `/system/package/print` → `user-manager`, `disabled` | | Likely |
| Clock | `/system/clock/print` → `date`, `time`, `gmt-offset` | | Likely |
| Owners | `/tool/user-manager/customer/print` | | Likely |
| List profiles | `/tool/user-manager/profile/print` | | Seen in code |
| List limitations | `/tool/user-manager/profile/limitation/print` | | Likely |
| List links | `/tool/user-manager/profile/profile-limitation/print` | | Likely |
| Add profile | `.../profile/add`: `name`, `owner`, `validity`, `starts-at=logon`, `override-shared-users=1` | yes | Likely, except the last |
| Add limitation | `.../limitation/add`: `name`, `owner`, `transfer-limit`, `uptime-limit`, `rate-limit-rx`, `rate-limit-tx` | yes | Likely |
| Link them | `.../profile-limitation/add`: `profile`, `limitation` | yes | Likely |
| List users | `/tool/user-manager/user/print` with `=.proplist=` | | Seen in code (without `.proplist`) |
| Find user | same, with query `?username=...` | | Likely |
| Add user | `.../user/add`: `customer`, `username`, `password`; returns the new `.id` | yes | Seen in code, except `username` (see above) |
| Assign profile | `.../user/create-and-activate-profile`: `numbers` (the user's `.id`), `customer`, `profile` | yes | Seen in code |
| Disable/enable | `.../user/set`: `.id`, `disabled` | yes | Likely |
| Delete | `.../user/remove`: `.id` | yes | Likely |
| Sessions | `/tool/user-manager/session/print` | | Likely; properties uncertain |

Notes:
- `rate-limit-rx` is what the router receives, which is the customer's **upload**; `tx` is the download. Uncertain, test it.
- Price is not sent to the router; the database owns prices.
- Durations (`4w2d`, `1d00:00:00`) and large numbers need a tolerant parser with unit tests from real replies.
- `.id` values are not stored. Look the user up by username before acting.

## 3. Operations

### 3.1 Ensure profile
1. Save the `router_profiles` row (with the names) before sending anything.
2. Create whatever is missing: limitation, then profile, then link.
3. Read all three back and compare with the plan version.
4. Missing pieces are completed (an interrupted earlier run). **Different values stop the batch**; nothing is overwritten.

### 3.2 Provision one voucher
1. Commit `send_attempted_at`.
2. Read the user. If absent, add it.
3. Check whether the profile is assigned. If not, assign it.
4. Read back, then mark `Provisioned`.

⚠ Step 3 depends on being able to detect an assigned but not yet started profile. If `actual-profile` does not show it, another reliable signal must be found (experiment E2). **Until then, resume must not be used against a real router**; if assignment is unknown, it stops.

## 4. Status derivation (hypothesis)

Evaluated in order. All of it is **Uncertain** until E3 to E5 pass.

| Condition | Status |
|---|---|
| User absent after a complete read | `Missing` |
| `disabled=true` | `Disabled` |
| No usage: no uptime, no bytes, never seen | `Unused` |
| Used, and `actual-profile` empty | `Expired`; reason from usage against limits, else `Validity` |
| Used, and `actual-profile` set | `Active` |
| Anything else | `Unknown` |

Open points: whether expiry updates without a new login attempt; whether the first login time or end time is readable anywhere; whether removing old sessions changes usage counters.

## 5. Failure handling

| Failure | Behaviour |
|---|---|
| Cannot connect (5 s timeout) | Operation fails; cached status kept with its time |
| Wrong password or certificate mismatch | No retry; report clearly |
| Read times out (30 s; 120 s for full lists) | Retry twice with increasing delay |
| **Write times out or connection drops** | Never resend blindly. Reconnect, read, then do only what is missing |
| `!trap` on one voucher | Mark that voucher `Failed`, continue; stop the batch after 5 consecutive traps |
| `!fatal` or router reboot | Batch becomes `Interrupted` |
| Reply incomplete (no `!done`) | Discard the whole result |
| Unreadable property | That fact is "unknown"; never guess |
| Router has far fewer users than the database (reset or restored router) | Warn; never delete or recreate automatically |

Load: one operation per router, a configurable pause between writes (start at 100 ms), and only the needed properties requested.

## 6. What will differ in v7

The v7 names for the menu, username property, start of validity and user profiles are **Seen in code** (`tik4net`). The rest is **Uncertain**.

| Area | v6 | v7 |
|---|---|---|
| Menu | `/tool/user-manager` | `/user-manager` |
| Username property | `username` | `name` |
| Owners | customers | removed |
| Start of validity | `starts-at=logon` | `starts-when=first-auth` |
| Assigned profiles | a command on the user | `/user-manager/user-profile`, with state and end time |
| Status | inferred | much more direct |
| Transport | binary API | binary API still works; REST also available |
| Data | | upgrading needs a User Manager database migration |

The v7 work is a second `IRouterGateway` on the same library. Schema changes should not be needed.

## 7. Verification on CHR

Run **only on the test VM**. A test client is needed to log in: Hotspot on the CHR with a second VM, or a RADIUS test tool.

| # | Experiment | Answers |
|---|---|---|
| E1 | Create limitation, profile, link, user; assign the profile, by terminal and then by API | Exact commands and parameters |
| E2 | Print the user before and after assigning; assign a second time | How to detect assignment; cost of a duplicate |
| E3 | Log in once, print user and sessions | What marks first use |
| E4 | Use short limits (5 min validity, 1 MB, 2 min uptime) and print after each expires, with and without a new login | How expiry appears |
| E5 | Disable a connected user | Whether the session continues |
| E6 | Download and upload a file with unequal rate limits | rx/tx direction; transfer limit counts both |
| E7 | Add two names differing only in case | Case sensitivity |
| E8 | Create 2,000 users and list them | Speed, memory, safe pause |
| E9 | Reboot without NTP and check the clock | Clock behaviour (physical router only) |

For E2 to E4, save the output of:

```
/tool user-manager user print detail
/tool user-manager session print detail
```

Saved API replies become test fixtures for the parser.

## Assumptions

1. A CHR v6 image and its matching User Manager package can be obtained and run ⚠.
2. The target routers run a late 6.x release; differences between 6.43 and 6.49 in these menus are small ⚠.
3. RADIUS between Hotspot and User Manager already works on the live router.
4. Nobody else writes to User Manager during a batch.
