-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà 
-- Module: Specialist Assignment
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

CREATE OR ALTER PROCEDURE sp_BacSi_ChiDinhTuDong
    @MaCK INT,
    @NgayKham DATE,
    @GioiHanToiDa INT = 30
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if specialty exists
    IF NOT EXISTS (SELECT 1 FROM ChuyenKhoa WHERE MaCK = @MaCK)
    BEGIN
        SELECT 
            NULL AS MaBS,
            NULL AS TenBS,
            NULL AS SoPhong,
            NULL AS SoLich,
            -1 AS KetQua,
            N'Chuyên khoa không tồn tại' AS ThongBao;
        RETURN;
    END
    
    -- Select doctor with least appointments (random tie-break)
    SELECT TOP 1
        bs.MaBS,
        bs.TenBS,
        bs.SoPhong,
        ISNULL(lk.SoLich, 0) AS SoLich,
        1 AS KetQua,
        N'Đã chọn bác sĩ tự động' AS ThongBao
    FROM BacSi bs
    INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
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
    WHERE bs.MaCK = @MaCK
      AND bs.LoaiBacSi = 'ChuyenKhoa'
      AND tk.TrangThai = N'Hoạt động'
      AND bs.MaBS NOT IN (
          -- Exclude doctors on leave
          SELECT MaBS FROM LichNghi WHERE NgayNghi = @NgayKham
      )
      AND ISNULL(lk.SoLich, 0) < @GioiHanToiDa
    ORDER BY 
        ISNULL(lk.SoLich, 0) ASC,  -- Least busy first
        NEWID();  -- Random tie-break
    
    -- Check if no doctor was selected
    IF @@ROWCOUNT = 0
    BEGIN
        -- Check reason: all doctors at limit or no doctors available
        DECLARE @TotalDoctors INT;
        DECLARE @DoctorsAtLimit INT;
        
        SELECT @TotalDoctors = COUNT(*)
        FROM BacSi bs
        INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
        WHERE bs.MaCK = @MaCK
          AND bs.LoaiBacSi = 'ChuyenKhoa'
          AND tk.TrangThai = N'Hoạt động'
          AND bs.MaBS NOT IN (
              SELECT MaBS FROM LichNghi WHERE NgayNghi = @NgayKham
          );
        
        SELECT @DoctorsAtLimit = COUNT(*)
        FROM BacSi bs
        INNER JOIN (
            SELECT MaBS, COUNT(*) AS SoLich 
            FROM LichKham
            WHERE NgayKham = @NgayKham
              AND TrangThai NOT IN (N'Hủy', N'Không đến', N'Dời lịch')
            GROUP BY MaBS
            HAVING COUNT(*) >= @GioiHanToiDa
        ) lk ON bs.MaBS = lk.MaBS
        WHERE bs.MaCK = @MaCK
          AND bs.LoaiBacSi = 'ChuyenKhoa';
        
        DECLARE @TenCK NVARCHAR(100);
        SELECT @TenCK = TenCK FROM ChuyenKhoa WHERE MaCK = @MaCK;
        
        IF @TotalDoctors = 0
        BEGIN
            SELECT 
                NULL AS MaBS,
                NULL AS TenBS,
                NULL AS SoPhong,
                NULL AS SoLich,
                -2 AS KetQua,
                N'Không có bác sĩ khả dụng trong chuyên khoa ' + @TenCK + N' ngày ' + CONVERT(NVARCHAR(10), @NgayKham, 103) AS ThongBao;
        END
        ELSE IF @DoctorsAtLimit = @TotalDoctors
        BEGIN
            SELECT 
                NULL AS MaBS,
                NULL AS TenBS,
                NULL AS SoPhong,
                NULL AS SoLich,
                -3 AS KetQua,
                N'Tất cả bác sĩ chuyên khoa ' + @TenCK + N' đã đầy lịch (≥' + CAST(@GioiHanToiDa AS NVARCHAR(10)) + N' lịch). Vui lòng chọn ngày khác hoặc chỉ định thủ công.' AS ThongBao;
        END
        ELSE
        BEGIN
            SELECT 
                NULL AS MaBS,
                NULL AS TenBS,
                NULL AS SoPhong,
                NULL AS SoLich,
                -4 AS KetQua,
                N'Không thể chỉ định tự động. Vui lòng thử lại hoặc chỉ định thủ công.' AS ThongBao;
        END
    END
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_BacSi_ChiDinhTuDong';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURE - AUTOMATIC SPECIALIST ASSIGNMENT (TASK 13.2)';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo stored procedure:';
PRINT N'   • sp_BacSi_ChiDinhTuDong - Chỉ định bác sĩ chuyên khoa tự động';
PRINT N'     - Chọn BS có ít lịch nhất';
PRINT N'     - Tie-break ngẫu nhiên (ORDER BY NEWID())';
PRINT N'     - Giới hạn 30 lịch/ngày';
PRINT N'     - Bỏ qua BS nghỉ và đã đầy lịch';
PRINT N'';
GO

-- =============================================
-- Drop existing procedures - Appointment Rescheduling
-- =============================================
IF OBJECT_ID('sp_BacSi_DoiLich', 'P') IS NOT NULL DROP PROCEDURE sp_BacSi_DoiLich;
IF OBJECT_ID('sp_BacSi_DoiBS', 'P') IS NOT NULL DROP PROCEDURE sp_BacSi_DoiBS;
GO

-- =============================================
-- Stored Procedure: sp_BacSi_DoiLich
-- Description: Reschedule appointment to new date (keep same doctor)
-- Parameters:
--   @MaLich: Appointment ID
--   @NgayKhamMoi: New appointment date (must be >= tomorrow)
-- Returns:
--   KetQua: 1 (success), -1 (appointment not found), -2 (invalid date), -3 (doctor on leave)
--   MaLichMoi: New appointment ID if success
-- Requirements: 5.10, 16.1, 16.2, 16.3
-- Note: Old appointment marked as 'Dời lịch', new appointment created with same doctor
-- =============================================
