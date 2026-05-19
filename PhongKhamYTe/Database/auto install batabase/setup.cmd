@echo off
REM =====================================================
REM Auto-detect OS and run appropriate setup script
REM =====================================================

setlocal enabledelayedexpansion

REM Check if running on Windows
if defined PROCESSOR_ARCHITECTURE (
    echo Detected: Windows
    echo.
    call setup-database.bat %*
    exit /b !errorlevel!
) else (
    echo Detected: Unix-like system
    echo.
    bash setup-database.sh %*
    exit /b $?
)
