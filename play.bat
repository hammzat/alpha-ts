@echo off
cd /d "%~dp0"
start "Alpha Tarkov Server" cmd /k node server.js
timeout /t 2 /nobreak >nul
node tools\launch-client.js
