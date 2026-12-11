@echo off
title MouseOrb Celestial Launcher
taskkill /F /IM MouseOrb.exe 2>nul
timeout /t 1 /nobreak >nul
if exist "%~dp0bin\Release\net8.0-windows\MouseOrb.dll" xcopy /E /Y /Q "%~dp0bin\Release\net8.0-windows\*" "%~dp0bin\App\" >nul
set "DOTNET_ROOT=%LOCALAPPDATA%\Microsoft\dotnet"
set "PATH=%LOCALAPPDATA%\Microsoft\dotnet;%PATH%"
cd /d "%~dp0bin\App"
start "" "MouseOrb.exe"
exit
