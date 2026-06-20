---
trigger: always_on
---

# AGENTS.md — TaskFlow Board

Jira-style Kanban app · Angular 20 + .NET 8 + SQL Server

## Source of truth

Full specification: @taskflow-cursor-build-prompt-v2.md — read it in full before
starting any task. This file holds standing rules; the spec file holds the actual
feature/phase content. If they ever conflict, stop and ask the user — do not guess.

## Project status (keep this line current as phases complete)

DONE: Phase 1 (.NET solution foundation), Phase 2 (Domain entities/enums),
Phase 3 (EF Core/migrations/seed data), Phase 4 (Authentication),
Phase 5 (Global error handling/authorization), Phase 6 (Projects/Members),
Phase 7 (Labels).
NEXT: Phase 8 (Issues) onward — see the "Build Phases" section of the spec file.

## Non-negotiable safety rules

- Every file already in this repo is correct and intentional unless the user says
  otherwise. NEVER rewrite, reformat, restructure, or "clean up" an existing file
  as a side effect of an unrelated task.
- Before writing any code for a task: explore the repo first, then output a PLAN —
  every NEW file you will create, and every EXISTING file you will modify with the
  exact reason. Wait for explicit user approval of that plan before touching the
  filesystem.
- Never delete a file unless the approved plan explicitly says so.
- Never edit or delete an existing EF Core migration file. A schema change always
  gets a brand-new migration, added on top.
- Treat TaskFlow.Domain/Entities, TaskFlow.Infrastructure/Configurations, and any
  already-completed feature folder (Auth, Projects, ProjectMembers, Labels) as
  off-limits unless the current phase explicitly requires touching them — and if
  it does, call that out clearly in the plan before doing it.
- Work one phase at a time. Do not start the next phase's files unless asked.
- After implementing, run `dotnet build` (and `ng build` if frontend was touched).
  Report the exact output. Fix any breakage before declaring the phase done.

## Angular 20 rules

Standalone components only, no NgModules. Signals where useful. Strong typing
everywhere — never `any`, never the non-null assertion `!`, never unnecessary
casts. No inheritance, no abstract base classes, no generic helper/util classes —
prefer small pure functions and composition. Business logic lives in services,
never in components. Typed Reactive Forms only. Functional guards/interceptors.
Never initialize app-created values with `null` — use `undefined`; `null` is only
acceptable when Angular, the browser, or a third-party library returns it.

## .NET 8 rules

Nullable reference types respected. No generic repository pattern. Thin
controllers — business logic lives in Application services. Never expose EF Core
entities from controllers, always map to DTOs. async/await with CancellationToken
on I/O. FluentValidation for input validation. Enums instead of magic strings.
Constructor injection only. Short, single-purpose methods.

## Concurrency & ordering (binding)

- IssueNumber generation must use a locked-read or optimistic-retry strategy —
  never a bare "read max, then save".
- RankOrder is recalculated by simple sequential re-indexing of the affected
  column(s) on every move/reorder. No fractional/gap-based ranking.
- Every endpoint that changes an issue's Status (direct status endpoint, board
  move, backlog move-to-board) must share ONE method for RankOrder placement +
  CompletedAt + activity logging. Implement it once, call it from everywhere.

## Ownership & roles (binding)

- A project has exactly one Owner, fixed at creation. No endpoint may reassign,
  demote, or remove the Owner — not even when the caller is Admin.
- UserRole.Admin is a global override (can access/manage any project). For every
  other user, ProjectRole governs project-scoped permissions; their global
  UserRole has no bearing once inside a specific project.

## Product scope

Jira-style, not a clone. Use "Issue" terminology only, never "Ticket". No sprint,
attachments, SignalR, email, subtasks, custom workflows, reports, avatar upload,
or ownership transfer in MVP. Backlog → Board is one-way; there is no "move back
to Backlog". Frontend models and backend DTOs must match field-for-field.
