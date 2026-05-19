# 📝 Tóm Tắt Các Thay Đổi - Database Setup Scripts

## 🔧 Các Lỗi Đã Sửa

### 1. **Lỗi Đường Dẫn File** ✅
**Vấn đề**: Script tìm kiếm các file SQL trong cùng thư mục với script, nhưng các file SQL nằm ở thư mục cha.

**Giải pháp**:
- Thêm biến `PARENT_DIR` để trỏ đến thư mục cha
- Thay đổi `cd` để chuyển đến thư mục cha
- Cập nhật đường dẫn `Procedures` thành `02_Procedures`

**Files đã sửa**:
- `setup-database.bat`
- `setup-database.ps1`
- `setup-database.sh`

---

### 2. **Lỗi Kết Nối SQL Server** ✅
**Vấn đề**: Script kết nối tới `localhost` nhưng SQL Server Express cần `localhost\SQLEXPRESS`

**Giải pháp**:
- Thay đổi server mặc định từ `localhost` thành `localhost\SQLEXPRESS`
- Loại bỏ tham số port (`,1433`) vì SQL Server Express không cần

**Files đã sửa**:
- `setup-database.bat`
- `setup-database.ps1`
- `setup-database.sh`

---

### 3. **Lỗi Authentication** ✅
**Vấn đề**: SQL Server Express mặc định chỉ cho phép Windows Authentication, không cho phép SQL Server Authentication (tài khoản SA)

**Giải pháp**:
- Thêm tham số `USE_WINDOWS_AUTH` để chọn loại authentication
- Mặc định sử dụng Windows Authentication (`-E`)
- Cho phép chuyển sang SQL Authentication nếu cần

**Files đã sửa**:
- `setup-database.bat`

---

### 4. **Thiếu Seed Data** ✅
**Vấn đề**: File `.ps1` và `.sh` không có bước import seed data

**Giải pháp**:
- Thêm Step 5: Insert Seed Data vào cả 2 file
- Thêm thông báo thành công sau khi import

**Files đã sửa**:
- `setup-database.ps1`
- `setup-database.sh`

---

## 📋 Cấu Trúc Thư Mục Hiện Tại

```
PhongKhamYTe/Database/
├── 01_create_tables.sql          ← File SQL ở thư mục cha
├── 03_create_triggers.sql
├── 04_create_indexes.sql
├── 05_seed_data.sql
├── 02_Procedures/                ← Thư mục procedures
│   ├── 01_Authentication.sql
│   ├── 02_Patient_Management.sql
│   └── ... (16 files)
└── auto install batabase/        ← Thư mục scripts
    ├── setup-database.bat        ← Script Windows
    ├── setup-database.ps1        ← Script PowerShell
    ├── setup-database.sh         ← Script macOS/Linux
    └── ... (tài liệu)
```

---

## 🚀 Cách Sử Dụng Sau Khi Sửa

### Windows (Khuyến Nghị)

```cmd
cd "C:\Users\The0cean\Downloads\Đồ án\Đồ án\PhongKhamYTe\Database\auto install batabase"
setup-database.bat
```

**Tham số mặc định**:
- Server: `localhost\SQLEXPRESS`
- Database: `PhongKhamYTe`
- Authentication: Windows Authentication (không cần mật khẩu)

### Windows với SQL Authentication

```cmd
setup-database.bat localhost\SQLEXPRESS PhongKhamYTe no sa YourPassword
```

**Tham số**:
1. Server: `localhost\SQLEXPRESS`
2. Database: `PhongKhamYTe`
3. Use Windows Auth: `no` (sử dụng SQL Auth)
4. Username: `sa`
5. Password: `YourPassword`

### PowerShell

```powershell
.\setup-database.ps1 -Server "localhost\SQLEXPRESS" -Database "PhongKhamYTe"
```

### macOS / Linux

```bash
chmod +x setup-database.sh
./setup-database.sh "localhost\\SQLEXPRESS" "PhongKhamYTe"
```

---

## ✅ Các Bước Script Thực Hiện

1. **Step 1/5**: Tạo database và bảng dữ liệu (16 bảng)
2. **Step 2/5**: Tạo triggers (2 triggers)
3. **Step 3/5**: Tạo indexes (tối ưu hóa)
4. **Step 4/5**: Tạo stored procedures (16 files trong `02_Procedures`)
5. **Step 5/5**: Import seed data (20 chuyên khoa, 20 phòng, 20 tài khoản, v.v.)

---

## 🔐 Tài Khoản Mặc Định Sau Khi Cài Đặt

| Username | Password | Role |
|----------|----------|------|
| admin | Admin@123 | Quản lý |
| quanly01 | Admin@123 | Quản lý |
| letan01 | Admin@123 | Lễ tân |
| bsnguyenvana | Admin@123 | Bác sĩ |

---

## 🐛 Khắc Phục Sự Cố

### Lỗi: "Login failed for user 'sa'"

**Nguyên nhân**: SQL Server Express chỉ cho phép Windows Authentication

**Giải pháp**: Chạy script mà không cần tham số (sẽ tự động dùng Windows Auth)

```cmd
setup-database.bat
```

### Lỗi: "File not found: 01_create_tables.sql"

**Nguyên nhân**: Script không tìm thấy file SQL

**Giải pháp**: Đảm bảo cấu trúc thư mục đúng như trên

### Lỗi: "Cannot open database 'PhongKhamYTe'"

**Nguyên nhân**: Database chưa được tạo ở Step 1

**Giải pháp**: Kiểm tra log lỗi ở Step 1, có thể do quyền truy cập

---

## 📊 Kết Quả Mong Đợi

Sau khi chạy script thành công:

```
✅ Database 'PhongKhamYTe' is ready to use

📊 Tổng kết:
   • 20 Chuyên khoa
   • 20 Phòng khám
   • 20 Tài khoản (admin/Admin@123)
   • 2 Quản lý
   • 3 Lễ tân
   • 15 Bác sĩ (3 chuẩn đoán, 12 chuyên khoa)
   • 20 Bệnh nhân
   • 20 Thuốc

🔑 Tài khoản đăng nhập:
   • Admin: admin / Admin@123
   • Quản lý: quanly01 / Admin@123
   • Lễ tân: letan01 / Admin@123
   • Bác sĩ: bsnguyenvana / Admin@123

✅ Hệ thống đã sẵn sàng sử dụng!
```

---

## 📅 Lịch Sử Thay Đổi

**Version 1.1** - 2026-05-17
- ✅ Sửa lỗi đường dẫn file
- ✅ Sửa lỗi kết nối SQL Server Express
- ✅ Thêm hỗ trợ Windows Authentication
- ✅ Thêm seed data vào `.ps1` và `.sh`
- ✅ Cập nhật tài liệu

**Version 1.0** - 2026-05-17
- 🎉 Phiên bản đầu tiên

---

**Tác giả**: Phòng Khám Y Tế Hưng Hà  
**Ngày cập nhật**: 2026-05-17
