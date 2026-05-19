-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Module: Printing
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_InPhieuHen', 'P') IS NOT NULL DROP PROCEDURE sp_InPhieuHen;
IF OBJECT_ID('sp_InPhieuDotKham', 'P') IS NOT NULL DROP PROCEDURE sp_InPhieuDotKham;
IF OBJECT_ID('sp_InPhieuChuyenPhong', 'P') IS NOT NULL DROP PROCEDURE sp_InPhieuChuyenPhong;
IF OBJECT_ID('sp_InPhieuKetQuaCK', 'P') IS NOT NULL DROP PROCEDURE sp_InPhieuKetQuaCK;
IF OBJECT_ID('sp_GetPhieuTongHop', 'P') IS NOT NULL DROP PROCEDURE sp_GetPhieuTongHop;
IF OBJECT_ID('sp_GetPhieuKhamByMaPK', 'P') IS NOT NULL DROP PROCEDURE sp_GetPhieuKhamByMaPK;
GO

-- =============================================
-- Stored Procedure: sp_InPhieuHen
-- Description: Get data for printing initial appointment slip
-- Parameters:
--   @MaDot: Visit ID
-- Returns:
--   Patient info, doctor info, appointment date
-- Requirements: 3.6, 20.1
-- =============================================
CREATE OR ALTER PROCEDURE sp_InPhieuHen
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        dk.MaDot,
        dk.LoaiDot,
        dk.NgayTao,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        bn.DiaChi,
        lk.MaLich,
        lk.NgayKham,
        lk.LoaiLich,
        bs.TenBS,
        bs.MaBS,
        bs.SoPhong,
        ck.TenCK,
        lt.TenLT
    FROM DotKham dk
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN LeTan lt ON dk.MaLT = lt.MaLT
    INNER JOIN LichKham lk ON dk.MaDot = lk.MaDot
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE dk.MaDot = @MaDot
    ORDER BY lk.NgayKham, ck.TenCK;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_InPhieuHen';
GO

-- =============================================
-- Stored Procedure: sp_InPhieuDotKham
-- Description: Get data for printing full visit slip (after specialist assignments)
-- Parameters:
--   @MaDot: Visit ID
-- Returns:
--   Patient info, all specialist appointments in the visit
-- Requirements: 20.2
-- =============================================
CREATE OR ALTER PROCEDURE sp_InPhieuDotKham
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Patient and visit info
    SELECT 
        dk.MaDot,
        dk.LoaiDot,
        dk.TrangThai AS TrangThaiDot,
        dk.NgayTao,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        bn.CCCD
    FROM DotKham dk
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    WHERE dk.MaDot = @MaDot;
    
    -- All appointments in the visit
    SELECT 
        lk.MaLich,
        lk.NgayKham,
        lk.LoaiLich,
        lk.TrangThai,
        bs.TenBS,
        bs.MaBS,
        bs.SoPhong,
        bs.LoaiBacSi,
        ck.TenCK
    FROM LichKham lk
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE lk.MaDot = @MaDot
      AND lk.TrangThai NOT IN (N'Hủy', N'Dời lịch')
    ORDER BY 
        CASE WHEN bs.LoaiBacSi = 'ChuanDoan' THEN 0 ELSE 1 END,
        lk.NgayKham,
        ck.TenCK;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_InPhieuDotKham';
GO

-- =============================================
-- Stored Procedure: sp_InPhieuChuyenPhong
-- Description: Get data for printing room transfer slip
-- Parameters:
--   @MaLichMoi: New appointment ID after transfer
-- Returns:
--   Patient info, old and new doctor info, reason and new date
-- Requirements: 17.6, 20.3
-- =============================================
CREATE OR ALTER PROCEDURE sp_InPhieuChuyenPhong
    @MaLichMoi INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        dk.MaDot,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        lk.MaLich AS MaLichMoi,
        lk.NgayKham AS NgayKhamMoi,
        bs.TenBS AS BacSiMoi,
        bs.MaBS AS MaBSMoi,
        bs.SoPhong AS SoPhongMoi,
        ck.TenCK AS ChuyenKhoaMoi,
        dk.NgayTao,
        -- Get transfer reason from AuditLog
        (SELECT TOP 1 
            SUBSTRING(GhiChu, CHARINDEX('Lý do: ', GhiChu) + 8, LEN(GhiChu))
         FROM AuditLog 
         WHERE HanhDong = N'Chuyển phòng' 
           AND GhiChu LIKE '%MaLich mới: ' + CAST(@MaLichMoi AS NVARCHAR(10)) + '%'
         ORDER BY ThoiGian DESC) AS LyDoChuyenPhong,
        -- Get transfer time from AuditLog
        (SELECT TOP 1 ThoiGian
         FROM AuditLog 
         WHERE HanhDong = N'Chuyển phòng' 
           AND GhiChu LIKE '%MaLich mới: ' + CAST(@MaLichMoi AS NVARCHAR(10)) + '%'
         ORDER BY ThoiGian DESC) AS ThoiGianChuyenPhong
    FROM LichKham lk
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE lk.MaLich = @MaLichMoi;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_InPhieuChuyenPhong';
GO

-- =============================================
-- Stored Procedure: sp_InPhieuKetQuaCK
-- Description: Get data for printing specialist examination result
-- Parameters:
--   @MaLich: Appointment ID
-- Returns:
--   Patient info, examination results
-- Requirements: 20.4
-- =============================================
CREATE OR ALTER PROCEDURE sp_InPhieuKetQuaCK
    @MaLich INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        dk.MaDot,
        dk.LoaiDot,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        bn.CCCD,
        lk.MaLich,
        lk.NgayKham,
        bs.SoPhong,
        bs.TenBS,
        bs.MaBS,
        ck.TenCK,
        pk.TrieuChung,
        pk.ChanDoan,
        pk.GhiChu,
        dk.NgayTao
    FROM LichKham lk
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN PhieuKham pk ON lk.MaLich = pk.MaLich
    WHERE lk.MaLich = @MaLich;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_InPhieuKetQuaCK';
GO

-- =============================================
-- Stored Procedure: sp_GetPhieuTongHop
-- Description: Get summary report data for printing
-- Parameters:
--   @MaDot: Visit ID
-- Returns:
--   Patient info, all specialist results, final conclusion
-- Requirements: 7.9, 20.6
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetPhieuTongHop
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Patient and visit info
    SELECT 
        dk.MaDot,
        dk.LoaiDot,
        dk.NgayTao,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        bn.CCCD,
        bn.DiaChi
    FROM DotKham dk
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    WHERE dk.MaDot = @MaDot;
    
    -- All specialist examination results
    SELECT 
        lk.MaLich,
        lk.NgayKham,
        bs.TenBS,
        bs.MaBS,
        ck.TenCK,
        pk.TrieuChung,
        pk.ChanDoan,
        pk.GhiChu
    FROM LichKham lk
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    INNER JOIN PhieuKham pk ON lk.MaLich = pk.MaLich
    WHERE lk.MaDot = @MaDot
      AND lk.LoaiLich = 'ChiDinhCK'
      AND lk.TrangThai = N'Đã khám'
    ORDER BY lk.NgayKham, ck.TenCK;
    
    -- Final conclusion from diagnostic doctor
    SELECT 
        pk.KetLuan,
        pk.LoiDan,
        bs.TenBS AS BacSiChuanDoan,
        lk.NgayKham AS NgayTongHop
    FROM LichKham lk
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN PhieuKham pk ON lk.MaLich = pk.MaLich
    WHERE lk.MaDot = @MaDot
      AND lk.LoaiLich = 'KhamChuanDoan'
      AND pk.KetLuan IS NOT NULL;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetPhieuTongHop';
GO

-- =============================================
-- Stored Procedure: sp_GetPhieuKhamByMaPK
-- Description: Get examination record by MaPK for prescription printing
-- Parameters:
--   @MaPK: Examination record ID
-- Returns:
--   Examination record details
-- Requirements: 20.5
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetPhieuKhamByMaPK
    @MaPK INT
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
        pk.TrieuChung,
        pk.ChanDoan,
        pk.GhiChu,
        pk.LoiDan,
        dk.NgayTao
    FROM PhieuKham pk
    INNER JOIN LichKham lk ON pk.MaLich = lk.MaLich
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE pk.MaPK = @MaPK;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetPhieuKhamByMaPK';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - PRINTING MODULE';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 6 stored procedures:';
PRINT N'   • sp_InPhieuHen - Lấy dữ liệu in phiếu hẹn ban đầu';
PRINT N'   • sp_InPhieuDotKham - Lấy dữ liệu in phiếu đợt khám đầy đủ';
PRINT N'   • sp_InPhieuChuyenPhong - Lấy dữ liệu in phiếu chuyển phòng';
PRINT N'   • sp_InPhieuKetQuaCK - Lấy dữ liệu in phiếu kết quả chuyên khoa';
PRINT N'   • sp_GetPhieuTongHop - Lấy dữ liệu in phiếu tổng hợp';
PRINT N'   • sp_GetPhieuKhamByMaPK - Lấy phiếu khám theo MaPK (cho đơn thuốc)';
PRINT N'';
GO
