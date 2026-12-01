@echo off
cd /d "%~dp0"
wscript server-hidden.vbs
timeout /t 3 /nobreak >nul
node tools\launch-client.ts
