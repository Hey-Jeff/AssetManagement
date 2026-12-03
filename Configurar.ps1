$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Run-Dotnet { & dotnet @args; if ($LASTEXITCODE -ne 0) { throw "Error dotnet: $args" } }
Run-Dotnet restore
Run-Dotnet build
Run-Dotnet tool restore
if (-not (Test-Path 'AssetManagement.Core/Migrations')) {
    Run-Dotnet ef migrations add Inicial --project AssetManagement.Core --startup-project AssetManagement.API --output-dir Migrations
}
Run-Dotnet ef database update --project AssetManagement.Core --startup-project AssetManagement.API
Write-Host 'Base configurada. Consulte README para crear el administrador.'
