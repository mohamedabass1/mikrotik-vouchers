# Progress

Nothing is marked "tested" until the user says so. Last updated: 2027-01-01.

## Where we are

Current milestone: **M1 Foundation**, branch `feature/m1-foundation`,
[pull request #1](https://github.com/mohamedabass1/mikrotik-vouchers/pull/1) (open, waiting for the user to merge).

## Tested

On 2027-01-01 the user generated the first migration (`db5f04f`), tested the branch and reported no errors.

| Task | What exists |
|---|---|
| T04 | Solution skeleton, `/health`, OpenAPI, `ProblemDetails` with a `code` |
| T05 | DbContext, entities, generated migration, startup backup and WAL |
| T06 | `admin create` / `reset-password`, login, logout, password change, rate limit |
| T07 | `ISecretProtector`, key ring in the data folder |

Checks not covered by that report are listed in `pending-verification.md` (P9 to P12).

## Exact next step

The user merges pull request #1. Then start M2 from the updated default branch.

## Next milestone

**M2 Routers** (T08 to T10). Do not start until M1 is merged. It adds `IRouterGateway`, the fake gateway,
`tik4net` (pinned) and `RouterOs:AllowedWriteHosts` (empty by default).

## Open issues

- The default branch is `master`, while the rules say `main`. The user decides whether to rename it.
- One deviation waits for approval: token handling is in `Features/Auth`, not `Security/` (see decisions).

## Assumptions
1. "No errors" means restore, build and the automated tests succeeded.
