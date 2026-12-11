@echo off
setlocal
title 3DPIceland Flexural disposable test
echo Starting the Flexural test copy. Your owner database is not used.
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0Start-FlexuralAcceptance.ps1"
if errorlevel 1 (
  echo.
  echo The test application did not start successfully. Keep this message for diagnosis.
) else (
  echo.
  echo The disposable application window has opened. This console can be closed.
)
pause
