@echo off
title MouseOrb Celestial Launcher
powershell -NoProfile -Command "Get-CimInstance Win32_Process | Where-Object { ($_.Name -eq 'MouseOrb.exe') -or ($_.Name -eq 'dotnet.exe' -and $_.CommandLine -like '*MouseOrb.dll*') } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }" 2>nul
ping 127.0.0.1 -n 2 >nul
if exist "%~dp0MouseOrb\bin\Release\net8.0-windows\MouseOrb.dll" xcopy /E /Y /Q "%~dp0MouseOrb\bin\Release\net8.0-windows\*" "%~dp0MouseOrb\bin\App\" >nul
set "DOTNET_ROOT=%LOCALAPPDATA%\Microsoft\dotnet"
set "PATH=%LOCALAPPDATA%\Microsoft\dotnet;%PATH%"
cd /d "%~dp0MouseOrb\bin\App"
start "" "%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe" "MouseOrb.dll"
exit
