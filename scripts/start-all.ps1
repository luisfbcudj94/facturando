$root = Split-Path -Parent $PSScriptRoot
Start-Process -FilePath "cmd.exe" -ArgumentList "/k `"cd /d $root\scripts && start-backend.cmd`""
Start-Sleep -Seconds 2
Start-Process -FilePath "cmd.exe" -ArgumentList "/k `"cd /d $root\scripts && start-frontend.cmd`""
Write-Host "Backend y frontend iniciados en consolas separadas."
Write-Host "Backend: http://localhost:5171"
Write-Host "Frontend: http://localhost:4200"
