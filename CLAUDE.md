# CLAUDE.md

ASP.NET Core Web API (.NET 10) that manages MikroTik **User Manager** plans and vouchers on **RouterOS v6 (6.43+)**. Own network first, possibly sold later. v7 is the next phase.

## Read first

`docs/requirements.md`, `docs/architecture.md`, `docs/database.md`, `docs/routeros.md`, `docs/roadmap.md`. They are approved; this file is a summary. If code must differ from them, say why, get approval, and update the doc.

## Before changing anything

- Read `docs/progress.md`, `docs/decisions.md` and the recent git log.
- Check the existing code first, and follow its naming and structure.
- These rules apply to every AI assistant and developer working here, not only Claude.

## Role and communication

- Act as technical lead with RouterOS experience. Challenge decisions that are wrong or overcomplicated.
- Reply to the user in **Arabic**. Write docs, code and identifiers in **English**.
- Decide yourself on anything easy to change later. Ask only when it cannot be inferred and a wrong guess is costly (data loss, live router, money, redesign). Include a recommendation.
- List important assumptions at the end of each doc file.

## Router safety (never break these)

- **Never run a command that changes a real router without explicit approval**, every time. Writes are otherwise for the CHR test VM only.
- RouterOS behaviour is unverified until checked against official MikroTik documentation or tested. Flag it, and record findings in `docs/routeros.md`.
- Router writes are refused **in every environment** unless the host is in `RouterOs:AllowedWriteHosts`, which is empty by default.
- Never resend a write blindly: read the router first, then do only what is missing.
- Import only reads. Never overwrite or "fix" an existing router user or profile.

## Decisions

- API only; all business logic server-side; OpenAPI for every endpoint.
- Runs on the local network without internet. One admin; opaque revocable bearer token.
- Modular monolith: `Vouchers.Api` (feature folders), `Vouchers.RouterOs`, `Vouchers.Tests`.
- SQLite (WAL) with EF Core; `BackgroundService`; `tik4net` low-level commands; QuestPDF (check licence before selling).
- Router access only through `IRouterGateway`, which returns neutral facts. No RouterOS types or commands outside `Vouchers.RouterOs`.
- One operation at a time per router; single application instance.
- Validity starts at first login. Plans may have an optional uptime limit.
- A plan with vouchers is never edited: create a new version with its own router profile.
- Router is the truth for voucher status; database is the truth for plans, batches and prices.
- Provisioning state and voucher status are separate.

## Data rules

- Save the whole batch before sending. Commit `send_attempted_at` before a voucher's first command.
- Resume is manual and adds no duplicate user or profile assignment.
- A failed or partial read changes no status. Show cached status with its read time.
- Router and voucher passwords are encrypted; secrets never appear in logs.
- Vouchers are soft-deleted. Foreign keys restrict; nothing cascades.
- UTC times; money as integer thousandths.

## Build mode (no router available while coding)

The user runs the router experiments and local tests later. This replaces the T02 gate in the roadmap.

- Implement T04 to T26 one milestone per pull request, without waiting for approval between tasks inside a milestone. Skip T01 to T03, T27 and every **(CHR)** or **(manual)** check, and list each in `docs/pending-verification.md`.
- Write the v6 adapter now. Keep every unverified behaviour (command names, parameters, property names, profile detection, status facts) in one place in `Vouchers.RouterOs`, so a correction after the experiments is a small change.
- When profile assignment or status cannot be determined, return "unknown" and stop safely. Never assign a profile on a guess.
- Write code and tests only. **Do not install, build, run or test anything**; the user does that. **Never claim something works.**
- Commit after each task and update `docs/progress.md` (written, in progress, next step, open issues), so a new session can continue.

## Working rules

- Follow `docs/roadmap.md` in order, one small task at a time.
- A task is **written** when its code, tests, OpenAPI metadata and docs are done. It is **tested** only when the user says so.
- Test failure paths with the fake gateway.
- Add no layers or libraries the MVP does not need. Pin package versions.
- Do not rewrite, rename or restructure working code that the current task does not need. Propose it and wait for the user's approval.
- Never delete or weaken a test to make something pass.
- Never edit a migration that is already on `main`.
- Do not hand-write EF migrations. Give the user the command that generates them.
- Every commit that changes behaviour also updates the docs it affects.
- Record every decision and deviation in `docs/decisions.md`, and everything unproven in `docs/pending-verification.md`.
- Commit before the session ends, even if the work is unfinished, and say what is unfinished.

## Git workflow (GitHub Flow)

- `main` always holds work the user has tested. Never commit or push directly to it, and never force-push. In this repository the default branch is currently named `master`; these rules apply to it.
- One branch per milestone, from the latest `main`: `feature/m1-foundation`, `feature/m2-routers`. Fixes use `fix/<short-name>`. If the environment dictates a branch name, use that.
- At least one commit per task, in Conventional Commits form with the task ID: `feat(auth): add login endpoint (T06)`.
- At the end of a milestone, push and open a pull request (or give its title and description if you cannot). Describe what was built, how to test it, and what is unverified.
- The user tests and merges. **Never merge**, and do not start the next milestone until the previous one is merged.
- Never commit secrets, databases, encryption keys or certificates.

## Out of scope

Frontend, resellers, financial reports, thermal printing, template designer, licensing, local Hotspot users, PPPoE, Hotspot/RADIUS configuration.

## Assumptions

1. One device per voucher; one currency; Arabic labels on printed cards.
2. The server may run Windows or Linux and is never exposed to the internet.
