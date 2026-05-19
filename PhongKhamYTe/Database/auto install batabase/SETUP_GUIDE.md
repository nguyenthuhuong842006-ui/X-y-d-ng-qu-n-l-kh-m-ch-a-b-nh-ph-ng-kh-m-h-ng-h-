# 📚 Hướng Dẫn Cài Đặt Database - Phòng Khám Y Tế Hưng Hà

## 📋 Mục Lục
1. [Yêu Cầu Hệ Thống](#yêu-cầu-hệ-thống)
2. [Cài Đặt SQL Server](#cài-đặt-sql-server)
3. [Cài Đặt SQL Tools](#cài-đặt-sql-tools)
4. [Chạy Script Setup](#chạy-script-setup)
5. [Xác Minh Cài Đặt](#xác-minh-cài-đặt)
6. [Khắc Phục Sự Cố](#khắc-phục-sự-cố)

---

## 🖥️ Yêu Cầu Hệ Thống

### Tối Thiểu
- **RAM**: 2GB
- **Dung Lượng Ổ Cứng**: 500MB
- **Hệ Điều Hành**: Windows 7+, macOS 10.12+, hoặc Linux (Ubuntu 16.04+)

### Khuyến Nghị
- **RAM**: 4GB+
- **Dung Lượng Ổ Cứng**: 1GB+
- **Hệ Điều Hành**: Windows 10+, macOS 10.15+, hoặc Linux (Ubuntu 20.04+)

---

## 🔧 Cài Đặt SQL Server

### Windows

#### Phương Pháp 1: SQL Server Express (Khuyến Nghị)

1. **Tải SQL Server Express**
   - Truy cập: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Chọn "Express" (miễn phí)
   - Tải file installer

2. **Cài Đặt**
   - Chạy file installer
   - Chọn "Custom" installation
   - Chọn các thành phần:
     - ✓ Database Engine
     - ✓ SQL Server Management Studio (SSMS) - tùy chọn
   - Chọn "Mixed Mode" authentication
   - Đặt mật khẩu SA (ghi nhớ mật khẩu này)
   - Hoàn thành cài đặt

3. **Xác Minh Cài Đặt**
   ```cmd
   sqlcmd -S localhost -U sa -P YourPassword
   1> SELECT @@VERSION
   2> GO
   ```

#### Phương Pháp 2: Docker (Nếu Có Docker)

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123" `
  -p 1433:1433 `
  -d mcr.microsoft.com/mssql/server:2019-latest
```

### macOS

#### Phương Pháp 1: Docker (Khuyến Nghị)

1. **Cài Đặt Docker**
   - Tải từ: https://www.docker.com/products/docker-desktop
   - Cài đặt và khởi động

2. **Chạy SQL Server Container**
   ```bash
   docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123" \
     -p 1433:1433 \
     -d mcr.microsoft.com/mssql/server:2019-latest
   ```

3. **Xác Minh**
   ```bash
   sqlcmd -S localhost -U sa -P YourPassword123
   1> SELECT @@VERSION
   2> GO
   ```

#### Phương Pháp 2: Homebrew

```bash
# Cài đặt SQL Server
brew tap microsoft/mssql-release https://github.com/Microsoft/homebrew-mssql-release
brew install mssql-server

# Chạy SQL Server
/usr/local/opt/mssql-server/bin/mssql-conf setup
```

### Linux (Ubuntu)

#### Phương Pháp 1: Docker (Khuyến Nghị)

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123" \
  -p 1433:1433 \
  -d mcr.microsoft.com/mssql/server:2019-latest
```

#### Phương Pháp 2: Cài Đặt Trực Tiếp

```bash
# Thêm Microsoft repository
curl https://packages.microsoft.com/keys/microsoft.asc | sudo apt-key add -
curl https://packages.microsoft.com/config/ubuntu/20.04/mssql-server-2019.list | sudo tee /etc/apt/sources.list.d/mssql-server-2019.list

# Cài đặt SQL Server
sudo apt-get update
sudo apt-get install -y mssql-server

# Chạy setup
sudo /opt/mssql/bin/mssql-conf setup
```

---

## 🛠️ Cài Đặt SQL Tools

### Windows

#### Phương Pháp 1: SQL Server Command-line Tools (sqlcmd)

1. **Tải ODBC Driver**
   - Truy cập: https://learn.microsoft.com/en-us/sql/connect/odbc/download-odbc-driver-for-sql-server
   - Tải phiên bản mới nhất

2. **Tải sqlcmd**
   - Truy cập: https://learn.microsoft.com/en-us/sql/tools/sqlcmd-utility
   - Tải file installer

3. **Cài Đặt**
   - Chạy các file installer
   - Làm theo hướng dẫn

#### Phương Pháp 2: Sử Dụng Chocolatey

```powershell
# Cài đặt Chocolatey (nếu chưa có)
Set-ExecutionPolicy Bypass -Scope Process -Force; [System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072; iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))

# Cài đặt sqlcmd
choco install sqlserver-cmdlineutils -y
```

### macOS

```bash
# Sử dụng Homebrew
brew tap microsoft/mssql-release https://github.com/Microsoft/homebrew-mssql-release
brew install mssql-tools

# Thêm vào PATH
echo 'export PATH="$PATH:/usr/local/opt/mssql-tools/bin"' >> ~/.bash_profile
source ~/.bash_profile
```

### Linux (Ubuntu)

```bash
# Cài đặt ODBC Driver
curl https://packages.microsoft.com/keys/microsoft.asc | sudo apt-key add -
curl https://packages.microsoft.com/config/ubuntu/20.04/prod.list | sudo tee /etc/apt/sources.list.d/mssql-release.list
sudo apt-get update
sudo ACCEPT_EULA=Y apt-get install -y msodbcsql17

# Cài đặt sqlcmd
sudo ACCEPT_EULA=Y apt-get install -y mssql-tools

# Thêm vào PATH
echo 'export PATH="$PATH:/opt/mssql-tools/bin"' >> ~/.bashrc
source ~/.bashrc
```

---

## ▶️ Chạy Script Setup

### Windows

#### Phương Pháp 1: Batch Script (.bat)

1. **Mở Command Prompt**
   - Nhấn `Win + R`
   - Gõ `cmd` và nhấn Enter

2. **Điều Hướng Đến Thư Mục Database**
   ```cmd
   cd C:\Users\YourUsername\Downloads\Đồ án\Đồ án\PhongKhamYTe\Database
   ```

3. **Chạy Script**
   ```cmd
   setup-database.bat
   ```

4. **Nhập Thông Tin**
   - Server: `localhost` (hoặc tên server của bạn)
   - Database: `PhongKhamYTe`
   - Username: `sa`
   - Password: (mật khẩu SA bạn đặt khi cài SQL Server)

#### Phương Pháp 2: PowerShell Script (.ps1)

1. **Mở PowerShell (Admin)**
   - Nhấn `Win + X`
   - Chọn "Windows PowerShell (Admin)"

2. **Cho Phép Chạy Script**
   ```powershell
   Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
   ```

3. **Điều Hướng Đến Thư Mục Database**
   ```powershell
   cd "C:\Users\YourUsername\Downloads\Đồ án\Đồ án\PhongKhamYTe\Database"
   ```

4. **Chạy Script**
   ```powershell
   .\setup-database.ps1 -Server localhost -Database PhongKhamYTe -Username sa -Password "YourPassword"
   ```

### macOS / Linux

1. **Mở Terminal**

2. **Điều Hướng Đến Thư Mục Database**
   ```bash
   cd ~/Downloads/Đồ\ án/Đồ\ án/PhongKhamYTe/Database
   ```

3. **Cấp Quyền Thực Thi**
   ```bash
   chmod +x setup-database.sh
   ```

4. **Chạy Script**
   ```bash
   ./setup-database.sh localhost PhongKhamYTe 1433 sa
   ```

5. **Nhập Mật Khẩu**
   - Khi được yêu cầu, nhập mật khẩu SA

---

## ✅ Xác Minh Cài Đặt

### Kiểm Tra Database Đã Được Tạo

#### Sử Dụng sqlcmd

```cmd
sqlcmd -S localhost -U sa -P YourPassword
1> SELECT name FROM sys.databases WHERE name = 'PhongKhamYTe'
2> GO
```

Kết quả mong đợi:
```
name
----
PhongKhamYTe
```

#### Sử Dụng SQL Server Management Studio (SSMS)

1. **Mở SSMS**
2. **Kết Nối**
   - Server name: `localhost`
   - Authentication: `SQL Server Authentication`
   - Login: `sa`
   - Password: (mật khẩu SA)
3. **Kiểm Tra**
   - Mở "Databases"
   - Tìm "PhongKhamYTe"

### Kiểm Tra Bảng Dữ Liệu

```sql
USE PhongKhamYTe
GO

SELECT COUNT(*) as TableCount FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'
GO

SELECT COUNT(*) as ProcedureCount FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_TYPE = 'PROCEDURE'
GO
```

Kết quả mong đợi:
- TableCount: 16
- ProcedureCount: ~63

---

## 🔐 Tài Khoản Mặc Định

Sau khi cài đặt thành công, bạn có thể đăng nhập vào ứng dụng với:

| Trường | Giá Trị |
|-------|--------|
| **Username** | admin |
| **Password** | Admin@123 |
| **Role** | Administrator |

⚠️ **Lưu Ý**: Hãy thay đổi mật khẩu này sau lần đăng nhập đầu tiên!

---

## 🐛 Khắc Phục Sự Cố

### Lỗi: "sqlcmd not found"

**Nguyên Nhân**: SQL Tools chưa được cài đặt hoặc không trong PATH

**Giải Pháp**:
1. Cài đặt SQL Server Command-line Tools (xem phần [Cài Đặt SQL Tools](#cài-đặt-sql-tools))
2. Thêm đường dẫn vào PATH:
   - **Windows**: `C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn`
   - **macOS**: `/usr/local/opt/mssql-tools/bin`
   - **Linux**: `/opt/mssql-tools/bin`

### Lỗi: "Login failed for user 'sa'"

**Nguyên Nhân**: Mật khẩu sai hoặc SQL Server không chạy

**Giải Pháp**:
1. Kiểm tra SQL Server đang chạy
2. Xác minh mật khẩu SA
3. Thử kết nối lại:
   ```cmd
   sqlcmd -S localhost -U sa -P YourPassword
   ```

### Lỗi: "Cannot open database 'PhongKhamYTe'"

**Nguyên Nhân**: Database chưa được tạo

**Giải Pháp**:
1. Chạy lại script setup
2. Kiểm tra quyền truy cập của tài khoản SA
3. Xem log lỗi trong thư mục Database/Debug

### Lỗi: "File not found: 01_create_tables.sql"

**Nguyên Nhân**: Script không ở đúng thư mục

**Giải Pháp**:
1. Đảm bảo bạn ở thư mục `Database`
2. Kiểm tra các file SQL tồn tại:
   - `01_create_tables.sql`
   - `03_create_triggers.sql`
   - `04_create_indexes.sql`
   - `05_seed_data.sql`
   - Thư mục `Procedures/`

### Lỗi: "Connection timeout"

**Nguyên Nhân**: SQL Server không phản hồi

**Giải Pháp**:
1. Kiểm tra SQL Server đang chạy
2. Kiểm tra firewall cho phép port 1433
3. Thử kết nối với tên server khác:
   ```cmd
   sqlcmd -S 127.0.0.1,1433 -U sa -P YourPassword
   ```

### Lỗi: "Permission denied" (macOS/Linux)

**Nguyên Nhân**: Script không có quyền thực thi

**Giải Pháp**:
```bash
chmod +x setup-database.sh
./setup-database.sh
```

---

## 📞 Hỗ Trợ Thêm

Nếu gặp vấn đề:

1. **Kiểm tra Log**
   - Xem file log trong thư mục `Database/Debug/`

2. **Liên Hệ Hỗ Trợ**
   - Email: support@phongkhamyte.local
   - Phone: +84 (0) 123 456 789

3. **Tài Liệu Tham Khảo**
   - SQL Server: https://learn.microsoft.com/en-us/sql/
   - sqlcmd: https://learn.microsoft.com/en-us/sql/tools/sqlcmd-utility

---

## ✨ Bước Tiếp Theo

Sau khi cài đặt database thành công:

1. ✅ Cập nhật connection string trong file cấu hình ứng dụng
2. ✅ Khởi động ứng dụng
3. ✅ Đăng nhập với tài khoản admin
4. ✅ Thay đổi mật khẩu admin
5. ✅ Bắt đầu sử dụng hệ thống

---

**Phiên Bản**: 1.0  
**Ngày Cập Nhật**: 2026-05-17  
**Tác Giả**: Phòng Khám Y Tế Hưng Hà
