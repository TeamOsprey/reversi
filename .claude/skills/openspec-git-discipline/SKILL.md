---
name: openspec-git-discipline
description: Use when running OpenSpec propose, continue, apply, verify, archive, or worktree workflows where proposal artifacts, branches, merges, or archive timing affect git history.
license: MIT
compatibility: Requires git and OpenSpec workflow artifacts.
---

# OpenSpec Git Discipline

## Branch Model

- `master` is the integration branch in this repository (there is no `main` branch). Every other branch is a feature branch.
- Do not merge a feature branch into `master` until the feature (proposal and implementation) is completed.
- Always ask for approval before creating a pull request.

## Core Rule

Every OpenSpec state change must be committed before the next lifecycle phase depends on it, and reaches `master` only when the feature is complete.

- Propose/continue artifacts are drafted on a feature branch and must be committed there before apply starts.
- Apply runs on the feature branch (or a worktree of it) that holds the committed proposal.
- Archive may run only from `master` after the completed feature is merged back.

Never create commits, branches, merges, or pull requests without first asking the user to approve them.

## Gates

| Moment | Gate |
| --- | --- |
| Before propose | Prefer a feature branch; if on `master`, warn and ask whether to continue intentionally. |
| During continue | Before creating the next artifact, ask the user to commit completed artifact changes or explicitly continue without that checkpoint. |
| After propose | Ask the user to commit proposal artifacts on the feature branch. Do not merge to `master` yet. |
| Before apply | Confirm the proposal change is committed on the current feature branch; then apply may run there or in a worktree of it. |
| After implementation | Once the feature is complete, ask for approval before creating a pull request or merging to `master`. |
| Before archive | Stop unless the completed feature is merged back to `master` and archive is running from `master`. |
| After archive | Ask the user to commit archive/spec sync changes. |

## Required Checks

Before apply:

1. Run `git status --short`.
2. Verify `openspec/changes/<change>/` has no uncommitted proposal files.
3. Verify the proposal change is committed on the current feature branch.

Use this language if the proposal is not committed:

> I should not apply this yet because the proposal change is not committed on this feature branch. Please commit the proposal first; it will reach `master` together with the implementation once the feature is complete.

Before archive:

1. Run `git branch --show-current` and `git status --short`.
2. Stop if not on `master`.
3. Stop if implementation work has not been merged back to `master`.

Use this language:

> I should not archive this yet because archive must run from `master` after implementation is merged back. Verify makes a change eligible to merge; it does not replace the merge.

## Red Flags

- Applying a proposal that is uncommitted on the feature branch.
- Merging a feature branch into `master` before the feature is complete.
- Creating the next continue artifact without asking about committing the previous one.
- Archiving from a feature branch or before the completed feature is merged to `master`.
- Auto-committing, branching, merging, or opening a pull request without explicit user approval.

All of these mean: pause, explain the boundary, and ask the user to make the git state explicit.
