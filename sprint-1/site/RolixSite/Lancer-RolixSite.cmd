@echo off
chcp 65001 >nul
title ROLIX - site client
cd /d "%~dp0"
echo.
echo === ROLIX : lancement du site ===
where dotnet >nul 2>nul || (echo [ERREUR] Le SDK .NET est introuvable. Installez .NET 8 ou plus : https://dotnet.microsoft.com/download & pause & exit /b 1)
set "ASPNETCORE_ENVIRONMENT=Development"
echo Au demarrage, un code de connexion s affiche : ouvrez https://microsoft.com/devicelogin et saisissez-le.
echo Site : http://localhost:5093   Diagnostic : http://localhost:5093/Home/Etat
echo.
dotnet run --launch-profile http
pause
