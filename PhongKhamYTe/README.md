# Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà

## Thông Tin Dự Án

- **Tên dự án**: Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
- **Công nghệ**: C# WinForms (.NET Framework 4.8) + SQL Server 2019+
- **Kiến trúc**: Stored Procedure-First (3-tier)
- **Phương pháp phát triển**: Agile (5 sprints, 12 tuần)

## Cấu Trúc Dự Án

```
PhongKhamYTe/
├── Helpers/              # Các lớp tiện ích
│   ├── DatabaseHelper.cs      # Xử lý kết nối và thực thi SP
│   ├── SessionManager.cs      # Quản lý phiên đăng nhập
│   ├── ConfigHelper.cs        # Đọc cấu hình từ App.config
│   └── ValidationHelper.cs    # Validate dữ liệu đầu vào
│
├── Forms/                # Các form chính
│   ├── frmDangNhap.cs         # Form đăng nhập
│   ├── Mainform.cs            # Form chính (shell container)
│   ├── frmTrangChu.cs         # Dashboard
│   ├── frmDatLichKham.cs      # Đặt lịch khám
│   ├── frmPhieuKham.cs        # Khám bệnh
│   ├── frmQuanLyNhanSu.cs     # Quản lý nhân sự
│   ├── frmQuanLyThuoc.cs      # Quản lý thuốc
│   └── frmBaoCao.cs           # Báo cáo thống kê
│
├── Dialogs/              # Các dialog popup
│   ├── dlgDoiMatKhau.cs       # Dialog đổi mật khẩu
│   ├── dlgDonThuoc.cs         # Dialog kê đơn thuốc
│   └── dlgXemProfile.cs       # Dialog xem profile
│
├── Controls/             # Custom controls
│   ├── RoundedButton.cs       # Button bo góc
│   ├── CardPanel.cs           # Panel với shadow
│   └── StatusBadge.cs         # Badge hiển thị trạng thái
│
├── Database/             # SQL scripts (symlink hoặc copy)
│   ├── 01_create_tables.sql
│   ├── 02_create_procedures.sql
│   ├── 03_create_triggers.sql
│   ├── 04_create_indexes.sql
│   └── 05_seed_data.sql
│
├── App.config            # Cấu hình ứng dụng
├── Program.cs            # Entry point
└── PhongKhamYTe.csproj   # Project file
```

## Yêu Cầu Hệ Thống

### Phần Mềm
- Windows 10/11
- .NET Framework 4.8
- SQL Server 2019 hoặc cao hơn
- Visual Studio 2019/2022 (để phát triển)

### Phần Cứng
- CPU: Intel Core i3 hoặc tương đương
- RAM: 4GB trở lên
- Ổ cứng: 500MB trống
- Màn hình: Độ phân giải tối thiểu 1280x720

## Cài Đặt và Chạy

### 1. Cài Đặt Database

```sql
-- Chạy các script theo thứ tự trong SQL Server Management Studio
-- 1. Tạo bảng
sqlcmd -S localhost -i Database/01_create_tables.sql

-- 2. Tạo stored procedures
sqlcmd -S localhost -i Database/02_create_procedures.sql

-- 3. Tạo triggers
sqlcmd -S localhost -i Database/03_create_triggers.sql

-- 4. Tạo indexes
sqlcmd -S localhost -i Database/04_create_indexes.sql

-- 5. Seed data
sqlcmd -S localhost -i Database/05_seed_data.sql
```

### 2. Cấu Hình Connection String

Mở file `App.config` và cập nhật connection string:

```xml
<connectionStrings>
  <add name="PhongKhamYTeConnection" 
       connectionString="Server=YOUR_SERVER;Database=PhongKhamYTe;Integrated Security=True;TrustServerCertificate=True;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 3. Build và Chạy

```bash
# Restore packages
dotnet restore

# Build project
dotnet build

# Run application
dotnet run
```

Hoặc mở solution trong Visual Studio và nhấn F5.

## Tài Khoản Mặc Định

Sau khi chạy seed data, sử dụng các tài khoản sau để đăng nhập:

| Vai trò | Username | Password | Mô tả |
|---------|----------|----------|-------|
| Quản lý | admin | Admin@123 | Tài khoản admin mặc định |
| Quản lý | quanly01 | Admin@123 | Tài khoản quản lý |
| Lễ tân | letan01 | Admin@123 | Tài khoản lễ tân |
| Bác sĩ | bsnguyenvana | Admin@123 | Bác sĩ chuẩn đoán |

## Kiến Trúc

### Stored Procedure-First Architecture

```
┌─────────────────────────────────────────┐
│     Presentation Layer (WinForms)       │
│  - Forms, Dialogs, Controls             │
│  - Chỉ hiển thị UI và validate input    │
└──────────────┬──────────────────────────┘
               │ DatabaseHelper.ExecuteSP()
               ▼
┌─────────────────────────────────────────┐
│   Business Logic Layer (SQL Server)     │
│  - Stored Procedures                    │
│  - Triggers                             │
│  - Toàn bộ logic nghiệp vụ              │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│      Data Access Layer (SQL Server)     │
│  - Tables, Indexes, Constraints         │
│  - Dữ liệu được lưu trữ                 │
└─────────────────────────────────────────┘
```

### Nguyên Tắc Thiết Kế

1. **Toàn bộ logic nghiệp vụ ở tầng database**: Không viết logic trong C# code
2. **UI chỉ gọi Stored Procedures**: Thông qua DatabaseHelper
3. **Validate ở cả client và server**: Client validate UX, server validate security
4. **Sử dụng transactions**: Đảm bảo tính ACID
5. **Xử lý lỗi rõ ràng**: Thông báo tiếng Việt, hướng dẫn xử lý

## Cấu Hình App.config

### Connection String
```xml
<connectionStrings>
  <add name="PhongKhamYTeConnection" 
       connectionString="..." />
</connectionStrings>
```

### Business Rules
- `GioiHanLichBacSi`: Số lịch tối đa của bác sĩ/ngày (mặc định: 30)
- `ThoiGianSuaBN_Phut`: Thời gian lễ tân được sửa BN (mặc định: 60 phút)
- `SoLanSaiLienTiep_KhoaTam`: Số lần sai liên tiếp trước khi khóa tạm (mặc định: 5)
- `ThoiGianKhoaTam_Giay`: Thời gian khóa tạm (mặc định: 30 giây)
- `SoLanSaiTongCong_KhoaVinh`: Số lần sai tổng cộng trước khi khóa vĩnh viễn (mặc định: 15)

### UI Configuration
- `UI_PrimaryColor`: Màu chủ đạo (#2D9CDB)
- `UI_BackgroundColor`: Màu nền (#F0F2F5)
- `UI_MinResolution`: Độ phân giải tối thiểu (1280x720)

### Performance
- `Database_Timeout`: Timeout cho database operations (30 giây)
- `Cache_Thuoc_Enabled`: Bật/tắt cache danh mục thuốc
- `Cache_Thuoc_Duration`: Thời gian cache (60 phút)

## Phát Triển

### Thêm Form Mới

1. Tạo file trong thư mục `Forms/`
2. Kế thừa từ `Form`
3. Thiết kế UI theo design system
4. Gọi SP qua `DatabaseHelper`

```csharp
using PhongKhamYTe.Helpers;

public partial class frmMyForm : Form
{
    public frmMyForm()
    {
        InitializeComponent();
    }

    private void LoadData()
    {
        var dt = DatabaseHelper.ExecuteSP("sp_GetData", 
            new SqlParameter("@Param", value));
        // Bind to UI
    }
}
```

### Thêm Stored Procedure Mới

1. Viết SP trong file `Database/02_create_procedures.sql`
2. Chạy script để tạo SP
3. Gọi từ C# qua `DatabaseHelper.ExecuteSP()`

## Testing

### Unit Tests
- Test DatabaseHelper với mock data
- Test validation logic
- Test SessionManager

### Integration Tests
- Test luồng QT1 đầy đủ
- Test luồng QT2 đầy đủ
- Test các luồng ngoại lệ

### Property Tests
- P-01: Tính duy nhất CCCD
- P-02: Tính nhất quán trạng thái
- P-03: Tính toàn vẹn log
- P-04: Tính hợp lệ chỉ định tự động
- P-05: Tính nguyên tử giao dịch
- P-06: Tính bảo mật mật khẩu
- P-07: Tính hợp lệ ngày khám
- P-08: Tính nhất quán đơn thuốc

## Troubleshooting

### Lỗi Connection String
```
Error: Cannot connect to database
```
**Giải pháp**: Kiểm tra connection string trong App.config, đảm bảo SQL Server đang chạy.

### Lỗi Stored Procedure Not Found
```
Error: Could not find stored procedure 'sp_XXX'
```
**Giải pháp**: Chạy lại script `02_create_procedures.sql`.

### Lỗi Permission Denied
```
Error: The user does not have permission to perform this action
```
**Giải pháp**: Cấp quyền EXECUTE cho user trên các stored procedures.

## Tài Liệu Tham Khảo

- [Requirements Document](../.kiro/specs/he-thong-quan-ly-phong-kham-yte/requirements.md)
- [Design Document](../.kiro/specs/he-thong-quan-ly-phong-kham-yte/design.md)
- [Tasks Document](../.kiro/specs/he-thong-quan-ly-phong-kham-yte/tasks.md)
- [Database Scripts](../Database/)

## Liên Hệ

Nếu có vấn đề hoặc câu hỏi, vui lòng liên hệ team phát triển.

---

**Version**: 1.0  
**Last Updated**: 2026-04-27  
**License**: Proprietary - Phòng Khám Y Tế Hưng Hà
