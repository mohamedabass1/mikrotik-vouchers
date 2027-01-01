# Pending verification

Everything that has been written but not proven. Remove a line only after it has been checked.

## M1: application (the user runs these)

| # | Check | Why it is pending |
|---|---|---|
| P1 | `dotnet restore` resolves the pinned package versions | nuget.org was unreachable; versions come from web search |
| P2 | `dotnet build` succeeds with no vulnerability warnings | Only a compile check against hand-written stand-ins; `VouchersDbContext`, the migration and the snapshot were not compiled |
| P3 | `dotnet test` passes | No test has been run |
| P4 | The migration applies and `Model_matches_the_migrations` passes | Migration and snapshot are hand-written |
| P5 | The application starts, `admin create` works, login works | The application has never been run |
| P6 | `/openapi/v1.json` lists all endpoints | Not run |
| P7 | Restore on another machine decrypts stored secrets | Planned with T24 |

## Router (skipped: no router while coding)

| Task | Check |
|---|---|
| T01 | (CHR) Lab: a test user logs in through RADIUS and usage appears in User Manager |
| T02 | (CHR) E1 to E4: commands, `name` vs `username`, assigned profile detection, first use and expiry. **Gate before any write to a real router** |
| T03 | (CHR) E5 to E8: disable behaviour, rate direction, case sensitivity, 2,000 users |
| T09 | (CHR) Connect over plain API and API-SSL |
| T10 | (CHR) Add the router |
| T12 | (CHR) Change a profile value in Winbox and confirm the batch stops |
| T16 | (CHR) Kill the application and unplug the network mid-batch |
| T20 | (CHR) Verify disable, enable and delete on the router |
| T21 | (manual) Print sample pages and check legibility; review the QuestPDF licence |
| T23 | (CHR) Import hand-made users |
| T24 | (manual) Restore on a clean machine and decrypt |
| T25 | (manual) Install on a clean offline machine |
| T27 | (manual) Spare physical router, then the live router, each step approved; E8 and E9 on hardware |
| README | (CHR) The API account and API-SSL commands under "Configure a router" |

## Assumptions
1. The stand-ins used for the compile check match the real package signatures; only a real build proves it.
