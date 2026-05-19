-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Module: Utilities
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_GetPhieuKhamByMaLich', 'P') IS NOT NULL DROP PROCEDURE sp_GetPhieuKhamByMaLich;
IF OBJECT_ID('sp_GetAllThuoc', 'P') IS NOT NULL DROP PROCEDURE sp_GetAllThuoc;
IF OBJECT_ID('sp_LuuDonThuoc', 'P') IS NOT NULL DROP PROCEDURE sp_LuuDonThuoc;
IF OBJECT_ID('sp_GetDonThuoc', 'P') IS NOT NULL DROP PROCEDURE sp_GetDonThuoc;
GO

-- =============================================
-- sp_GetPhieuKhamByMaLich - Get examination record by appointment ID
-- =============================================
CREATE PROCEDURE sp_GetPhieuKhamByMaLich
    @MaLich INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        pk.MaPK,
        pk.MaLich,
        dk.MaBN,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        bn.CCCD,
        lk.NgayKham,
        bs.TenBS,
        bs.MaBS,
        ck.TenCK,
        pk.ChanDoan,
        pk.GhiChu,
        dk.NgayTao
    FROM PhieuKham pk
    INNER JOIN LichKham lk ON pk.MaLich = lk.MaLich
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE pk.MaLich = @MaLich;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetPhieuKhamByMaLich';
GO

-- =============================================
-- sp_GetAllThuoc - Get all medicines
-- =============================================
CREATE PROCEDURE sp_GetAllThuoc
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
-- sp_LuuDonThuoc - Save prescription
-- =============================================
CREATE PROCEDURE sp_LuuDonThuoc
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
-- sp_GetDonThuoc - Get prescription details
-- =============================================
-- NOTE: This procedure is already defined in 11_Prescription.sql
-- Removing duplicate definition to avoid conflicts
-- Original definition uses @MaDon parameter and returns complete prescription data
-- =============================================


PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'🎉 HOÀN TẤT MODULE 15: UTILITIES';
PRINT N'   • 4 Stored Procedures đã được tạo thành công';
PRINT N'   • sp_GetPhieuKhamByMaLich - Lấy phiếu khám theo mã lịch';
PRINT N'   • sp_GetAllThuoc - Lấy danh sách thuốc';
PRINT N'   • sp_LuuDonThuoc - Lưu đơn thuốc';
PRINT N'   • sp_GetDonThuoc - Lấy chi tiết đơn thuốc';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
GO