-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Stored Procedures - Navigation Support
-- Version: 1.0
-- Date: 2025
-- Description: Procedures to support navigation from frmTrangChu to other forms
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_GetBenhNhanByID', 'P') IS NOT NULL DROP PROCEDURE sp_GetBenhNhanByID;
IF OBJECT_ID('sp_GetLichKhamByID', 'P') IS NOT NULL DROP PROCEDURE sp_GetLichKhamByID;
GO

-- =============================================
-- Stored Procedure: sp_GetBenhNhanByID
-- Description: Get patient information by patient ID
-- Parameters:
--   @MaBN: Patient ID
-- Returns: Patient information
-- =============================================
CREATE PROCEDURE sp_GetBenhNhanByID
    @MaBN INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        MaBN,
        TenBN,
        NgaySinh,
        GioiTinh,
        SoDienThoai,
        CCCD,
        DiaChi
    FROM BenhNhan
    WHERE MaBN = @MaBN;
END
GO

-- =============================================
-- Stored Procedure: sp_GetLichKhamByID
-- Description: Get appointment information by appointment ID
-- Parameters:
--   @MaLich: Appointment ID
-- Returns: Appointment details including patient and doctor info
-- =============================================
CREATE PROCEDURE sp_GetLichKhamByID
    @MaLich INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        lk.MaLich,
        lk.MaDot,
        lk.MaBS,
        lk.NgayKham,
        lk.LoaiLich,
        lk.TrangThai,
        dk.MaBN,
        dk.LoaiDot,
        dk.TrangThai AS TrangThaiDot,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        bn.CCCD,
        bn.DiaChi,
        bs.TenBS,
        ck.TenCK,
        pk.SoPhong
    FROM LichKham lk
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    LEFT JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN PhongKham pk ON bs.MaPhong = pk.MaPhong
    WHERE lk.MaLich = @MaLich;
END
GO

PRINT 'Navigation support procedures created successfully!';
GO
