# Contributing

## Branching

- `main` is always releasable. Never push directly to `main`.
- Create one branch per work item from the latest `main`: `feature/<short-description>`, `fix/<short-description>`, or `docs/<short-description>`.
- Keep branches short-lived; merge within a few days.

## Pull Requests

- Open one pull request per work item, with a clear title and a summary of what changed and why.
- Every pull request must pass CI (build and tests) before merge.
- At least one other team member reviews before merge. The author does not approve their own pull request.
- Use conventional commit messages: `feat:`, `fix:`, `docs:`, `chore:`, `refactor:`, `test:`.

## Team

The project is maintained by a four-person team. Update the roster in [docs/SUBMISSION.md](docs/SUBMISSION.md).

| Area | Owner |
| --- | --- |
| Backend / application layer | Omar Abdou & Cyrillus Alexander & Youssef Haitham & Mohammed Khaled |
| Database / SQL Server | Omar Abdou & All team(Youssef Haitham & Mohammed Khaled & Cyrillus Alexander) |
| Frontend / Razor views | Omar Abdou-Arena ai |
| QA / tests / documentation | Omar Abdou |

## Code Rules

The binding rules live in [docs/RULES.md](docs/RULES.md). Highlights:

- Database constraints are enforced at SQL Server level; all SQL is parameterized.
- No comments in .cs, .cshtml, .sql, .js, or .css files; no TODO or FIXME markers.
- No hardcoded passwords or secrets; use environment variables or user secrets.
- Passwords are stored as BCrypt hashes only.
