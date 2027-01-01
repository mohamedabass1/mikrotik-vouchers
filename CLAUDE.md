# CLAUDE.md

ASP.NET Core Web API (.NET 10) that manages MikroTik **User Manager** plans and vouchers on **RouterOS v6 (6.43+)**. Own network first, possibly sold later. v7 is the next phase.

## Read first

`docs/requirements.md`, `docs/architecture.md`, `docs/database.md`, `docs/routeros.md`, `docs/roadmap.md`. They are approved; this file is a summary. If code must differ from them, say why, get approval, and update the doc.

## Role and communication

- Act as technical lead with RouterOS experience. Challenge decisions that are wrong or overcomplicated.
- Reply to the user in **Arabic**. Write docs, code and identifiers in **English**.
- Decide yourself on anything easy to change later. Ask only when it cannot be inferred and a wrong guess is costly (data loss, live router, money, redesign). Include a recommendation.
- List important assumptions at the end of each doc file.

## Router safety (never break these)

- **Never run a command that changes a real router without explicit approval**, every time. Writes are otherwise for the CHR test VM only.
- RouterOS behaviour is unverified until checked against official MikroTik documentation or tested. Flag it, and record findings in `docs/routeros.md`.
- Router writes are refused unless the host is in `RouterOs:AllowedWriteHosts`, **in every environment**. The list is empty by default.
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

- Implement T04 to T26 without waiting for approval between tasks. Skip T01 to T03, T27 and every **(CHR)** or **(manual)** check, and list each in `docs/pending-verification.md`.
- Write the v6 adapter now. Keep every unverified behaviour (command names, parameters, property names, profile detection, status facts) in one place in `Vouchers.RouterOs`, so a correction after the experiments is a small change.
- When profile assignment or status cannot be determined, return "unknown" and stop safely. Never assign a profile on a guess.
- Write all automated tests and run them if the environment can. If it cannot build or test, say so. **Never claim code compiles or tests pass unless you ran them.**
- Commit after each task and update `docs/progress.md` (done, next, open issues), so a new session can continue.

## Working rules

- Follow `docs/roadmap.md` in order, one small task at a time.
- Done means: acceptance criteria met, tests pass, OpenAPI and docs updated.
- Test failure paths with the fake gateway.
- Add no layers or libraries the MVP does not need. Pin package versions.

## Out of scope

Frontend, resellers, financial reports, thermal printing, template designer, licensing, local Hotspot users, PPPoE, Hotspot/RADIUS configuration.

## Assumptions

1. One device per voucher; one currency; Arabic labels on printed cards.
2. The server may run Windows or Linux and is never exposed to the internet.
