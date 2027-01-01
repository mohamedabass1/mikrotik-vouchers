# Pending verification

Everything written or designed but not proven. Remove a line only after the user confirms it.

## 1. Application: checks never run

| # | Check | Note |
|---|---|---|
| P1 | `dotnet restore` resolves the pinned versions | Versions came from web search |
| P2 | `dotnet build` succeeds with no vulnerability warnings | No real build has happened |
| P3 | `dotnet ef migrations add InitialCreate` works | Replaces the hand-written migration |
| P4 | The migration applies to an empty file and matches the model | `SchemaTests` |
| P5 | `HealthAndOpenApiTests` pass | T04 |
| P6 | `SchemaTests` pass | T05 |
| P7 | `AuthTests` pass | T06 |
| P8 | `SecretProtectionTests` pass | T07 |
| P9 | The application starts over HTTPS; `admin create`, `reset-password` and login work by hand | Never run |
| P10 | Hidden password input works in a real console | No automated test |
| P11 | The database is backed up before a later migration | No automated test; needs a second migration |
| P12 | Restore on another machine decrypts stored secrets | With T24 |

## 2. Router: skipped (CHR) and (manual) checks

| Task | Check |
|---|---|
| T01 | (CHR) A test user logs in through RADIUS and usage appears in User Manager |
| T02 | (CHR) Experiments E1 to E4, each reproduced twice. **Gate before any write to a real router** |
| T03 | (CHR) Experiments E5 to E8 |
| T09 | (CHR) Connect over plain API and API-SSL |
| T10 | (CHR) Add the router |
| T12 | (CHR) Change a profile value in Winbox; the batch stops |
| T16 | (CHR) Kill the application and unplug the network mid-batch |
| T20 | (CHR) Disable, enable and delete on the router |
| T21 | (manual) Print sample pages, check legibility, review the QuestPDF licence |
| T23 | (CHR) Import hand-made users |
| T24 | (manual) Restore on a clean machine and decrypt |
| T25 | (manual) Install on a clean offline machine |
| T27 | (manual) Spare physical router, then the live router, each step approved; E8 and E9 on hardware |

## 3. RouterOS behaviour: none verified

Details and confidence levels are in `routeros.md`.

| Area | Unverified |
|---|---|
| Connection | Ports 8728/8729; sentence protocol and reply types; `/login` with `name` and `password` (6.43+); certificate needed on `api-ssl`; anonymous-DH mode cannot be used by .NET; non-ASCII text |
| Read commands | Resource, package, clock, customer, profile, limitation, link, user and session paths and property names; query by `username`; `.proplist` |
| Write commands | Add profile, limitation, link and user; `username` vs `name`; `create-and-activate-profile`; `user/set disabled`; `user/remove` |
| Values | `override-shared-users=1`; `starts-at=logon`; `rate-limit-rx`/`tx` direction; duration and number formats |
| Behaviour | Detecting an assigned, not yet started profile; cost of assigning twice; how first use and expiry appear; whether expiry updates without a login; whether first-login or end time is readable; effect of removing old sessions on counters |
| Status | The whole derivation table in `routeros.md` section 4 |
| Limits | Transfer limit counts download plus upload; uptime limit counts online hours inside validity; empty passwords |
| Effects | Disabling may not end an open session; username case sensitivity; speed and safe pause with 2,000 users; clock after reboot without NTP |
| Failures | Behaviour of `!trap`, `!fatal`, router reboot and incomplete replies |
| Accounts | Which policies the API account needs; whether it may use the User Manager customer |
| Environment | A v6 CHR with a matching User Manager package can be obtained; 6.43 to 6.49 behave alike; Hotspot to User Manager RADIUS works on the live router |
| v7 | The differences listed in `routeros.md` section 6 |

## 4. Commands in the docs that were never executed

- README "Configure a router": certificate, `api-ssl`, API group and user.
- `local-testing.md`: RADIUS setup and experiment commands.
- README application commands (restore, build, test, run, sign in, generate migration).

## 5. Library and licence claims

| Claim | Where |
|---|---|
| `tik4net`: maintained, Apache 2.0, async, cancellation, certificate callback (read in source, not run) | `architecture.md` |
| QuestPDF Community licence terms and right-to-left support; PDFsharp Arabic support | `architecture.md` |
| SQLite is enough for 500,000 vouchers, under 1 GB; search under 1 s | `database.md`, T26 |

## Assumptions
1. Section 3 summarises `routeros.md` and the other documents; where they differ, `routeros.md` has the detail.
