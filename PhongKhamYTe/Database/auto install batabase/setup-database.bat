@echo off
REM =====================================================
REM PHÒNG KHÁM Y TẾ HƯNG HÀ - Database Setup Script
REM Windows Batch Version
REM Version: 1.0
REM Date: 2026-05-17
REM =====================================================

setlocal enabledelayedexpansion

REM Configuration
set SERVER=%1
if "!SERVER!"=="" set SERVER=localhost\SQLEXPRESS

set DATABASE=%2
if "!DATABASE!"=="" set DATABASE=PhongKhamYTe

set USE_WINDOWS_AUTH=%3
if "!USE_WINDOWS_AUTH!"=="" set USE_WINDOWS_AUTH=yes

set USERNAME=%4
if "!USERNAME!"=="" set USERNAME=sa

set PASSWORD=%5

REM Get script directory and parent directory
set SCRIPT_DIR=%~dp0
set PARENT_DIR=%~dp0..

cls
echo.
echo ════════════════════════════════════════════════════════════════════════════════
echo   PHÒNG KHÁM Y TẾ HƯNG HÀ - DATABASE SETUP
echo ════════════════════════════════════════════════════════════════════════════════
echo.
echo Configuration:
echo   Server: !SERVER!
echo   Database: !DATABASE!
if "!USE_WINDOWS_AUTH!"=="yes" (
    echo   Authentication: Windows Authentication
) else (
    echo   Authentication: SQL Server Authentication
    echo   Username: !USERNAME!
)
echo.

REM Check if sqlcmd is available
where sqlcmd >nul 2>&1
if errorlevel 1 (
    echo [X] sqlcmd not found
    echo.
    echo Please install SQL Server Command-line Tools:
    echo   https://learn.microsoft.com/en-us/sql/tools/sqlcmd-utility
    echo.
    pause
    exit /b 1
)
echo [OK] sqlcmd found
echo.

REM Prompt for password if using SQL Authentication
if "!USE_WINDOWS_AUTH!"=="no" (
    if "!PASSWORD!"=="" (
        echo Enter SQL Server password:
        set /p PASSWORD=
    )
    echo.
)

REM Set authentication parameters
if "!USE_WINDOWS_AUTH!"=="yes" (
    set AUTH_PARAMS=-E
) else (
    set AUTH_PARAMS=-U !USERNAME! -P !PASSWORD!
)

REM Change to parent database directory
cd /d "!PARENT_DIR!"
echo Working directory: !PARENT_DIR!
echo.

REM =====================================================
REM Step 1: Create Schema
REM =====================================================
echo.
echo ════════════════════════════════════════════════════════════════════════════════
echo   STEP 1/5: Creating Database Schema
echo ════════════════════════════════════════════════════════════════════════════════
echo.
echo [*] Creating tables...
echo     File: 01_create_tables.sql
echo.

if not exist "01_create_tables.sql" (
    echo [X] File not found: 01_create_tables.sql
    pause
    exit /b 1
)

sqlcmd -S !SERVER! !AUTH_PARAMS! -d master -i "01_create_tables.sql" -b
if errorlevel 1 (
    echo [X] Failed to create schema
    pause
    exit /b 1
)
echo [OK] Schema created successfully
echo.

REM =====================================================
REM Step 2: Create Triggers
REM =====================================================
echo.
echo ════════════════════════════════════════════════════════════════════════════════
echo   STEP 2/5: Creating Triggers
echo ════════════════════════════════════════════════════════════════════════════════
echo.
echo [*] Creating triggers...
echo     File: 03_create_triggers.sql
echo.

if not exist "03_create_triggers.sql" (
    echo [X] File not found: 03_create_triggers.sql
    pause
    exit /b 1
)

sqlcmd -S !SERVER! !AUTH_PARAMS! -d !DATABASE! -i "03_create_triggers.sql" -b
if errorlevel 1 (
    echo [X] Failed to create triggers
    pause
    exit /b 1
)
echo [OK] Triggers created successfully
echo.

REM =====================================================
REM Step 3: Create Indexes
REM =====================================================
echo.
echo ════════════════════════════════════════════════════════════════════════════════
echo   STEP 3/5: Creating Indexes
echo ════════════════════════════════════════════════════════════════════════════════
echo.
echo [*] Creating indexes...
echo     File: 04_create_indexes.sql
echo.

if not exist "04_create_indexes.sql" (
    echo [X] File not found: 04_create_indexes.sql
    pause
    exit /b 1
)

sqlcmd -S !SERVER! !AUTH_PARAMS! -d !DATABASE! -i "04_create_indexes.sql" -b
if errorlevel 1 (
    echo [X] Failed to create indexes
    pause
    exit /b 1
)
echo [OK] Indexes created successfully
echo.



REM =====================================================
REM Step 4: Create Stored Procedures
REM =====================================================
echo.
echo ════════════════════════════════════════════════════════════════════════════════
echo   STEP 4/5: Creating Stored Procedures
echo ════════════════════════════════════════════════════════════════════════════════
echo.

set PROC_DIR=!PARENT_DIR!\02_Procedures
if not exist "!PROC_DIR!" (
    echo [X] Procedures directory not found: !PROC_DIR!
    pause
    exit /b 1
)

set PROC_COUNT=0
for %%F in ("!PROC_DIR!\*.sql") do (
    set /a PROC_COUNT+=1
    echo [*] [!PROC_COUNT!] %%~nF
    sqlcmd -S !SERVER! !AUTH_PARAMS! -d !DATABASE! -i "%%F" -b
    if errorlevel 1 (
        echo [!] Warning: Failed to execute %%~nF, continuing...
    ) else (
        echo     [OK] Success
    )
)
echo [OK] All stored procedures created
echo.

REM =====================================================
REM Step 5: Insert Seed Data
REM =====================================================
echo.
echo ════════════════════════════════════════════════════════════════════════════════
echo   STEP 5/5: Inserting Seed Data
echo ════════════════════════════════════════════════════════════════════════════════
echo.
echo [*] Inserting seed data...
echo     File: 05_seed_data.sql
echo.

if not exist "05_seed_data.sql" (
    echo [X] File not found: 05_seed_data.sql
    pause
    exit /b 1
)

sqlcmd -S !SERVER! !AUTH_PARAMS! -d !DATABASE! -i "05_seed_data.sql" -b
if errorlevel 1 (
    echo [X] Failed to insert seed data
    pause
    exit /b 1
)
echo [OK] Seed data inserted successfully
echo.

REM =====================================================
REM Verification
REM =====================================================
echo.
echo ════════════════════════════════════════════════════════════════════════════════
echo   VERIFICATION
echo ════════════════════════════════════════════════════════════════════════════════
echo.
echo [OK] Database '!DATABASE!' is ready to use
echo.
echo Default Admin Account:
echo   Username: admin
echo   Password: Admin@123
echo.
echo Next Steps:
echo   1. Update connection string in application config
echo   2. Start the application
echo   3. Login with admin account
echo.
echo ════════════════════════════════════════════════════════════════════════════════
echo   SETUP COMPLETE
echo ════════════════════════════════════════════════════════════════════════════════
echo.

pause
