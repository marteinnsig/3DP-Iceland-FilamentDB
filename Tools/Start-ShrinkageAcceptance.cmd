@echo off
cd /d "%~dp0.."
node "%~dp0Start-ShrinkageAcceptance.cjs" %*
if errorlevel 1 pause
