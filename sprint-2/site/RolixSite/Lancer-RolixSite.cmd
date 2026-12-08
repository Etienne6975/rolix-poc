@echo off
chcp 65001 >nul
title ROLIX - site client
cd /d "%~dp0"
echo.
echo === ROLIX : lancement du site (rechargement automatique) ===
where dotnet >nul 2>nul || (echo [ERREUR] Le SDK .NET est introuvable. Installez .NET 8 ou plus : https://dotnet.microsoft.com/download & pause & exit /b 1)
set "ASPNETCORE_ENVIRONMENT=Development"
rem Firefox est ouvert par Ouvrir-RolixSite-Firefox.cmd : dotnet watch n ouvre pas de navigateur.
set "DOTNET_WATCH_SUPPRESS_LAUNCH_BROWSER=1"
set "DOTNET_WATCH_RESTART_ON_RUDE_EDIT=1"
echo La premiere fois, un code de connexion s affiche : ouvrez https://microsoft.com/devicelogin et saisissez-le.
echo Ensuite la connexion est gardee : plus de code aux demarrages suivants.
echo.
echo Site : http://localhost:5093
echo Modifiez un fichier (.cshtml, .css, .cs) et enregistrez : la page se recharge toute seule.
echo Les donnees du CRM sont relues a chaque actualisation (F5).
echo.
dotnet watch run --launch-profile http --non-interactive
pause
