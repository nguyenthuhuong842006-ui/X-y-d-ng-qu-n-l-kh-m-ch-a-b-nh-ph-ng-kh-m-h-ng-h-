-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Module: Patient Management
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_TimBenhNhan', 'P') IS NOT NULL DROP PROCEDURE sp_TimBenhNhan;
IF OBJECT_ID('sp_ThemBenhNhan', 'P') IS NOT NULL DROP PROCEDURE sp_ThemBenhNhan;
IF OBJECT_ID('sp_CapNhatBenhNhan', 'P') IS NOT NULL DROP PROCEDURE sp_CapNhatBenhNhan;
IF OBJECT_ID('sp_GetAllBenhNhan', 'P') IS NOT NULL DROP PROCEDURE sp_GetAllBenhNhan;
IF OBJECT_ID('sp_XoaMem_BenhNhan', 'P') IS NOT NULL DROP PROCEDURE sp_XoaMem_BenhNhan;
IF OBJECT_ID('sp_KhoiPhuc_BenhNhan', 'P') IS NOT NULL DROP PROCEDURE sp_KhoiPhuc_BenhNhan;
IF OBJECT_ID('sp_KiemTraQuyenSuaBN', 'P') IS NOT NULL DROP PROCEDURE sp_KiemTraQuyenSuaBN;
IF OBJECT_ID('sp_GetLichSuKham_BenhNhan', 'P') IS NOT NULL DROP PROCEDURE sp_GetLichSuKham_BenhNhan;
GO

-- =============================================
-- Stored Procedure: sp_TimBenhNhan
-- Description: Search patient by CCCD or phone number, return only active records
-- Parameters:
--   @TimKiem: CCCD or phone number to search
-- Returns:
--   Patient information if found
-- Requirements: 2.1, 2.2
-- =============================================
CREATE OR ALTER PROCEDURE sp_TimBenhNhan
    @TimKiem NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Search by CCCD or phone number, only return active records
    SELECT 
        MaBN,
        TenBN,
        CCCD,
        NgaySinh,
        GioiTinh,
        SoDienThoai,
        DiaChi,
        TrangThai,
        NgayTao
    FROM BenhNhan
    WHERE (CCCD = @TimKiem OR SoDienThoai = @TimKiem)
      AND TrangThai = N'Hoạt động';
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_TimBenhNhan';
GO

-- =============================================
-- Stored Procedure: sp_ThemBenhNhan
-- Description: Add new patient with CCCD validation (12 digits, unique)
-- Parameters:
--   @TenBN: Patient name
--   @CCCD: Citizen ID (must be 12 digits)
--   @NgaySinh: Date of birth (cannot be in future)
--   @GioiTinh: Gender
--   @SoDienThoai: Phone number
--   @DiaChi: Address
-- Returns:
--   KetQua: 1 (success), -1 (CCCD exists), -2 (invalid CCCD), -3 (future birth date)
--   MaBN: New patient ID if success
-- Requirements: 2.3, 2.4, 2.5
-- =============================================
CREATE OR ALTER PROCEDURE sp_ThemBenhNhan
    @TenBN NVARCHAR(100),
    @CCCD VARCHAR(12),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(5),
    @SoDienThoai VARCHAR(15),
    @DiaChi NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Validate CCCD length (must be exactly 12 digits)
    IF LEN(@CCCD) != 12
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'CCCD phải đúng 12 chữ số' AS ThongBao,
            NULL AS MaBN;
        RETURN;
    END
    
    -- Check if CCCD already exists
    IF EXISTS (SELECT 1 FROM BenhNhan WHERE CCCD = @CCCD)
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'CCCD đã tồn tại trong hệ thống' AS ThongBao,
            NULL AS MaBN;
        RETURN;
    END
    
    -- Check if birth date is in the future
    IF @NgaySinh > CAST(GETDATE() AS DATE)
    BEGIN
        SELECT 
            -3 AS KetQua,
            N'Ngày sinh không thể trong tương lai' AS ThongBao,
            NULL AS MaBN;
        RETURN;
    END
    
    -- Insert new patient
    INSERT INTO BenhNhan (TenBN, CCCD, NgaySinh, GioiTinh, SoDienThoai, DiaChi)
    VALUES (@TenBN, @CCCD, @NgaySinh, @GioiTinh, @SoDienThoai, @DiaChi);
    
    DECLARE @MaBN INT = SCOPE_IDENTITY();
    
    SELECT 
        1 AS KetQua,
        N'Thêm bệnh nhân thành công' AS ThongBao,
        @MaBN AS MaBN;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_ThemBenhNhan';
GO

-- =============================================
-- Stored Procedure: sp_CapNhatBenhNhan
-- Description: Update patient information (CCCD cannot be changed)
-- Parameters:
--   @MaBN: Patient ID
--   @TenBN: Patient name
--   @NgaySinh: Date of birth
--   @GioiTinh: Gender
--   @SoDienThoai: Phone number
--   @DiaChi: Address
-- Returns:
--   KetQua: 1 (success), -1 (patient not found), -3 (future birth date)
-- Requirements: 2.6
-- Note: CCCD cannot be updated per requirements
-- =============================================
CREATE OR ALTER PROCEDURE sp_CapNhatBenhNhan
    @MaBN INT,
    @TenBN NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(5),
    @SoDienThoai VARCHAR(15),
    @DiaChi NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if patient exists
    IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE MaBN = @MaBN)
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Bệnh nhân không tồn tại' AS ThongBao;
        RETURN;
    END
    
    -- Check if birth date is in the future
    IF @NgaySinh > CAST(GETDATE() AS DATE)
    BEGIN
        SELECT 
            -3 AS KetQua,
            N'Ngày sinh không thể trong tương lai' AS ThongBao;
        RETURN;
    END
    
    -- Update patient information (CCCD is not updated)
    UPDATE BenhNhan
    SET TenBN = @TenBN,
        NgaySinh = @NgaySinh,
        GioiTinh = @GioiTinh,
        SoDienThoai = @SoDienThoai,
        DiaChi = @DiaChi
    WHERE MaBN = @MaBN;
    
    SELECT 
        1 AS KetQua,
        N'Cập nhật thông tin bệnh nhân thành công' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_CapNhatBenhNhan';
GO

-- =============================================
-- Stored Procedure: sp_GetAllBenhNhan
-- Description: Get all patients with optional filters (gender, status, birth date range)
-- Parameters:
--   @GioiTinh: Gender filter (NULL = all)
--   @TrangThai: Status filter (NULL = all)
--   @NgaySinhTu: Birth date from (NULL = no filter)
--   @NgaySinhDen: Birth date to (NULL = no filter)
-- Returns:
--   List of patients matching the filters
-- Requirements: 2.11
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetAllBenhNhan
    @GioiTinh NVARCHAR(5) = NULL,
    @TrangThai NVARCHAR(20) = NULL,
    @NgaySinhTu DATE = NULL,
    @NgaySinhDen DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        MaBN,
        TenBN,
        CCCD,
        NgaySinh,
        GioiTinh,
        SoDienThoai,
        DiaChi,
        TrangThai,
        NgayTao
    FROM BenhNhan
    WHERE (@GioiTinh IS NULL OR GioiTinh = @GioiTinh)
      AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
      AND (@NgaySinhTu IS NULL OR NgaySinh >= @NgaySinhTu)
      AND (@NgaySinhDen IS NULL OR NgaySinh <= @NgaySinhDen)
    ORDER BY NgayTao DESC;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetAllBenhNhan';
GO

-- =============================================
-- Stored Procedure: sp_XoaMem_BenhNhan
-- Description: Soft delete patient (mark as inactive) - only for Quản lý
-- Parameters:
--   @MaBN: Patient ID
-- Returns:
--   KetQua: 1 (success), -1 (patient not found)
-- Requirements: 2.10
-- =============================================
CREATE OR ALTER PROCEDURE sp_XoaMem_BenhNhan
    @MaBN INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if patient exists
    IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE MaBN = @MaBN)
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Bệnh nhân không tồn tại' AS ThongBao;
        RETURN;
    END
    
    -- Soft delete patient (mark as inactive)
    UPDATE BenhNhan
    SET TrangThai = N'Ngừng hoạt động'
    WHERE MaBN = @MaBN;
    
    SELECT 
        1 AS KetQua,
        N'Đã xóa mềm bệnh nhân thành công' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_XoaMem_BenhNhan';
GO

-- =============================================
-- Stored Procedure: sp_KhoiPhuc_BenhNhan
-- Description: Restore soft-deleted patient
-- Parameters:
--   @MaBN: Patient ID
-- Returns:
--   KetQua: 1 (success), -1 (patient not found)
-- Requirements: 2.10
-- =============================================
CREATE OR ALTER PROCEDURE sp_KhoiPhuc_BenhNhan
    @MaBN INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if patient exists
    IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE MaBN = @MaBN)
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Bệnh nhân không tồn tại' AS ThongBao;
        RETURN;
    END
    
    -- Restore patient (mark as active)
    UPDATE BenhNhan
    SET TrangThai = N'Hoạt động'
    WHERE MaBN = @MaBN;
    
    SELECT 
        1 AS KetQua,
        N'Đã khôi phục bệnh nhân thành công' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_KhoiPhuc_BenhNhan';
GO

-- =============================================
-- Stored Procedure: sp_KiemTraQuyenSuaBN
-- Description: Check edit permission for patient - 60 minutes for Lễ tân, unlimited for Quản lý
-- Parameters:
--   @MaBN: Patient ID
--   @VaiTro: User role (LeTan or QuanLy)
-- Returns:
--   KetQua: 1 (can edit), -1 (patient not found), -2 (time limit exceeded)
--   PhutConLai: Minutes remaining for Lễ tân (NULL if expired or Quản lý)
-- Requirements: 2.7, 2.8
-- =============================================
CREATE OR ALTER PROCEDURE sp_KiemTraQuyenSuaBN
    @MaBN INT,
    @VaiTro NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @NgayTao DATETIME;
    
    -- Check if patient exists
    SELECT @NgayTao = NgayTao
    FROM BenhNhan
    WHERE MaBN = @MaBN;
    
    IF @NgayTao IS NULL
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Bệnh nhân không tồn tại' AS ThongBao,
            NULL AS PhutConLai;
        RETURN;
    END
    
    -- Quản lý has unlimited edit permission
    IF @VaiTro = N'QuanLy'
    BEGIN
        SELECT 
            1 AS KetQua,
            N'Quản lý có quyền sửa không giới hạn' AS ThongBao,
            NULL AS PhutConLai;
        RETURN;
    END
    
    -- Lễ tân has 60 minutes edit permission
    IF @VaiTro = N'LeTan'
    BEGIN
        DECLARE @PhutDaTao INT = DATEDIFF(MINUTE, @NgayTao, GETDATE());
        DECLARE @PhutConLai INT = 60 - @PhutDaTao;
        
        IF @PhutDaTao <= 60
        BEGIN
            SELECT 
                1 AS KetQua,
                N'Lễ tân có quyền sửa trong vòng 60 phút' AS ThongBao,
                @PhutConLai AS PhutConLai;
        END
        ELSE
        BEGIN
            SELECT 
                -2 AS KetQua,
                N'Đã hết thời gian sửa (60 phút)' AS ThongBao,
                0 AS PhutConLai;
        END
        RETURN;
    END
    
    -- Other roles have no edit permission
    SELECT 
        -3 AS KetQua,
        N'Vai trò không có quyền sửa bệnh nhân' AS ThongBao,
        NULL AS PhutConLai;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_KiemTraQuyenSuaBN';
GO

-- =============================================
-- Stored Procedure: sp_GetLichSuKham_BenhNhan
-- Description: Get patient medical history (only completed visits, newest first)
-- Parameters:
--   @MaBN: Patient ID
-- Returns:
--   List of completed medical visits with details
-- Requirements: 2.9
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetLichSuKham_BenhNhan
    @MaBN INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get completed medical visits for the patient
    SELECT 
        dk.MaDot,
        dk.LoaiDot,
        dk.NgayTao,
        lk.MaLich,
        lk.NgayKham,
        lk.LoaiLich,
        bs.TenBS,
        bs.MaBS,
        ck.TenCK,
        pk.TrieuChung,
        pk.ChanDoan,
        pk.GhiChu,
        pk.KetLuan,
        pk.LoiDan
    FROM DotKham dk
    INNER JOIN LichKham lk ON dk.MaDot = lk.MaDot
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN PhieuKham pk ON lk.MaLich = pk.MaLich
    WHERE dk.MaBN = @MaBN
      AND dk.TrangThai = N'Hoàn tất'
    ORDER BY dk.NgayTao DESC, lk.NgayKham DESC;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetLichSuKham_BenhNhan';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - PATIENT MANAGEMENT MODULE';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 8 stored procedures:';
PRINT N'   • sp_TimBenhNhan - Tìm bệnh nhân theo CCCD hoặc SĐT';
PRINT N'   • sp_ThemBenhNhan - Thêm bệnh nhân mới với validation CCCD';
PRINT N'   • sp_CapNhatBenhNhan - Cập nhật thông tin bệnh nhân (không cho sửa CCCD)';
PRINT N'   • sp_GetAllBenhNhan - Lấy danh sách bệnh nhân với filter';
PRINT N'   • sp_XoaMem_BenhNhan - Xóa mềm bệnh nhân (chỉ Quản lý)';
PRINT N'   • sp_KhoiPhuc_BenhNhan - Khôi phục bệnh nhân đã xóa mềm';
PRINT N'   • sp_KiemTraQuyenSuaBN - Kiểm tra quyền sửa (60 phút cho Lễ tân)';
PRINT N'   • sp_GetLichSuKham_BenhNhan - Lấy tiểu sử khám bệnh (chỉ đợt hoàn tất)';
PRINT N'';
GO
