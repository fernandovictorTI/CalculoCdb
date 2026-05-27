param(
    [Parameter(Mandatory = $true)]
    [string]$Token
)

$ErrorActionPreference = "Stop"

$token = $Token

Write-Host "==> SonarScanner begin"
dotnet sonarscanner begin `
  /k:"CalculateCdb" `
  /d:sonar.host.url="http://localhost:9000" `
  /d:sonar.token="$token" `
  /d:sonar.cs.opencover.reportsPaths="backend/**/coverage.opencover.xml" `
  /d:sonar.javascript.lcov.reportPaths="frontend/coverage/CalculoCdb/lcov.info" `
  /d:sonar.sources="backend,frontend" `
  /d:sonar.tests="backend,frontend"

Write-Host "==> Cleaning stale coverage reports"
Get-ChildItem -Path backend -Recurse -Directory -Filter TestResults | Remove-Item -Recurse -Force

Write-Host "==> Building backend"
dotnet build backend/CalculoCDB.slnx

Write-Host "==> Running unit tests with coverage"
dotnet test backend/tests/CalculoCDB.Domain.Tests/CalculoCDB.UnitTests.csproj `
  --collect:"XPlat Code Coverage" `
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover

Write-Host "==> Running integration tests with coverage"
dotnet test backend/tests/CalculoCDB.IntegrationTests/CalculoCDB.IntegrationTests.csproj `
  --collect:"XPlat Code Coverage" `
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover

Write-Host "==> Installing frontend dependencies"
Push-Location frontend
npm install

Write-Host "==> Running frontend tests with coverage"
npm test

Pop-Location

Write-Host "==> SonarScanner end"
dotnet sonarscanner end /d:sonar.token="$token"

Write-Host "==> Done! Open http://localhost:9000 to see the results."
