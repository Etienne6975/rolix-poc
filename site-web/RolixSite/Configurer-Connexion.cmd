@echo off
chcp 65001 >nul
title ROLIX - connexion Dataverse
cd /d "%~dp0"
echo.
echo === Connexion du site ROLIX au Dataverse ===
echo Les valeurs sont enregistrees sur ce PC uniquement (dotnet user-secrets), jamais dans le code.
echo.
set /p "CID=ID d application (client) : "
set /p "SECRET=Valeur du secret client : "
dotnet user-secrets set "Dataverse:ClientId" "%CID%" >nul
dotnet user-secrets set "Dataverse:ClientSecret" "%SECRET%" >nul
set "SECRET="
cls
echo Connexion enregistree. Lancez maintenant Lancer-RolixSite.cmd :
echo le bandeau "Mode demonstration" doit disparaitre et http://localhost:5093/Home/Etat doit afficher "Dataverse".
pause
