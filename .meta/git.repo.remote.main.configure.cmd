@echo off
pushd "%~dp0\.."

rem =============================================================================
rem Remote setup only
rem =============================================================================
rem Purpose:
rem   Configure GitHub origin for the public repository.
rem
rem Authentication:
rem   github-mireksson is defined in %USERPROFILE%\.ssh\config and selects the
rem   private key whose public key is registered with the mireksson account.
rem
rem Safety:
rem   This script does not commit or push anything. Main is managed manually in
rem   Visual Studio.

set ssh_config_host=github-mireksson
set account=mireksson
set project=games.tld-survivalbody
set remote_url=git@%ssh_config_host%:%account%/%project%.git

git ls-remote "%remote_url%" >nul 2>&1 || (
  echo ERROR: remote repository is unavailable: %remote_url%
  echo Verify the SSH alias, uploaded public key, account, and project.
  popd
  exit /b 1
)

git remote get-url origin >nul 2>&1
if errorlevel 1 (
  git remote add origin "%remote_url%" || exit /b 1
) else (
  git remote set-url origin "%remote_url%" || exit /b 1
)

echo.
echo origin set to:
git remote get-url origin
echo.
echo Commit and push main manually in Visual Studio when ready.

popd
