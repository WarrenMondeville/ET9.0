@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Source\StartServer.ps1" %*
set "EXITCODE=%ERRORLEVEL%"
if not "%EXITCODE%"=="0" if "%~1"=="" pause
exit /b %EXITCODE%
