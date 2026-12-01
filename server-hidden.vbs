' Starts alpha-ts with no console window. Everything it would have printed is
' already written to logs/alpha-ts.log, so nothing is lost by hiding it.
' Stop it again with stop.bat.
'
' The 0 is the window style (hidden) and False means do not wait for it.

Set shell = CreateObject("WScript.Shell")
Set fso = CreateObject("Scripting.FileSystemObject")

shell.CurrentDirectory = fso.GetParentFolderName(WScript.ScriptFullName)
shell.Run "node server.ts", 0, False
