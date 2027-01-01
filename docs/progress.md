# Progress

## Done
- **M1 Foundation** (T04 to T07), branch `feature/m1-foundation`. Waiting for the user to build, test and merge.
  - T04 solution skeleton, `/health`, OpenAPI, `ProblemDetails` with a `code`
  - T05 DbContext, entities, first migration (hand-written), startup backup and WAL
  - T06 `admin` console command, login, logout, password change, throttling
  - T07 `ISecretProtector`, key ring in the data folder

## Next
- **M2 Routers** (T08 to T10). Do not start until M1 is merged.
  - Add `RouterOs:AllowedWriteHosts` (empty by default).
  - Add `tik4net` with a pinned version.

## Open issues
- nuget.org is blocked in the build environment. M1 was only compile-checked against stand-ins for the
  packages, and the DbContext, migration and snapshot were not compiled at all. Allow `api.nuget.org`
  in the environment before M2 if possible.
- The default branch is `master`; `CLAUDE.md` says `main`. Rename the branch or update `CLAUDE.md`.
- `xunit` 2.9.3 is used because it works with `dotnet test` without extra setup. Moving to `xunit.v3` can be decided later.

## Decisions taken in M1
- The data folder is `App_Data`; `data` would collide with the `Data` source folder on Windows.
- `/openapi/v1.json` requires a token, following FR-A3.
- The login limit counts every attempt, not only failed ones (built-in rate limiter).
- `plans.current_version_id` has a restricting foreign key.
- Admin passwords are 10 to 128 characters.

## Assumptions
1. The user builds with .NET SDK 10.0 and has access to nuget.org.
2. No database with real data exists yet, so the first migration can still be replaced.
