-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà 
-- Module: Transfer And Cancel
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_BacSi_ChuyenPhong', 'P') IS NOT NULL DROP PROCEDURE sp_BacSi_ChuyenPhong;
IF OBJECT_ID('sp_BacSi_HuyDotKham', 'P') IS NOT NULL DROP PROCEDURE sp_BacSi_HuyDotKham;
GO

-- =============================================
-- Stored Procedure: sp_BacSi_ChuyenPhong
-- Description: Transfer patient to another specialist doctor (same day or different day)
-- Parameters:
--   @MaLich: Current appointment ID
--   @MaBSNhan: Receiving doctor ID (must be specialist)
--   @NgayKhamMoi: New appointment date
--   @LyDo: Reason for transfer
-- Returns:
--   KetQua: 1 (success), -1 (appointment not found), -2 (invalid doctor), -3 (doctor on leave), -4 (error)
--   MaLichMoi: New appointment ID if success
-- Requirements: 17.1, 17.2, 17.3, 17.4, 17.5, 17.6
-- Note: Cancel current appointment, create new appointment with receiving doctor for TODAY
-- =============================================
CREATE OR ALTER PROCEDURE sp_BacSi_ChuyenPhong
    @MaLich INT,
    @MaBSNhan NVARCHAR(10),
    @NgayKhamMoi DATE,
    @LyDo NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaDot NVARCHAR(20);
    DECLARE @MaBSHienTai NVARCHAR(10);
    
    -- Check if appointment exists
    SELECT @MaDot = MaDot, @MaBSHienTai = MaBS
    FROM LichKham WHERE MaLich = @MaLich;
    
    IF @MaDot IS NULL
    BEGIN
        SELECT -1 AS KetQua, N'Lịch khám không tồn tại' AS ThongBao, NULL AS MaLichMoi;
        RETURN;
    END
    
    -- Check if receiving doctor is valid (specialist only)
    IF NOT EXISTS (
        SELECT 1 FROM BacSi bs
        INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
        WHERE bs.MaBS = @MaBSNhan 
          AND bs.LoaiBacSi = N'ChuyenKhoa'
          AND tk.TrangThai = N'Hoạt động'
    )
    BEGIN
        SELECT -2 AS KetQua, N'Bác sĩ nhận không hợp lệ hoặc không phải bác sĩ chuyên khoa' AS ThongBao, NULL AS MaLichMoi;
        RETURN;
    END
    
    -- Check if receiving doctor is on leave on the selected date
    IF EXISTS (SELECT 1 FROM LichNghi WHERE MaBS = @MaBSNhan AND NgayNghi = @NgayKhamMoi)
    BEGIN
        SELECT -3 AS KetQua, N'Bác sĩ nhận đã đăng ký nghỉ ngày ' + FORMAT(@NgayKhamMoi, 'dd/MM/yyyy') AS ThongBao, NULL AS MaLichMoi;
        RETURN;
    END
    
    BEGIN TRANSACTION
    BEGIN TRY
        -- Mark old appointment as 'Chuyển phòng'
        UPDATE LichKham SET TrangThai = N'Chuyển phòng' WHERE MaLich = @MaLich;
        
        -- Create new appointment for receiving doctor on new date
        INSERT INTO LichKham (MaDot, MaBS, NgayKham, TrangThai, LoaiLich)
        VALUES (@MaDot, @MaBSNhan, @NgayKhamMoi, N'Chờ khám', N'ChiDinhCK');
        
        DECLARE @MaLichMoi INT = SCOPE_IDENTITY();
        
        -- Log to AuditLog with transfer reason
        INSERT INTO AuditLog (HanhDong, BangDuLieu, ThoiGian, GhiChu)
        VALUES (
            N'Chuyển phòng',
            'LichKham',
            GETDATE(),
            N'MaLich cũ: ' + CAST(@MaLich AS NVARCHAR(10)) + 
            N', BS hiện tại: ' + @MaBSHienTai + 
            N', BS nhận: ' + @MaBSNhan + 
            N', Ngày khám mới: ' + FORMAT(@NgayKhamMoi, 'dd/MM/yyyy') +
            N', Lý do: ' + @LyDo
        );
        
        COMMIT TRANSACTION;
        SELECT 1 AS KetQua, N'Chuyển phòng thành công' AS ThongBao, @MaLichMoi AS MaLichMoi;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT -4 AS KetQua, N'Lỗi khi chuyển phòng: ' + ERROR_MESSAGE() AS ThongBao, NULL AS MaLichMoi;
    END CATCH
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_BacSi_ChuyenPhong';
GO

-- =============================================
-- Stored Procedure: sp_BacSi_HuyDotKham
-- Description: Cancel entire visit (cancel all appointments, update visit status)
-- Parameters:
--   @MaDot: Visit ID (NVARCHAR(20) - format: DOT + YYYYMMDDHHMMSS)
--   @LyDo: Reason for cancellation
--   @NguoiThucHien: User who performed the action
-- Returns:
--   KetQua: 1 (success), 0 (error)
-- Requirements: 18.1, 18.2, 18.4
-- Note: Cancel all appointments in visit, update visit status to 'Hủy', log to AuditLog
-- =============================================
CREATE OR ALTER PROCEDURE sp_BacSi_HuyDotKham
    @MaDot NVARCHAR(20),
    @LyDo NVARCHAR(500),
    @NguoiThucHien NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @SoLichHuy INT;
        
        -- Count appointments to cancel
        SELECT @SoLichHuy = COUNT(*)
        FROM LichKham
        WHERE MaDot = @MaDot AND TrangThai NOT IN (N'Hủy', N'Dời lịch');
        
        -- Update all appointments to 'Hủy'
        UPDATE LichKham
        SET TrangThai = N'Hủy'
        WHERE MaDot = @MaDot;
        
        -- Update DotKham status to 'Hủy'
        UPDATE DotKham
        SET TrangThai = N'Hủy'
        WHERE MaDot = @MaDot;
        
        -- Log to AuditLog
        INSERT INTO AuditLog (HanhDong, BangDuLieu, ThoiGian, GhiChu)
        VALUES (
            N'Hủy đợt khám',
            'DotKham',
            GETDATE(),
            N'MaDot: ' + @MaDot + 
            N', Số lịch hủy: ' + CAST(@SoLichHuy AS NVARCHAR(10)) +
            N', Người thực hiện: ' + @NguoiThucHien + 
            N', Lý do: ' + @LyDo
        );
        
        COMMIT TRANSACTION;
        
        SELECT 
            1 AS KetQua,
            N'Đã hủy đợt khám thành công (' + CAST(@SoLichHuy AS NVARCHAR(10)) + N' lịch khám)' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        SELECT 
            0 AS KetQua,
            N'Lỗi khi hủy đợt khám: ' + @ErrorMsg AS ThongBao;
    END CATCH
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_BacSi_HuyDotKham';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - TRANSFER AND CANCELLATION';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 2 stored procedures:';
PRINT N'   • sp_BacSi_ChuyenPhong - Chuyển bệnh nhân sang bác sĩ khác';
PRINT N'   • sp_BacSi_HuyDotKham - Hủy toàn bộ đợt khám';
PRINT N'';
GO
