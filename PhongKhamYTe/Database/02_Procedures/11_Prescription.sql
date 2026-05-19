-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Module: Prescription
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_GetAllThuoc', 'P') IS NOT NULL DROP PROCEDURE sp_GetAllThuoc;
IF OBJECT_ID('sp_LuuDonThuoc', 'P') IS NOT NULL DROP PROCEDURE sp_LuuDonThuoc;
IF OBJECT_ID('sp_GetDonThuoc', 'P') IS NOT NULL DROP PROCEDURE sp_GetDonThuoc;
GO

-- =============================================
-- Stored Procedure: sp_GetAllThuoc
-- Description: Get all medicines with optional filters
-- Parameters:
--   @TenThuoc: Medicine name filter (NULL = all)
--   @NhaSanXuat: Manufacturer filter (NULL = all)
-- Returns:
--   List of medicines matching the filters
-- Requirements: 6.6, 20.5
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetAllThuoc
    @TenThuoc NVARCHAR(100) = NULL,
    @NhaSanXuat NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        MaThuoc,
        TenThuoc,
        DonVi,
        NhaSanXuat
    FROM Thuoc
    WHERE (@TenThuoc IS NULL OR TenThuoc LIKE '%' + @TenThuoc + '%')
      AND (@NhaSanXuat IS NULL OR NhaSanXuat LIKE '%' + @NhaSanXuat + '%')
    ORDER BY TenThuoc;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetAllThuoc';
GO

-- =============================================
-- Stored Procedure: sp_LuuDonThuoc
-- Description: Save prescription with medicine details
-- Parameters:
--   @MaPK: Examination record ID
--   @DanhSachThuoc: JSON array of medicines
-- Returns:
--   KetQua: 1 (success), 0 (error)
--   MaDon: Prescription ID if success
-- Requirements: 6.6, 7.9, 20.5
-- Note: @DanhSachThuoc format: [{"MaThuoc":1,"SoLuong":10,"LieuDung":"2 viên/ngày"}]
-- =============================================
CREATE OR ALTER PROCEDURE sp_LuuDonThuoc
    @MaPK INT,
    @DanhSachThuoc NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        DECLARE @MaDon INT;
        DECLARE @Json NVARCHAR(MAX) = @DanhSachThuoc;
        
        -- Insert into DonThuoc
        INSERT INTO DonThuoc (MaPK, NgayKe)
        VALUES (@MaPK, GETDATE());
        
        SET @MaDon = SCOPE_IDENTITY();
        
        -- Parse JSON and insert into ChiTietDonThuoc
        INSERT INTO ChiTietDonThuoc (MaDon, MaThuoc, SoLuong, LieuDung)
        SELECT 
            @MaDon,
            JSON_VALUE(value, '$.MaThuoc'),
            JSON_VALUE(value, '$.SoLuong'),
            JSON_VALUE(value, '$.LieuDung')
        FROM OPENJSON(@Json) AS items;
        
        SELECT 
            1 AS KetQua,
            N'Lưu đơn thuốc thành công' AS ThongBao,
            @MaDon AS MaDon;
    END TRY
    BEGIN CATCH
        SELECT 
            0 AS KetQua,
            ERROR_MESSAGE() AS ThongBao,
            NULL AS MaDon;
    END CATCH
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_LuuDonThuoc';
GO

-- =============================================
-- Stored Procedure: sp_GetDonThuoc
-- Description: Get prescription data for printing
-- Parameters:
--   @MaDon: Prescription ID
-- Returns:
--   Prescription header and details
-- Requirements: 7.9, 20.5
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetDonThuoc
    @MaDon INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Prescription header
    SELECT 
        dt.MaDon,
        dt.NgayKe,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        bn.DiaChi,
        bs.TenBS,
        bs.MaBS,
        ck.TenCK,
        pk.ChanDoan,
        pk.LoiDan,
        dk.MaDot
    FROM DonThuoc dt
    INNER JOIN PhieuKham pk ON dt.MaPK = pk.MaPK
    INNER JOIN LichKham lk ON pk.MaLich = lk.MaLich
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE dt.MaDon = @MaDon;
    
    -- Prescription details
    SELECT 
        ct.MaCTDT,
        ct.SoLuong,
        ct.LieuDung,
        t.TenThuoc,
        t.DonVi,
        t.NhaSanXuat
    FROM ChiTietDonThuoc ct
    INNER JOIN Thuoc t ON ct.MaThuoc = t.MaThuoc
    WHERE ct.MaDon = @MaDon
    ORDER BY ct.MaCTDT;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetDonThuoc';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - PRESCRIPTION MODULE';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 3 stored procedures:';
PRINT N'   • sp_GetAllThuoc - Lấy danh sách thuốc (với filter)';
PRINT N'   • sp_LuuDonThuoc - Lưu đơn thuốc (JSON format)';
PRINT N'   • sp_GetDonThuoc - Lấy thông tin đơn thuốc để in';
PRINT N'';
GO

-- =============================================
-- Stored Procedure: sp_GetDanhSachNhaSanXuat
-- Description: Get list of all medicine manufacturers
-- Parameters: None
-- Returns:
--   List of manufacturers
-- Requirements: 8.3
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetDanhSachNhaSanXuat
AS BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT NhaSanXuat FROM Thuoc
    WHERE NhaSanXuat IS NOT NULL AND NhaSanXuat != ''
    ORDER BY NhaSanXuat;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetDanhSachNhaSanXuat';
GO

-- =============================================
-- Stored Procedure: sp_ThemThuoc
-- Description: Add new medicine
-- Parameters:
--   @TenThuoc: Medicine name
--   @DonVi: Unit
--   @NhaSanXuat: Manufacturer (optional)
--   @MoTa: Description (optional)
-- Returns:
--   KetQua: 1 (success), -1 (name already exists)
--   MaThuoc: New medicine ID if success
-- Requirements: 8.1, 8.2
-- =============================================
CREATE OR ALTER PROCEDURE sp_ThemThuoc
    @TenThuoc    NVARCHAR(100),
    @DonVi       NVARCHAR(20),
    @NhaSanXuat  NVARCHAR(100) = NULL,
    @MoTa        NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if medicine name already exists (Requirement 8.2, BR-38)
    IF EXISTS (SELECT 1 FROM Thuoc WHERE TenThuoc = @TenThuoc)
    BEGIN
        SELECT -1 AS KetQua, N'Tên thuốc đã tồn tại trong hệ thống.' AS ThongBao;
        RETURN;
    END

    INSERT INTO Thuoc (TenThuoc, DonVi, NhaSanXuat, MoTa)
    VALUES (@TenThuoc, @DonVi, @NhaSanXuat, @MoTa);

    SELECT 1 AS KetQua, N'Thêm thuốc thành công.' AS ThongBao, SCOPE_IDENTITY() AS MaThuoc;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_ThemThuoc';
GO

-- =============================================
-- Stored Procedure: sp_SuaThuoc
-- Description: Update medicine information
-- Parameters:
--   @MaThuoc: Medicine ID
--   @TenThuoc: New medicine name (must be unique, except itself)
--   @DonVi: New unit
--   @NhaSanXuat: New manufacturer (optional)
--   @MoTa: New description (optional)
-- Returns:
--   KetQua: 1 (success), -1 (not found or name duplicate)
--   ThongBao: Result message
-- Requirements: 8.4
-- =============================================
CREATE OR ALTER PROCEDURE sp_SuaThuoc
    @MaThuoc     INT,
    @TenThuoc    NVARCHAR(100),
    @DonVi       NVARCHAR(20),
    @NhaSanXuat  NVARCHAR(100) = NULL,
    @MoTa        NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if medicine exists
    IF NOT EXISTS (SELECT 1 FROM Thuoc WHERE MaThuoc = @MaThuoc)
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy thuốc.' AS ThongBao;
        RETURN;
    END

    -- Check if medicine name is duplicate with another medicine (BR-38)
    IF EXISTS (SELECT 1 FROM Thuoc WHERE TenThuoc = @TenThuoc AND MaThuoc != @MaThuoc)
    BEGIN
        SELECT -1 AS KetQua, N'Tên thuốc đã tồn tại.' AS ThongBao;
        RETURN;
    END

    UPDATE Thuoc
    SET TenThuoc   = @TenThuoc,
        DonVi      = @DonVi,
        NhaSanXuat = @NhaSanXuat,
        MoTa       = @MoTa
    WHERE MaThuoc = @MaThuoc;

    SELECT 1 AS KetQua, N'Cập nhật thuốc thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_SuaThuoc';
GO

-- =============================================
-- Stored Procedure: sp_XoaThuoc
-- Description: Delete medicine (check if used in prescriptions first)
-- Parameters:
--   @MaThuoc: Medicine ID
-- Returns:
--   KetQua: 1 (delete success), -1 (not found), -2 (already used in prescriptions)
--   ThongBao: Result message
-- Requirements: 8.6, 8.7, 8.8
-- =============================================
CREATE OR ALTER PROCEDURE sp_XoaThuoc
    @MaThuoc INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if medicine exists
    IF NOT EXISTS (SELECT 1 FROM Thuoc WHERE MaThuoc = @MaThuoc)
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy thuốc.' AS ThongBao;
        RETURN;
    END

    -- Check if medicine has been used in prescriptions (Requirement 8.6, BR-39)
    IF EXISTS (SELECT 1 FROM ChiTietDonThuoc WHERE MaThuoc = @MaThuoc)
    BEGIN
        SELECT -2 AS KetQua,
               N'Không thể xóa thuốc này vì đã được sử dụng trong đơn thuốc. Hãy cập nhật thông tin thay vì xóa.' AS ThongBao;
        RETURN;
    END

    -- Medicine not used → delete permanently (Requirement 8.8)
    DELETE FROM Thuoc WHERE MaThuoc = @MaThuoc;

    SELECT 1 AS KetQua, N'Xóa thuốc thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_XoaThuoc';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - PRESCRIPTION MODULE (UPDATED)';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 7 stored procedures:';
PRINT N'   • sp_GetAllThuoc - Lấy danh sách thuốc (với filter)';
PRINT N'   • sp_LuuDonThuoc - Lưu đơn thuốc (JSON format)';
PRINT N'   • sp_GetDonThuoc - Lấy thông tin đơn thuốc để in';
PRINT N'   • sp_GetDanhSachNhaSanXuat - Lấy danh sách nhà sản xuất';
PRINT N'   • sp_ThemThuoc - Thêm thuốc mới';
PRINT N'   • sp_SuaThuoc - Cập nhật thông tin thuốc';
PRINT N'   • sp_XoaThuoc - Xóa thuốc (kiểm tra sử dụng trước)';
PRINT N'';
GO
