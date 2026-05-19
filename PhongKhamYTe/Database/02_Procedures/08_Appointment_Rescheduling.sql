-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà 
-- Module: Appointment Rescheduling
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

CREATE OR ALTER PROCEDURE sp_BacSi_DoiLich
    @MaLich INT,
    @NgayKhamMoi DATE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaDot NVARCHAR(10);
    DECLARE @MaBS NVARCHAR(10);
    DECLARE @LoaiLich NVARCHAR(20);
    DECLARE @TrangThaiHienTai NVARCHAR(20);
    
    -- Check if appointment exists
    SELECT 
        @MaDot = MaDot,
        @MaBS = MaBS,
        @LoaiLich = LoaiLich,
        @TrangThaiHienTai = TrangThai
    FROM LichKham
    WHERE MaLich = @MaLich;
    
    IF @MaDot IS NULL
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Lịch khám không tồn tại' AS ThongBao,
            NULL AS MaLichMoi;
        RETURN;
    END
    
    -- Validate new date (must be >= tomorrow)
    IF @NgayKhamMoi <= CAST(GETDATE() AS DATE)
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Ngày khám mới phải từ ngày mai trở đi' AS ThongBao,
            NULL AS MaLichMoi;
        RETURN;
    END
    
    -- Check if doctor is on leave on new date
    IF EXISTS (
        SELECT 1 FROM LichNghi
        WHERE MaBS = @MaBS AND NgayNghi = @NgayKhamMoi
    )
    BEGIN
        SELECT 
            -3 AS KetQua,
            N'Bác sĩ đã đăng ký nghỉ vào ngày ' + CONVERT(NVARCHAR(10), @NgayKhamMoi, 103) AS ThongBao,
            NULL AS MaLichMoi;
        RETURN;
    END
    
    BEGIN TRANSACTION
    BEGIN TRY
        -- Mark old appointment as rescheduled
        UPDATE LichKham
        SET TrangThai = N'Dời lịch'
        WHERE MaLich = @MaLich;
        
        -- Create new appointment with same doctor
        INSERT INTO LichKham (MaDot, MaBS, NgayKham, TrangThai, LoaiLich)
        VALUES (@MaDot, @MaBS, @NgayKhamMoi, N'Chờ khám', @LoaiLich);
        
        DECLARE @MaLichMoi INT = SCOPE_IDENTITY();
        
        -- Trigger trg_TuDongTaoPhieuKham will create PhieuKham
        -- Trigger trg_LogTrangThaiLich will log status change
        
        COMMIT TRANSACTION;
        
        SELECT 
            1 AS KetQua,
            N'Dời lịch thành công' AS ThongBao,
            @MaLichMoi AS MaLichMoi;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        
        SELECT 
            -4 AS KetQua,
            N'Lỗi khi dời lịch: ' + ERROR_MESSAGE() AS ThongBao,
            NULL AS MaLichMoi;
    END CATCH
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_BacSi_DoiLich';
GO

-- =============================================
-- Stored Procedure: sp_BacSi_DoiBS
-- Description: Change assigned doctor (cancel old, create new with different doctor)
-- Parameters:
--   @MaLich: Appointment ID
--   @MaBSMoi: New doctor ID
-- Returns:
--   KetQua: 1 (success), -1 (appointment not found), -2 (new doctor not found), -3 (doctor on leave)
--   MaLichMoi: New appointment ID if success
-- Requirements: 5.11, 16.1, 16.2, 16.5, 16.6
-- Note: Old appointment cancelled, new appointment created with new doctor
-- =============================================
CREATE OR ALTER PROCEDURE sp_BacSi_DoiBS
    @MaLich INT,
    @MaBSMoi NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaDot NVARCHAR(10);
    DECLARE @NgayKham DATE;
    DECLARE @LoaiLich NVARCHAR(20);
    
    -- Check if appointment exists
    SELECT 
        @MaDot = MaDot,
        @NgayKham = NgayKham,
        @LoaiLich = LoaiLich
    FROM LichKham
    WHERE MaLich = @MaLich;
    
    IF @MaDot IS NULL
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Lịch khám không tồn tại' AS ThongBao,
            NULL AS MaLichMoi;
        RETURN;
    END
    
    -- Check if new doctor exists and is active
    IF NOT EXISTS (
        SELECT 1 FROM BacSi bs
        INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
        WHERE bs.MaBS = @MaBSMoi AND tk.TrangThai = N'Hoạt động'
    )
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Bác sĩ mới không tồn tại hoặc tài khoản không hoạt động' AS ThongBao,
            NULL AS MaLichMoi;
        RETURN;
    END
    
    -- Check if new doctor is on leave
    IF EXISTS (
        SELECT 1 FROM LichNghi
        WHERE MaBS = @MaBSMoi AND NgayNghi = @NgayKham
    )
    BEGIN
        SELECT 
            -3 AS KetQua,
            N'Bác sĩ mới đã đăng ký nghỉ vào ngày ' + CONVERT(NVARCHAR(10), @NgayKham, 103) AS ThongBao,
            NULL AS MaLichMoi;
        RETURN;
    END
    
    BEGIN TRANSACTION
    BEGIN TRY
        -- Cancel old appointment
        UPDATE LichKham
        SET TrangThai = N'Hủy'
        WHERE MaLich = @MaLich;
        
        -- Create new appointment with new doctor
        INSERT INTO LichKham (MaDot, MaBS, NgayKham, TrangThai, LoaiLich)
        VALUES (@MaDot, @MaBSMoi, @NgayKham, N'Chờ khám', @LoaiLich);
        
        DECLARE @MaLichMoi INT = SCOPE_IDENTITY();
        
        -- Trigger trg_TuDongTaoPhieuKham will create PhieuKham
        -- Trigger trg_LogTrangThaiLich will log status change
        
        COMMIT TRANSACTION;
        
        SELECT 
            1 AS KetQua,
            N'Đổi bác sĩ thành công' AS ThongBao,
            @MaLichMoi AS MaLichMoi;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        
        SELECT 
            -4 AS KetQua,
            N'Lỗi khi đổi bác sĩ: ' + ERROR_MESSAGE() AS ThongBao,
            NULL AS MaLichMoi;
    END CATCH
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_BacSi_DoiBS';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - APPOINTMENT RESCHEDULING (TASK 13.4)';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 2 stored procedures:';
PRINT N'   • sp_BacSi_DoiLich - Dời lịch sang ngày khác (giữ nguyên BS)';
PRINT N'   • sp_BacSi_DoiBS - Đổi bác sĩ chỉ định (hủy lịch cũ, tạo mới)';
PRINT N'';
GO

-- =============================================
-- Drop existing procedures - Transfer and Cancellation
-- =============================================
IF OBJECT_ID('sp_BacSi_ChuyenPhong', 'P') IS NOT NULL DROP PROCEDURE sp_BacSi_ChuyenPhong;
IF OBJECT_ID('sp_BacSi_HuyDotKham', 'P') IS NOT NULL DROP PROCEDURE sp_BacSi_HuyDotKham;
GO

-- =============================================
-- Stored Procedure: sp_BacSi_ChuyenPhong
-- Description: Transfer patient to another doctor/room directly (for BS ChuyenKhoa)
-- Parameters:
--   @MaLich: Current appointment ID
--   @MaBSNhan: Receiving doctor ID
--   @LyDo: Reason for transfer
-- Returns:
--   KetQua: 1 (success), -1 (appointment not found), -2 (receiving doctor not found), -3 (doctor on leave)
--   MaLichMoi: New appointment ID if success
-- Requirements: 17.1, 17.4, 17.6
-- Note: Cancel current appointment, create new appointment with receiving doctor for TODAY
-- =============================================
