@echo off
cd /d "%~dp0"
if not exist dist mkdir dist
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /platform:x64 /target:winexe /optimize+ /out:dist\AstroCursorLock.exe /win32icon:assets\orbit.ico AstroCursorLock.cs Panel.cs
