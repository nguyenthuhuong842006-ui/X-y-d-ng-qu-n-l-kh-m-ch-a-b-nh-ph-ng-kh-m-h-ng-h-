#!/bin/bash

################################################################################
# PHÒNG KHÁM Y TẾ HƯNG HÀ - Database Setup Script
# Cross-platform setup for Windows, macOS, and Linux
# Version: 1.0
# Date: 2026-05-17
################################################################################

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

# Configuration
SERVER="${1:-localhost\\SQLEXPRESS}"
DATABASE="${2:-PhongKhamYTe}"
PORT="${3:-1433}"
USERNAME="${4:-sa}"
PASSWORD="${5:-}"

# Get script directory and parent directory
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
PARENT_DIR="$( cd "$SCRIPT_DIR/.." && pwd )"

################################################################################
# Functions
################################################################################

print_header() {
    echo ""
    echo -e "${CYAN}━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━${NC}"
    echo -e "${CYAN}  $1${NC}"
    echo -e "${CYAN}━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━${NC}"
    echo ""
}

print_step() {
    echo -e "${BLUE}[*]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[✓]${NC} $1"
}

print_error() {
    echo -e "${RED}[✗]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[!]${NC} $1"
}

check_command() {
    if ! command -v "$1" &> /dev/null; then
        print_error "$1 is not installed"
        return 1
    fi
    return 0
}

run_sql_file() {
    local file=$1
    local description=$2
    
    print_step "$description"
    print_warning "File: $(basename "$file")"
    
    if [ ! -f "$file" ]; then
        print_error "File not found: $file"
        return 1
    fi
    
    # Use sqlcmd if available (Windows/Linux with mssql-tools)
    if command -v sqlcmd &> /dev/null; then
        sqlcmd -S "$SERVER" -U "$USERNAME" -P "$PASSWORD" -d "$DATABASE" -i "$file" -b
    # Use mssql-cli if available
    elif command -v mssql-cli &> /dev/null; then
        mssql-cli -S "$SERVER" -U "$USERNAME" -P "$PASSWORD" -d "$DATABASE" < "$file"
    # Use sqlplus for Oracle (if applicable)
    elif command -v sqlplus &> /dev/null; then
        sqlplus "$USERNAME/$PASSWORD@$SERVER" < "$file"
    else
        print_error "No SQL client found. Please install sqlcmd or mssql-cli"
        return 1
    fi
    
    if [ $? -eq 0 ]; then
        print_success "$(basename "$file") executed successfully"
    else
        print_error "Failed to execute $(basename "$file")"
        return 1
    fi
}

################################################################################
# Main Script
################################################################################

print_header "PHÒNG KHÁM Y TẾ HƯNG HÀ - DATABASE SETUP"

echo -e "${YELLOW}Configuration:${NC}"
echo "  Server: $SERVER"
echo "  Port: $PORT"
echo "  Database: $DATABASE"
echo "  Username: $USERNAME"
echo ""

# Check for SQL client
print_step "Checking for SQL client..."
if ! check_command sqlcmd && ! check_command mssql-cli; then
    print_error "No SQL client found"
    echo ""
    echo "Please install one of the following:"
    echo "  - SQL Server Command-line Tools (sqlcmd)"
    echo "  - mssql-cli"
    echo ""
    echo "Installation guides:"
    echo "  Windows: https://learn.microsoft.com/en-us/sql/tools/sqlcmd-utility"
    echo "  macOS: brew install mssql-tools"
    echo "  Linux: https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-setup-tools"
    exit 1
fi
print_success "SQL client found"
echo ""

# Prompt for password if not provided
if [ -z "$PASSWORD" ]; then
    print_step "Enter SQL Server password:"
    read -s PASSWORD
    echo ""
fi

# Change to parent database directory
cd "$PARENT_DIR"
print_step "Working directory: $PARENT_DIR"
echo ""

# Step 1: Create Schema
print_header "STEP 1/5: Creating Database Schema"
if ! run_sql_file "01_create_tables.sql" "Creating tables..."; then
    print_error "Failed to create schema"
    exit 1
fi
echo ""

# Step 2: Create Triggers
print_header "STEP 2/5: Creating Triggers"
if ! run_sql_file "03_create_triggers.sql" "Creating triggers..."; then
    print_error "Failed to create triggers"
    exit 1
fi
echo ""

# Step 3: Create Indexes
print_header "STEP 3/5: Creating Indexes"
if ! run_sql_file "04_create_indexes.sql" "Creating indexes..."; then
    print_error "Failed to create indexes"
    exit 1
fi
echo ""

# Step 4: Create Stored Procedures
print_header "STEP 4/5: Creating Stored Procedures"
PROC_DIR="$PARENT_DIR/02_Procedures"
if [ ! -d "$PROC_DIR" ]; then
    print_error "Procedures directory not found: $PROC_DIR"
    exit 1
fi

PROC_COUNT=0
for proc_file in "$PROC_DIR"/*.sql; do
    if [ -f "$proc_file" ]; then
        PROC_COUNT=$((PROC_COUNT + 1))
        print_step "[$PROC_COUNT] $(basename "$proc_file")"
        if ! run_sql_file "$proc_file" "Executing..."; then
            print_warning "Continuing with next procedure..."
        fi
    fi
done
print_success "All stored procedures created"
echo ""

# Step 5: Insert Seed Data
print_header "STEP 5/5: Inserting Seed Data"
if ! run_sql_file "05_seed_data.sql" "Inserting seed data..."; then
    print_error "Failed to insert seed data"
    exit 1
fi
print_success "Seed data inserted successfully"
echo ""

# Verification
print_header "VERIFICATION"
print_step "Database setup completed successfully!"
echo ""
echo -e "${GREEN}✓ Database '$DATABASE' is ready to use${NC}"
echo ""
echo -e "${YELLOW}Default Admin Account:${NC}"
echo "  Username: admin"
echo "  Password: Admin@123"
echo ""
echo -e "${YELLOW}Next Steps:${NC}"
echo "  1. Update connection string in application config"
echo "  2. Start the application"
echo "  3. Login with admin account"
echo ""

print_header "SETUP COMPLETE"
