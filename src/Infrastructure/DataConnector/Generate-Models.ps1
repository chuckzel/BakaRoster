param(
    [Parameter(Mandatory=$false)]
    [string]$ConnectionString = "Server=10.168.2.5;Database=bakalari;User Id=sa;Password=Admin1234;TrustServerCertificate=True;",
    
    [Parameter(Mandatory=$false)]
    [string[]]$Tables = @("dbo.zaci", "dbo.tridy", "dbo.organiz", "dbo.ucitele")
)

# Change to script directory
Set-Location -Path $PSScriptRoot

# Install EF Core tools if not already installed
dotnet tool install --global dotnet-ef

# Generate models using scaffold command
$tableArgs = $Tables | ForEach-Object { "-t", $_ }
dotnet ef dbcontext scaffold $ConnectionString Microsoft.EntityFrameworkCore.SqlServer `
    --output-dir "./Models/Generated" `
    --namespace "BakaRoster.Infrastructure.DataConnector.Models" `
    $tableArgs `
    --force `
    --no-pluralize `
    --no-onconfiguring