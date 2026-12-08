@echo off
chcp 65001 >nul
cd /d "%~dp0"
rem Arrete le site s il tourne deja (ancienne fenetre et processus), pour liberer le port 5093.
taskkill /fi "WINDOWTITLE eq ROLIX - site client*" /t /f >nul 2>nul
taskkill /im RolixSite.exe /f >nul 2>nul
timeout /t 2 /nobreak >nul
rem Lance le site dans sa propre fenetre, puis ouvre Firefox quand il repond.
start "ROLIX - site client" cmd /c "%~dp0Lancer-RolixSite.cmd"
echo Demarrage du site ROLIX...
:attente
timeout /t 2 /nobreak >nul
powershell -NoProfile -Command "try { Invoke-WebRequest http://localhost:5093/favicon.svg -UseBasicParsing -TimeoutSec 2 | Out-Null; exit 0 } catch { exit 1 }"
if errorlevel 1 goto attente
set "FF=%ProgramFiles%\Mozilla Firefox\firefox.exe"
if not exist "%FF%" set "FF=%ProgramFiles(x86)%\Mozilla Firefox\firefox.exe"
if exist "%FF%" (start "" "%FF%" http://localhost:5093) else (start "" firefox http://localhost:5093)
