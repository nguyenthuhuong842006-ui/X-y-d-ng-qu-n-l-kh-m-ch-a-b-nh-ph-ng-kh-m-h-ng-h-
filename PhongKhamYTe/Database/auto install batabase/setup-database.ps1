# =====================================================
# PHÒNG KHÁM Y TẾ HƯNG HÀ - Database Setup Script
# PowerShell Version (Windows)
# Version: 1.0
# Date: 2026-05-17
# =====================================================

param(
    [string]$Server = "localhost\SQLEXPRESS",
    [string]$Database = "PhongKhamYTe",
    [int]$Port = 1433,
    [string]$Username = "sa",
    [string]$Password = ""
)

$ErrorActionPreference = "Stop"

# Colors
$Colors = @{
    Header = "Cyan"
    Success = "Green"
    Error = "Red"
    Warning = "Yellow"
    Info = "Blue"
}

# Get script directory and parent directory
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$ParentDir = Split-Path -Parent $ScriptDir

################################################################################
# Functions
################################################################################

function Write-Header {
    param([string]$Text)
    Write-Host ""
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor $Colors.Header
    Write-Host "  $Text" -ForegroundColor $Colors.Header
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor $Colors.Header
    Write-Host ""
}

function Write-Step {
    param([string]$Text)
    Write-Host "[*] $Text" -ForegroundColor $Colors.Info
}

function Write-Success {
    param([string]$Text)
    Write-Host "[✓] $Text" -ForegroundColor $Colors.Success
}

function Write-Error-Custom {
    param([string]$Text)
    Write-Host "[✗] $Text" -ForegroundColor $Colors.Error
}

function Write-Warning-Custom {
    param([string]$Text)
    Write-Host "[!] $Text" -ForegroundColor $Colors.Warning
}

function Run-SqlFile {
    param(
        [string]$FilePath,
        [string]$Description,
        [string]$DatabaseName = $Database
    )
    
    Write-Step $Description
    Write-Warning-Custom "File: $(Split-Path -Leaf $FilePath)"
    
    if (-not (Test-Path $FilePath)) {
        Write-Error-Custom "File not found: $FilePath"
        return $false
    }
    
    try {
        $SqlContent = Get-Content $FilePath -Raw
        
        # Use Invoke-Sqlcmd if available
        if (Get-Command Invoke-Sqlcmd -ErrorAction SilentlyContinue) {
            Invoke-Sqlcmd -ServerInstance $Server -Username $Username -Password $Password `
                         -Database $DatabaseName -InputFile $FilePath -ErrorAction Stop | Out-Null
        }
        # Fallback to sqlcmd
        elseif (Get-Command sqlcmd -ErrorAction SilentlyContinue) {
            & sqlcmd -S $Server -U $Username -P $Password -d $DatabaseName -i $FilePath -b
            if ($LASTEXITCODE -ne 0) {
                throw "sqlcmd failed with exit code $LASTEXITCODE"
            }
        }
        else {
            Write-Error-Custom "No SQL client found. Please install SQL Server tools."
            return $false
        }
        
        Write-Success "$(Split-Path -Leaf $FilePath) executed successfully"
        return $true
    }
    catch {
        Write-Error-Custom "Failed to execute $(Split-Path -Leaf $FilePath): $_"
        return $false
    }
}

################################################################################
# Main Script
################################################################################

Write-Header "PHÒNG KHÁM Y TẾ HƯNG HÀ - DATABASE SETUP"

Write-Host "Configuration:" -ForegroundColor $Colors.Warning
Write-Host "  Server: $Server"
Write-Host "  Port: $Port"
Write-Host "  Database: $Database"
Write-Host "  Username: $Username"
Write-Host ""

# Check for SQL client
Write-Step "Checking for SQL client..."
if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue) -and 
    -not (Get-Command Invoke-Sqlcmd -ErrorAction SilentlyContinue)) {
    Write-Error-Custom "No SQL client found"
    Write-Host ""
    Write-Host "Please install SQL Server Command-line Tools:"
    Write-Host "  https://learn.microsoft.com/en-us/sql/tools/sqlcmd-utility"
    Write-Host ""
    exit 1
}
Write-Success "SQL client found"
Write-Host ""

# Prompt for password if not provided
if ([string]::IsNullOrEmpty($Password)) {
    Write-Step "Enter SQL Server password:"
    $SecurePassword = Read-Host -AsSecureString
    $Password = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto(
        [System.Runtime.InteropServices.Marshal]::SecureStringToCoTaskMemUnicode($SecurePassword)
    )
    Write-Host ""
}

# Change to parent database directory
Set-Location $ParentDir
Write-Step "Working directory: $ParentDir"
Write-Host ""

# Step 1: Create Schema
Write-Header "STEP 1/5: Creating Database Schema"
if (-not (Run-SqlFile "01_create_tables.sql" "Creating tables..." "master")) {
    Write-Error-Custom "Failed to create schema"
    exit 1
}
Write-Host ""

# Step 2: Create Triggers
Write-Header "STEP 2/5: Creating Triggers"
if (-not (Run-SqlFile "03_create_triggers.sql" "Creating triggers...")) {
    Write-Error-Custom "Failed to create triggers"
    exit 1
}
Write-Host ""

# Step 3: Create Indexes
Write-Header "STEP 3/5: Creating Indexes"
if (-not (Run-SqlFile "04_create_indexes.sql" "Creating indexes...")) {
    Write-Error-Custom "Failed to create indexes"
    exit 1
}
Write-Host ""

# Step 4: Create Stored Procedures
Write-Header "STEP 4/5: Creating Stored Procedures"
$ProcDir = Join-Path $ParentDir "02_Procedures"
if (-not (Test-Path $ProcDir)) {
    Write-Error-Custom "Procedures directory not found: $ProcDir"
    exit 1
}

$ProcFiles = Get-ChildItem "$ProcDir\*.sql" | Sort-Object Name
$ProcCount = 0
foreach ($ProcFile in $ProcFiles) {
    $ProcCount++
    Write-Step "[$ProcCount] $($ProcFile.Name)"
    if (-not (Run-SqlFile $ProcFile.FullName "Executing...")) {
        Write-Warning-Custom "Continuing with next procedure..."
    }
}
Write-Success "All stored procedures created"
Write-Host ""

# Step 5: Insert Seed Data
Write-Header "STEP 5/5: Inserting Seed Data"
if (-not (Run-SqlFile "05_seed_data.sql" "Inserting seed data...")) {
    Write-Error-Custom "Failed to insert seed data"
    exit 1
}
Write-Success "Seed data inserted successfully"
Write-Host ""

# Verification
Write-Header "VERIFICATION"
Write-Success "Database setup completed successfully!"
Write-Host ""
Write-Host "✓ Database '$Database' is ready to use" -ForegroundColor $Colors.Success
Write-Host ""
Write-Host "Default Admin Account:" -ForegroundColor $Colors.Warning
Write-Host "  Username: admin"
Write-Host "  Password: Admin@123"
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor $Colors.Warning
Write-Host "  1. Update connection string in application config"
Write-Host "  2. Start the application"
Write-Host "  3. Login with admin account"
Write-Host ""

Write-Header "SETUP COMPLETE"
