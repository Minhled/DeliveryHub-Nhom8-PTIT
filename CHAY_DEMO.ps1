$root = Get-Location
if (-not (Test-Path (Join-Path $root "DeliveryHub.sln"))) { throw "Hay chay script tai thu muc DeliveryHub." }
$env:ASPNETCORE_ENVIRONMENT = "Development"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location -LiteralPath '$root'; dotnet run --project src/PricingService/PricingService.csproj --urls http://localhost:5001"
Start-Sleep -Seconds 2
Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location -LiteralPath '$root'; dotnet run --project src/ShipmentService/ShipmentService.csproj --urls http://localhost:5002"
Start-Sleep -Seconds 2
Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location -LiteralPath '$root'; dotnet run --project src/ApiGateway/ApiGateway.csproj --urls http://localhost:5000"
Write-Host "Da mo 3 cua so service. Cho den khi ca 3 hien Application started." -ForegroundColor Green
