@echo off
rem Stops the hidden server. It has no window to close, so this is how.
rem Note this ends every node process, which is fine unless you run others.
taskkill /F /IM node.exe >nul 2>&1
echo server stopped
