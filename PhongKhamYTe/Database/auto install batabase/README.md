# 🏥 Phòng Khám Y Tế Hưng Hà - Database Setup

## ⚡ Cài Đặt Nhanh (3 Bước)

### Bước 1: Cài Đặt SQL Server
- **Windows**: Tải SQL Server Express từ https://www.microsoft.com/en-us/sql-server/sql-server-downloads
- **macOS/Linux**: Sử dụng Docker hoặc Homebrew (xem SETUP_GUIDE.md)

### Bước 2: Cài Đặt SQL Tools
- **Windows**: Tải sqlcmd từ https://learn.microsoft.com/en-us/sql/tools/sqlcmd-utility
- **macOS**: `brew install mssql-tools`
- **Linux**: `sudo apt-get install mssql-tools`

### Bước 3: Chạy Script Setup

#### Windows
```cmd
setup-database.bat
```

#### macOS / Linux
```bash
chmod +x setup-database.sh
./setup-database.sh
```

---

## 📖 Hướng Dẫn Chi Tiết

Xem file **SETUP_GUIDE.md** để có hướng dẫn đầy đủ với:
- ✅ Yêu cầu hệ thống
- ✅ Cài đặt SQL Server chi tiết
- ✅ Cài đặt SQL Tools
- ✅ Khắc phục sự cố
- ✅ Xác minh cài đặt

---

## 🔐 Tài Khoản Mặc Định

| Trường | Giá Trị |
|-------|--------|
| Username | admin |
| Password | Admin@123 |

---

## 📁 Các File Trong Thư Mục

| File | Mô Tả |
|------|-------|
| `setup-database.bat` | Script cho Windows |
| `setup-database.sh` | Script cho macOS/Linux |
| `setup-database.ps1` | Script PowerShell cho Windows |
| `SETUP_GUIDE.md` | Hướng dẫn chi tiết |
| `README.md` | File này |

---

## ❓ Gặp Vấn Đề?

1. Xem phần "Khắc Phục Sự Cố" trong SETUP_GUIDE.md
2. Kiểm tra log trong thư mục `Debug/`
3. Liên hệ hỗ trợ

---

**Phiên Bản**: 1.0  
**Ngày Cập Nhật**: 2026-05-17
