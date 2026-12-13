$ErrorActionPreference = "Continue"
Set-Location $PSScriptRoot
$proj = "CompanyApi"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:DOTNET_ROLL_FORWARD = "Major"

function Step($text) { Write-Host "`n==> $text" -ForegroundColor Cyan }
function Fail($text) { Write-Host "`nERROR: $text" -ForegroundColor Red; exit 1 }

Step "Checking .NET SDK"
$ok = $false
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    foreach ($line in (dotnet --list-sdks)) { if ([int]($line.Split('.')[0]) -ge 8) { $ok = $true } }
}
if (-not $ok) {
    Start-Process "https://dotnet.microsoft.com/download/dotnet/8.0"
    Fail "Install the .NET 8 SDK from the page that just opened, then run START.bat again."
}

if (Get-Command code -ErrorAction SilentlyContinue) { Step "Opening VS Code"; code . }

Step "Preparing local secrets"
$secrets = (dotnet user-secrets list --project $proj 2>$null) -join "`n"
function Has($key) { return $secrets -match [regex]::Escape("$key =") }
function SetSecret($key, $value) { dotnet user-secrets set $key $value --project $proj | Out-Null }
function NewRandom($length) {
    $bytes = New-Object byte[] 64
    [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    return ([Convert]::ToBase64String($bytes) -replace '[^a-zA-Z0-9]', '').Substring(0, $length)
}

if (-not (Has "Jwt:Key")) { SetSecret "Jwt:Key" (NewRandom 48) }

Step "Looking for SQL Server"
$server = $null
if ((Get-Service 'MSSQL$SQLEXPRESS' -ErrorAction SilentlyContinue).Status -eq "Running") { $server = ".\SQLEXPRESS" }
elseif ((Get-Service 'MSSQLSERVER' -ErrorAction SilentlyContinue).Status -eq "Running") { $server = "." }
elseif (Get-Command sqllocaldb -ErrorAction SilentlyContinue) { $server = "(localdb)\MSSQLLocalDB" }
if (-not $server) {
    Start-Process "https://www.microsoft.com/sql-server/sql-server-downloads"
    Fail "SQL Server was not found. Install SQL Server Express, then run START.bat again."
}
Write-Host "Using SQL Server: $server"

Step "Creating the database from database\CompanyDB.sql"
try {
    $cn = New-Object System.Data.SqlClient.SqlConnection "Server=$server;Database=master;Integrated Security=True;Connect Timeout=60"
    $cn.Open()
    $sql = Get-Content "database\CompanyDB.sql" -Raw
    foreach ($batch in ($sql -split '(?m)^\s*GO\s*$')) {
        if ($batch.Trim()) { $cmd = $cn.CreateCommand(); $cmd.CommandText = $batch; [void]$cmd.ExecuteNonQuery() }
    }
    $cn.Close()
} catch { Fail "Database script failed: $($_.Exception.Message)" }

$conn = "Server=$server;Database=CompanyDB;Trusted_Connection=True;TrustServerCertificate=True;"
SetSecret "ConnectionStrings:DefaultConnection" $conn

Step "Restoring and building (first time needs internet)"
dotnet build $proj
if ($LASTEXITCODE -ne 0) { Fail "Build failed. Send a screenshot of the red lines." }

if (-not (Test-Path ".scaffolded")) {
    Step "Database First: scaffolding models and CompanyContext from the database"
    if (-not (Test-Path ".tools\dotnet-ef.exe")) { dotnet tool install dotnet-ef --version "8.*" --tool-path .tools }
    & ".\.tools\dotnet-ef.exe" dbcontext scaffold $conn Microsoft.EntityFrameworkCore.SqlServer --project $proj --output-dir Models --context CompanyContext --no-onconfiguring --force
    if ($LASTEXITCODE -ne 0) { Fail "Scaffolding failed. Send a screenshot." }
    New-Item ".scaffolded" -ItemType File | Out-Null
}

Step "Running API at http://localhost:5080/swagger  (press Ctrl+C to stop)"
Write-Host "Login: admin / Admin@123   or   user / User@123"
$env:OPEN_BROWSER = "1"
dotnet run --project $proj --launch-profile http
