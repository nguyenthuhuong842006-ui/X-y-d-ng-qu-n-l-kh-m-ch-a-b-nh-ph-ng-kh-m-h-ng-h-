-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Module: Reports
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_BaoCao_ThongKeLichKham', 'P') IS NOT NULL DROP PROCEDURE sp_BaoCao_ThongKeLichKham;
IF OBJECT_ID('sp_BaoCao_HieuSuatBacSi', 'P') IS NOT NULL DROP PROCEDURE sp_BaoCao_HieuSuatBacSi;
GO

-- =============================================
-- Stored Procedure: sp_BaoCao_ThongKeLichKham
-- Description: Statistical report of appointments by date range
-- Parameters:
--   @TuNgay: From date
--   @DenNgay: To date
--   @MaBS: Doctor ID filter (NULL = all doctors)
-- Returns:
--   Appointment statistics by status
-- Requirements: 9.1, 9.2, 9.3
-- =============================================
CREATE OR ALTER PROCEDURE sp_BaoCao_ThongKeLichKham
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaBS NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CAST(lk.NgayKham AS DATE) AS Ngay,
        bs.TenBS,
        bs.MaBS,
        ck.TenCK,
        COUNT(DISTINCT lk.MaLich) AS TongLich,
        SUM(CASE WHEN lk.TrangThai = N'Chờ khám' THEN 1 ELSE 0 END) AS ChoKham,
        SUM(CASE WHEN lk.TrangThai = N'Đã khám' THEN 1 ELSE 0 END) AS DaKham,
        SUM(CASE WHEN lk.TrangThai = N'Hủy' THEN 1 ELSE 0 END) AS Huy,
        SUM(CASE WHEN lk.TrangThai = N'Vắng mặt' THEN 1 ELSE 0 END) AS VangMat
    FROM LichKham lk
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE CAST(lk.NgayKham AS DATE) >= CAST(@TuNgay AS DATE)
      AND CAST(lk.NgayKham AS DATE) <= CAST(@DenNgay AS DATE)
      AND (@MaBS IS NULL OR lk.MaBS = @MaBS)
    GROUP BY CAST(lk.NgayKham AS DATE), bs.TenBS, bs.MaBS, ck.TenCK
    ORDER BY Ngay DESC, bs.TenBS;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_BaoCao_ThongKeLichKham';
GO

-- =============================================
-- Stored Procedure: sp_BaoCao_HieuSuatBacSi
-- Description: Doctor performance report by month
-- Parameters:
--   @Thang: Month
--   @Nam: Year
--   @MaBS: Doctor ID filter (NULL = all doctors)
-- Returns:
--   Doctor performance statistics
-- Requirements: 9.4
-- =============================================
CREATE OR ALTER PROCEDURE sp_BaoCao_HieuSuatBacSi
    @Thang INT,
    @Nam INT,
    @MaBS NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TuNgay DATETIME = DATEFROMPARTS(@Nam, @Thang, 1);
    DECLARE @DenNgay DATETIME = EOMONTH(@TuNgay);
    
    SELECT 
        bs.MaBS,
        bs.TenBS,
        ck.TenCK,
        COUNT(DISTINCT lk.MaLich) AS TongLich,
        SUM(CASE WHEN lk.TrangThai = N'Đã khám' THEN 1 ELSE 0 END) AS DaKham,
        SUM(CASE WHEN lk.TrangThai IN (N'Hủy', N'Vắng mặt') THEN 1 ELSE 0 END) AS HuyVang,
        CAST(
            CASE 
                WHEN COUNT(DISTINCT lk.MaLich) > 0 
                THEN (SUM(CASE WHEN lk.TrangThai = N'Đã khám' THEN 1 ELSE 0 END) * 100.0 / COUNT(DISTINCT lk.MaLich))
                ELSE 0 
            END AS DECIMAL(5,2)
        ) AS TyLeHoanThanh
    FROM BacSi bs
    INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN LichKham lk ON bs.MaBS = lk.MaBS 
        AND CAST(lk.NgayKham AS DATE) >= CAST(@TuNgay AS DATE)
        AND CAST(lk.NgayKham AS DATE) <= CAST(@DenNgay AS DATE)
    WHERE (@MaBS IS NULL OR bs.MaBS = @MaBS)
      AND tk.TrangThai = N'Hoạt động'
    GROUP BY bs.MaBS, bs.TenBS, ck.TenCK
    ORDER BY TongLich DESC, TyLeHoanThanh DESC;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_BaoCao_HieuSuatBacSi';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - REPORTS MODULE';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 2 stored procedures:';
PRINT N'   • sp_BaoCao_ThongKeLichKham - Thống kê lịch khám theo khoảng thời gian';
PRINT N'   • sp_BaoCao_HieuSuatBacSi - Báo cáo hiệu suất bác sĩ theo tháng';
PRINT N'';
GO
