-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà 
-- Module: Doctor Availability
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

--   SoLich: Count of appointments (excluding Hủy, Không đến, Dời lịch)
-- Requirements: 3.3, 4.3, 4.4, 4.5, 14.1, 14.2, 14.4
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetBacSiKhaDung
    @NgayKham DATE = NULL,
    @LoaiBacSi NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Default to today if no date specified
    SET @NgayKham = ISNULL(@NgayKham, CAST(GETDATE() AS DATE));
    
    SELECT
        bs.MaBS,
        bs.TenBS,
        bs.MaCK,
        ck.TenCK,
        bs.SoPhong,
        bs.GioiTinh,
        bs.LoaiBacSi,
        ISNULL(lk.SoLich, 0) AS SoLich,
        CASE
            WHEN ln.MaBS IS NOT NULL THEN N'Nghỉ'
            WHEN ISNULL(lk.SoLich, 0) > 0 THEN N'Bận'
            ELSE N'Sẵn sàng'
        END AS TrangThai
    FROM BacSi bs
    INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN (
        -- Count appointments for the specified date (excluding cancelled/no-show/rescheduled)
        SELECT 
            MaBS, 
            COUNT(*) AS SoLich 
        FROM LichKham
        WHERE NgayKham = @NgayKham
          AND TrangThai NOT IN (N'Hủy', N'Không đến', N'Dời lịch')
        GROUP BY MaBS
    ) lk ON bs.MaBS = lk.MaBS
    LEFT JOIN LichNghi ln ON bs.MaBS = ln.MaBS AND ln.NgayNghi = @NgayKham
    WHERE tk.TrangThai = N'Hoạt động'
      AND (@LoaiBacSi IS NULL OR bs.LoaiBacSi = @LoaiBacSi)
    ORDER BY 
        CASE 
            WHEN ln.MaBS IS NOT NULL THEN 3  -- Nghỉ last
            WHEN ISNULL(lk.SoLich, 0) > 0 THEN 2  -- Bận middle
            ELSE 1  -- Sẵn sàng first
        END,
        ISNULL(lk.SoLich, 0) ASC,  -- Sort by appointment count (least busy first)
        bs.TenBS ASC;  -- Then by name
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetBacSiKhaDung';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURE - DOCTOR AVAILABILITY (TASK 10.2)';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo stored procedure:';
PRINT N'   • sp_GetBacSiKhaDung - Lấy danh sách bác sĩ khả dụng với trạng thái theo ngày';
PRINT N'';
GO

-- =============================================
-- Stored Procedure: sp_GetAllChuyenKhoa
-- Description: Get all specialties for dropdown
-- Parameters: None
-- Returns: List of specialties
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetAllChuyenKhoa
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        MaCK,
        TenCK,
        MoTa
    FROM ChuyenKhoa
    ORDER BY TenCK;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetAllChuyenKhoa';
GO

-- =============================================
-- Drop existing procedures - Appointment Cancellation
-- =============================================
IF OBJECT_ID('sp_HuyLichKham', 'P') IS NOT NULL DROP PROCEDURE sp_HuyLichKham;
IF OBJECT_ID('sp_DanhDauKhongDen', 'P') IS NOT NULL DROP PROCEDURE sp_DanhDauKhongDen;
GO

-- =============================================
-- Stored Procedure: sp_HuyLichKham
-- Description: Cancel appointment (mark as 'Hủy'), log status change via trigger
-- Parameters:
--   @MaLich: Appointment ID
--   @NguoiThucHien: User who performed the cancellation
--   @LyDo: Reason for cancellation (optional)
-- Returns:
--   KetQua: 1 (success), -1 (appointment not found), -2 (already completed)
-- Requirements: 3.10
-- Note: Trigger trg_LogTrangThaiLich will automatically log the status change
-- =============================================
