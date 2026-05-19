# 🔧 Hướng Dẫn Cấu Hình SQLTools trong VS Code

## ✅ Database Đã Được Cài Đặt Thành Công!

Database `PhongKhamYTe` đã được tạo với:
- ✅ 16 bảng dữ liệu
- ✅ 2 triggers
- ✅ 6 indexes
- ✅ 63+ stored procedures
- ✅ Dữ liệu mẫu (20 chuyên khoa, 20 phòng, 20 tài khoản, v.v.)

---

## 📦 Bước 1: Cài Đặt Extension SQLTools

### 1.1. Mở VS Code Extensions

Nhấn `Ctrl + Shift + X` hoặc click vào biểu tượng Extensions ở sidebar

### 1.2. Cài Đặt 2 Extensions

Tìm và cài đặt:

1. **SQLTools** (by Matheus Teixeira)
   - Extension chính để quản lý database

2. **SQLTools Microsoft SQL Server/Azure** (by Matheus Teixeira)
   - Driver cho SQL Server

---

## 🔌 Bước 2: Tạo Kết Nối SQL Server

### 2.1. Mở SQLTools

- Nhấn `Ctrl + Shift + P`
- Gõ: `SQLTools: Add New Connection`
- Chọn `Microsoft SQL Server`

### 2.2. Điền Thông Tin Kết Nối

Dựa vào hình ảnh bạn gửi, điền như sau:

```
Connection name: PhongKhamYTe
Connection group: (để trống hoặc "Local")
Connect using: Server and Port

Server Address: localhost
Port: 1433
Database: PhongKhamYTe
Username: (để trống - dùng Windows Auth)
Use password: SQLTools Driver Credentials

MSSQL Tedious driver specific options:
  instanceName: SQLEXPRESS
  encrypt: ✓ (checked)
  trustServerCertificate: (để trống)
  
Over SSH: Disabled
Connection Timeout: 15
Show records default limit: 50
```

### 2.3. Cấu Hình Chi Tiết

**Quan Trọng**: Vì bạn đang dùng SQL Server Express với Windows Authentication:

1. **Server Address**: `localhost`
2. **Port**: `1433`
3. **Database**: `PhongKhamYTe`
4. **Username**: Để trống (dùng Windows Auth)
5. **Use password**: Chọn `SQLTools Driver Credentials`
6. **instanceName**: `SQLEXPRESS` (quan trọng!)
7. **encrypt**: Check ✓
8. **trustServerCertificate**: Để trống hoặc check ✓ nếu lỗi SSL

---

## 📝 Bước 3: Cấu Hình File settings.json

Nếu muốn cấu hình thủ công, mở file `.vscode/settings.json` và thêm:

```json
{
  "sqltools.connections": [
    {
      "previewLimit": 50,
      "server": "localhost",
      "port": 1433,
      "driver": "MSSQL",
      "name": "PhongKhamYTe",
      "database": "PhongKhamYTe",
      "username": "",
      "password": "",
      "mssqlOptions": {
        "instanceName": "SQLEXPRESS",
        "encrypt": true,
        "trustServerCertificate": true,
        "appName": "SQLTools"
      }
    }
  ]
}
```

---

## 🧪 Bước 4: Test Kết Nối

### 4.1. Kết Nối

1. Mở SQLTools sidebar (biểu tượng database ở sidebar)
2. Click vào connection `PhongKhamYTe`
3. Click `Connect`

### 4.2. Kiểm Tra Database

Sau khi kết nối thành công, bạn sẽ thấy:

```
PhongKhamYTe
├── Tables (16)
│   ├── BacSi
│   ├── BenhNhan
│   ├── ChuyenKhoa
│   ├── DonThuoc
│   ├── DonThuoc_ChiTiet
│   ├── DotKham
│   ├── LeTan
│   ├── LichKham
│   ├── LichSuTrangThai
│   ├── Phong
│   ├── PhieuKham
│   ├── PhieuTongHop
│   ├── QuanLy
│   ├── TaiKhoan
│   ├── Thuoc
│   └── TheoDoiChuyenKhoa
├── Views (0)
├── Stored Procedures (63+)
│   ├── sp_DangNhap
│   ├── sp_TimBenhNhan
│   ├── sp_TaoDotKham
│   └── ... (60+ more)
└── Functions (0)
```

---

## 🎯 Bước 5: Sử Dụng SQLTools

### 5.1. Chạy Query

1. Tạo file mới: `test.sql`
2. Gõ query:

```sql
-- Kiểm tra tài khoản
SELECT * FROM TaiKhoan;

-- Kiểm tra bệnh nhân
SELECT * FROM BenhNhan;

-- Kiểm tra bác sĩ
SELECT * FROM BacSi;
```

3. Chọn connection `PhongKhamYTe` ở góc dưới bên phải
4. Nhấn `Ctrl + E Ctrl + E` để chạy query

### 5.2. Browse Data

- Click vào bảng trong SQLTools sidebar
- Chọn `Show Table Records` để xem dữ liệu

### 5.3. Chạy Stored Procedure

```sql
-- Test đăng nhập
EXEC sp_DangNhap @TenDangNhap = 'admin', @MatKhau = '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918';

-- Tìm bệnh nhân
EXEC sp_TimBenhNhan @TimKiem = '001234567890';

-- Lấy danh sách bác sĩ
EXEC sp_GetAllBacSi;
```

---

## 🔐 Tài Khoản Mặc Định

| Username | Password | Password Hash (SHA-256) | Role |
|----------|----------|------------------------|------|
| admin | Admin@123 | 8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918 | Quản lý |
| quanly01 | Admin@123 | 8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918 | Quản lý |
| letan01 | Admin@123 | 8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918 | Lễ tân |
| bsnguyenvana | Admin@123 | 8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918 | Bác sĩ |

---

## 🐛 Khắc Phục Sự Cố

### Lỗi: "Cannot connect to server"

**Nguyên nhân**: SQL Server không chạy hoặc cấu hình sai

**Giải pháp**:
1. Kiểm tra SQL Server đang chạy:
   ```powershell
   Get-Service -Name "MSSQL*"
   ```
2. Đảm bảo `instanceName` là `SQLEXPRESS`
3. Thử kết nối với `trustServerCertificate: true`

### Lỗi: "Login failed"

**Nguyên nhân**: Không dùng đúng authentication mode

**Giải pháp**:
- Để trống `username` và `password` để dùng Windows Authentication
- Hoặc cấu hình SQL Server để cho phép SQL Authentication

### Lỗi: "Database not found"

**Nguyên nhân**: Database chưa được tạo

**Giải pháp**:
- Chạy lại script `setup-database.bat`
- Kiểm tra database đã tồn tại:
  ```sql
  SELECT name FROM sys.databases WHERE name = 'PhongKhamYTe';
  ```

### Lỗi: "SSL/TLS error"

**Nguyên nhân**: Vấn đề với certificate

**Giải pháp**:
- Thêm `trustServerCertificate: true` vào cấu hình
- Hoặc tắt `encrypt`

---

## 📚 Các Query Hữu Ích

### Kiểm Tra Cấu Trúc Database

```sql
-- Liệt kê tất cả bảng
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';

-- Liệt kê tất cả stored procedures
SELECT ROUTINE_NAME FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_TYPE = 'PROCEDURE';

-- Liệt kê tất cả triggers
SELECT name FROM sys.triggers WHERE parent_class = 1;

-- Liệt kê tất cả indexes
SELECT name, type_desc FROM sys.indexes WHERE object_id = OBJECT_ID('BenhNhan');
```

### Kiểm Tra Dữ Liệu

```sql
-- Đếm số lượng bản ghi
SELECT 
    'ChuyenKhoa' as TableName, COUNT(*) as RecordCount FROM ChuyenKhoa
UNION ALL
SELECT 'Phong', COUNT(*) FROM Phong
UNION ALL
SELECT 'TaiKhoan', COUNT(*) FROM TaiKhoan
UNION ALL
SELECT 'BacSi', COUNT(*) FROM BacSi
UNION ALL
SELECT 'LeTan', COUNT(*) FROM LeTan
UNION ALL
SELECT 'QuanLy', COUNT(*) FROM QuanLy
UNION ALL
SELECT 'BenhNhan', COUNT(*) FROM BenhNhan
UNION ALL
SELECT 'Thuoc', COUNT(*) FROM Thuoc;
```

### Test Stored Procedures

```sql
-- Test authentication
EXEC sp_DangNhap 
    @TenDangNhap = 'admin', 
    @MatKhau = '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918';

-- Test patient search
EXEC sp_TimBenhNhan @TimKiem = 'Nguyễn';

-- Test doctor availability
EXEC sp_GetBacSiKhaDung @NgayKham = '2026-05-18';

-- Test get all specialties
EXEC sp_GetAllChuyenKhoa;
```

---

## 🎨 Tùy Chỉnh SQLTools

### Theme

Thêm vào `settings.json`:

```json
{
  "sqltools.results.customization": {
    "table": {
      "showVerticalLines": true,
      "showHorizontalLines": true
    }
  },
  "sqltools.format": {
    "language": "sql",
    "indent": "  ",
    "reservedWordCase": "upper"
  }
}
```

### Shortcuts

- `Ctrl + E Ctrl + E`: Chạy query hiện tại
- `Ctrl + E Ctrl + H`: Xem lịch sử query
- `Ctrl + E Ctrl + B`: Bookmark query
- `Ctrl + E Ctrl + D`: Mô tả bảng

---

## ✅ Checklist Hoàn Thành

- [ ] Cài đặt SQLTools extension
- [ ] Cài đặt SQLTools MSSQL driver
- [ ] Tạo connection với instanceName = SQLEXPRESS
- [ ] Test kết nối thành công
- [ ] Xem được 16 bảng trong database
- [ ] Xem được 63+ stored procedures
- [ ] Chạy được query test
- [ ] Chạy được stored procedure test

---

## 📞 Hỗ Trợ

Nếu gặp vấn đề:

1. Kiểm tra SQL Server đang chạy
2. Kiểm tra cấu hình connection (đặc biệt `instanceName`)
3. Xem log lỗi trong VS Code Output panel (chọn SQLTools)
4. Thử kết nối bằng sqlcmd để xác nhận:
   ```cmd
   sqlcmd -S localhost\SQLEXPRESS -E -d PhongKhamYTe -Q "SELECT @@VERSION"
   ```

---

**Tác giả**: Phòng Khám Y Tế Hưng Hà  
**Ngày cập nhật**: 2026-05-17  
**Phiên bản**: 1.0
