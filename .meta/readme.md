# SurvivalBody Repository Mechanics

Repository: `mireksson/games.tld-survivalbody`

Description: SurvivalBody — Simplified body energy and warmth simulation for The Long Dark.

The [TLD mod-list manifest](tldmods.json) describes the 0.9.261214 release for
tldmods.net. See [registration and update instructions](tldmods-registration.md)
for the maintainer submission and future release checklist.
Do not publish this manifest until its matching release asset is available.
See [release preparation](release-0.9.261214.md) for the pending publication steps.

This `.meta` folder contains local helpers for creating and configuring a Git
repository with a clean public `main` branch and a separate private `dev`
development branch. Main commits and pushes are handled manually in Visual
Studio.

## Branch Model

`main`

Public branch. Keep it clean, small, and suitable for GitHub.

`dev`

Local working branch. It may contain the full source tree, temporary commits,
experiments, and dirty development history. This branch is private by default
and should not be pushed to public GitHub repositories.

## Scripts

`git.repo.local.main.create.cmd`

Initializes the local repository, creates a clean `main` seed commit, creates
`dev`, then commits repository mechanics and stages the initial full codebase. During
bootstrap it configures this repository-local Git identity:

```cmd
set contributor_name=mireksson
set contributor_email=73791596+mireksson@users.noreply.github.com
```

These values determine the commit author and contributor identity shown on
GitHub. Visual Studio uses the same persisted repository-local values.

If no `*.md` or `LICENSE` files exist, the script creates an empty initial
commit on `main` instead of failing.

`git.repo.remote.main.configure.cmd`

Configures `origin` with the SSH identity selected by `github-mireksson`:

```cmd
set ssh_config_host=github-mireksson
set account=mireksson
set project=games.tld-survivalbody
set remote_url=git@%ssh_config_host%:%account%/%project%.git
```

The SSH alias must exist in `%USERPROFILE%\.ssh\config`. The script verifies
access, updates an existing `origin` or creates it when missing, and does not
push anything.

Publish compiled SurvivalBody binaries as GitHub Release ZIP files. Keep build
output and external dependencies out of source control. See
[DEPENDENCIES.md](../DEPENDENCIES.md) for release contents and dependency setup.

## Rule

Do not use `git push --all origin` for the public SurvivalBody repository unless you
intentionally want to publish local development branches.

## Publication Flow

Work normally on `dev`.

When a public checkpoint is ready, switch to `main`, review the intended public
changes, then commit and push `main` manually with Visual Studio. Do not publish
`dev`.
