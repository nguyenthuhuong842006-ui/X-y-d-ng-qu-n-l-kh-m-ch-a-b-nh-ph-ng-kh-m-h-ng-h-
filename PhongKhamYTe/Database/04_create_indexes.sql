-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Database Indexes Creation Script
-- Version: 1.0
-- Date: 2025
-- Purpose: Create performance indexes for fast data retrieval
-- Requirements: 12.1, 12.2
-- =============================================

USE PhongKhamYTe;
GO

PRINT N'Bắt đầu tạo indexes...';
GO

-- =============================================
-- Index 1: IX_BenhNhan_CCCD (UNIQUE)
-- Purpose: Fast patient lookup by CCCD (Citizen ID)
-- Usage: Search patient by CCCD in reception form
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_BenhNhan_CCCD' AND object_id = OBJECT_ID('BenhNhan'))
BEGIN
    CREATE UNIQUE INDEX IX_BenhNhan_CCCD 
    ON BenhNhan(CCCD);
    PRINT N'✅ Đã tạo index IX_BenhNhan_CCCD';
END
ELSE
BEGIN
    PRINT N'⚠️ Index IX_BenhNhan_CCCD đã tồn tại';
END
GO

-- =============================================
-- Index 2: IX_BenhNhan_SoDT
-- Purpose: Fast patient lookup by phone number
-- Usage: Search patient by phone in reception form
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_BenhNhan_SoDT' AND object_id = OBJECT_ID('BenhNhan'))
BEGIN
    CREATE INDEX IX_BenhNhan_SoDT 
    ON BenhNhan(SoDienThoai);
    PRINT N'✅ Đã tạo index IX_BenhNhan_SoDT';
END
ELSE
BEGIN
    PRINT N'⚠️ Index IX_BenhNhan_SoDT đã tồn tại';
END
GO

-- =============================================
-- Index 3: IX_LichKham_MaBS_NgayKham
-- Purpose: Find appointments by doctor and date
-- Usage: Display doctor's appointment list by date
-- Note: Composite index with MaBS first for optimal filtering
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_LichKham_MaBS_NgayKham' AND object_id = OBJECT_ID('LichKham'))
BEGIN
    CREATE INDEX IX_LichKham_MaBS_NgayKham 
    ON LichKham(MaBS, NgayKham);
    PRINT N'✅ Đã tạo index IX_LichKham_MaBS_NgayKham';
END
ELSE
BEGIN
    PRINT N'⚠️ Index IX_LichKham_MaBS_NgayKham đã tồn tại';
END
GO

-- =============================================
-- Index 4: IX_DotKham_MaBN_NgayTao
-- Purpose: Find patient visit sessions
-- Usage: Display patient medical history (most recent first)
-- Note: NgayTao DESC for sorting by most recent
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_DotKham_MaBN_NgayTao' AND object_id = OBJECT_ID('DotKham'))
BEGIN
    CREATE INDEX IX_DotKham_MaBN_NgayTao 
    ON DotKham(MaBN, NgayTao DESC);
    PRINT N'✅ Đã tạo index IX_DotKham_MaBN_NgayTao';
END
ELSE
BEGIN
    PRINT N'⚠️ Index IX_DotKham_MaBN_NgayTao đã tồn tại';
END
GO

-- =============================================
-- Index 5: IX_LichSuTrangThai_MaLich
-- Purpose: Status change history lookup
-- Usage: Display status change log for appointments
-- Note: ThoiGian DESC for sorting by most recent changes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_LichSuTrangThai_MaLich' AND object_id = OBJECT_ID('LichSuTrangThai'))
BEGIN
    CREATE INDEX IX_LichSuTrangThai_MaLich 
    ON LichSuTrangThai(MaLich, ThoiGian DESC);
    PRINT N'✅ Đã tạo index IX_LichSuTrangThai_MaLich';
END
ELSE
BEGIN
    PRINT N'⚠️ Index IX_LichSuTrangThai_MaLich đã tồn tại';
END
GO

-- =============================================
-- Index 6: IX_Thuoc_TenThuoc
-- Purpose: Medication search by name
-- Usage: Real-time medication search in prescription form
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Thuoc_TenThuoc' AND object_id = OBJECT_ID('Thuoc'))
BEGIN
    CREATE INDEX IX_Thuoc_TenThuoc 
    ON Thuoc(TenThuoc);
    PRINT N'✅ Đã tạo index IX_Thuoc_TenThuoc';
END
ELSE
BEGIN
    PRINT N'⚠️ Index IX_Thuoc_TenThuoc đã tồn tại';
END
GO

PRINT N'';
PRINT N'=============================================';
PRINT N'✅ Hoàn tất tạo indexes cho hệ thống';
PRINT N'Tổng số indexes: 6';
PRINT N'  - IX_BenhNhan_CCCD (UNIQUE)';
PRINT N'  - IX_BenhNhan_SoDT';
PRINT N'  - IX_LichKham_MaBS_NgayKham';
PRINT N'  - IX_DotKham_MaBN_NgayTao';
PRINT N'  - IX_LichSuTrangThai_MaLich';
PRINT N'  - IX_Thuoc_TenThuoc';
PRINT N'=============================================';
GO
