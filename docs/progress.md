# Progress

Nothing is marked "tested" until the user says so. Last updated: 2027-01-01.

## Where we are

Current milestone: **M1 Foundation**, branch `feature/m1-foundation`,
[pull request #1](https://github.com/mohamedabass1/mikrotik-vouchers/pull/1) (open, not merged).

## Written but untested

| Task | What exists |
|---|---|
| T04 | Solution skeleton, `/health`, OpenAPI, `ProblemDetails` with a `code` |
| T05 | DbContext, entities, hand-written migration and snapshot, startup backup and WAL |
| T06 | `admin create` / `reset-password`, login, logout, password change, rate limit |
| T07 | `ISecretProtector`, key ring in the data folder |

Tests for these are in `tests/Vouchers.Tests`. None has been run.

## In progress

M1 code is complete. It is waiting on the user.

**Exact next step (user):** on `feature/m1-foundation`, run the commands in README
"Generate the first migration", commit the generated files, then report the output of `dotnet build`
and `dotnet test`. After that: fix what fails, and the user merges.

## Next milestone

**M2 Routers** (T08 to T10). Do not start until M1 is merged. It adds `IRouterGateway`, the fake gateway,
`tik4net` (pinned) and `RouterOs:AllowedWriteHosts` (empty by default).

## Open issues

- The migration in the repository is hand-written and must be replaced before the merge.
- Package restore and a real build have never happened. An earlier session compiled most of the API and
  test sources against hand-written stand-ins for the packages; `VouchersDbContext`, the migration and
  the snapshot were not compiled at all. This proves nothing about the real build.
- The default branch is `master`, while the rules say `main`. The user decides whether to rename it.
- One deviation waits for approval: token handling is in `Features/Auth`, not `Security/` (see decisions).

## Assumptions
1. The user builds with .NET SDK 10.0 and has access to nuget.org.
2. No database with real data exists yet, so the first migration can still be replaced.
