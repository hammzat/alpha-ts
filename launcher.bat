@echo off
rem ---------------------------------------------------------------------------
rem  alpha-ts launcher.
rem
rem  Starts the server if it is not already up, waits for the port to answer,
rem  then opens the launcher page in the browser's app mode - a window with a
rem  title bar and no address bar, which is what a launcher is.
rem
rem  eft_launcher.exe cannot be used instead: its backend host is compiled in as
rem  http://dev-prod-01.escapefromtarkov.com and it never reads
rem  client.config.json, so it can only dial a server that died years ago.
rem ---------------------------------------------------------------------------
setlocal
cd /d "%~dp0"

set PORT=1337
set URL=http://127.0.0.1:%PORT%/launcher

rem --- is the server already listening? -------------------------------------
netstat -ano | findstr /c:"127.0.0.1:%PORT%" | findstr /i "LISTENING" >nul
if errorlevel 1 (
	echo starting the server...
	wscript server-hidden.vbs
) else (
	echo server already running
)

rem --- wait for it, up to ten seconds ---------------------------------------
set /a tries=0
:wait
netstat -ano | findstr /c:"127.0.0.1:%PORT%" | findstr /i "LISTENING" >nul
if not errorlevel 1 goto ready
set /a tries+=1
if %tries% geq 20 (
	echo the server did not come up - see logs\alpha-ts.log
	pause
	exit /b 1
)
rem half a second, without needing timeout.exe to be interactive-friendly
ping -n 1 -w 500 192.0.2.1 >nul 2>&1
goto wait

:ready

rem --- open the page --------------------------------------------------------
rem App mode first, so it looks like an application rather than a tab. Chrome,
rem then Edge, then whatever the system uses for http.
set CHROME=%ProgramFiles%\Google\Chrome\Application\chrome.exe
if not exist "%CHROME%" set CHROME=%ProgramFiles(x86)%\Google\Chrome\Application\chrome.exe
set EDGE=%ProgramFiles(x86)%\Microsoft\Edge\Application\msedge.exe
if not exist "%EDGE%" set EDGE=%ProgramFiles%\Microsoft\Edge\Application\msedge.exe

if exist "%CHROME%" (
	start "" "%CHROME%" --app=%URL% --window-size=1200,1000
) else if exist "%EDGE%" (
	start "" "%EDGE%" --app=%URL% --window-size=1200,1000
) else (
	start "" %URL%
)

endlocal
