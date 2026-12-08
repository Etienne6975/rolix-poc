@echo off
rem Arrete toutes les instances du site ROLIX (fenetre de lancement, dotnet watch, site sur le port 5093).
powershell -NoProfile -Command "Get-CimInstance Win32_Process | Where-Object { ($_.Name -eq 'cmd.exe' -and $_.CommandLine -match 'Lancer-RolixSite') -or ($_.Name -eq 'dotnet.exe' -and $_.CommandLine -match 'watch run --launch-profile http') -or $_.Name -eq 'RolixSite.exe' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }; Get-NetTCPConnection -LocalPort 5093 -State Listen -ErrorAction SilentlyContinue | ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }"
timeout /t 2 /nobreak >nul
