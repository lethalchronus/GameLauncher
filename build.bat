@echo off
rem Build script for SimpleLauncher.cs. The version number is at the top of SimpleLauncher.cs (and in log.txt after a start).
rem NOTE FOR ANY AI ASSISTANT: read the header at the top of SimpleLauncher.cs first; it holds the version, the changelog and the editing rules.
setlocal
cd /d "%~dp0"

set FW=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319
if not exist "%FW%\csc.exe" set FW=%WINDIR%\Microsoft.NET\Framework\v4.0.30319
set CSC=%FW%\csc.exe
if not exist "%CSC%" (
    echo Could not find csc.exe from .NET Framework 4.x.
    pause
    exit /b 1
)

if not exist app.manifest (
    echo app.manifest is missing. It must be in the same folder as build.bat.
    pause
    exit /b 1
)

set ICON=
if exist icon.ico set ICON=/win32icon:icon.ico

rem The default intro video (intro.mp4 next to this file) is compiled into the exe, so the launcher can always restore it.
set RES=
if exist intro.mp4 set RES=/resource:intro.mp4,DefaultIntro.mp4
if "%RES%"=="" echo Note: intro.mp4 was not found, building without the default intro video.

rem The intro video needs the WPF media player that ships with Windows. It is switched on only when those files are found.
set INTRO=
if exist "%FW%\WPF\PresentationFramework.dll" if exist "%FW%\WPF\PresentationCore.dll" if exist "%FW%\WPF\WindowsFormsIntegration.dll" set INTRO=/define:INTRO /lib:"%FW%\WPF" /r:PresentationCore.dll /r:PresentationFramework.dll /r:WindowsFormsIntegration.dll /r:WindowsBase.dll /r:System.Xaml.dll
if "%INTRO%"=="" echo Note: the WPF media player was not found, building without the intro video player.

rem A launcher that is still running from THIS folder locks SimpleLauncher.exe and the build cannot overwrite it.
rem Close that copy (only the one in this folder; launchers in other folders are left alone).
set "GLEXE=%~dp0SimpleLauncher.exe"
powershell -NoProfile -Command "Get-Process SimpleLauncher -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $env:GLEXE } | Stop-Process -Force" >nul 2>&1

echo Building SimpleLauncher.exe ...
call :compile
if errorlevel 1 (
    echo.
    echo The first try failed. Waiting 2 seconds and trying once more...
    timeout /t 2 /nobreak >nul
    call :compile
)

if errorlevel 1 (
    echo.
    echo BUILD FAILED - copy the error lines above and send them over.
    echo If it says the file is being used by another process: close the launcher ^(Ctrl+Q or Task Manager^),
    echo and check that your antivirus is not scanning SimpleLauncher.exe at this moment.
    pause
    exit /b 1
)

if not exist Shortcuts mkdir Shortcuts
echo.
echo Build OK: SimpleLauncher.exe
pause
exit /b 0

:compile
"%CSC%" /nologo /target:winexe /optimize+ /out:SimpleLauncher.exe %ICON% /win32manifest:app.manifest %INTRO% %RES% ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll ^
  SimpleLauncher.cs
exit /b %errorlevel%
