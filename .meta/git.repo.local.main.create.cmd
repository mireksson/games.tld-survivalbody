@echo off
pushd "%~dp0\.."

rem =============================================================================
rem Local repository bootstrap
rem =============================================================================
rem Purpose:
rem   Create a local repository with two different meanings:
rem
rem   main
rem     Public branch. Keep it clean, small, and suitable for GitHub.
rem     This branch starts with only public repository identity files.
rem
rem   dev
rem     Local working branch. It may contain the current full source tree,
rem     repository mechanics, temporary commits, experiments, and dirty history.
rem
rem Important:
rem   Do not push dev to the public GitHub repository. Use the main-only
rem   scripts when publishing.

rem ===== main: public seed branch =====
git init --initial-branch=main

set contributor_name=mireksson
set contributor_email=73791596+mireksson@users.noreply.github.com

git config --local user.name "%contributor_name%" || exit /b 1
git config --local user.email "%contributor_email%" || exit /b 1

git add *.md 2>nul
git add LICENSE 2>nul
git diff --cached --quiet
if errorlevel 1 (
  git commit -m "Repository created"
) else (
  git commit --allow-empty -m "Repository created"
)

rem ===== dev: local active work branch =====
git checkout -b dev

git add .gitignore
git add .meta/*
git commit -m "Repository mechanics"

git add .

popd
