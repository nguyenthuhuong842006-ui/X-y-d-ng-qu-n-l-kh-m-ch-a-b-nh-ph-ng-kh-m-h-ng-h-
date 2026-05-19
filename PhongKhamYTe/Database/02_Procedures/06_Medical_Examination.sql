-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà 
-- Module: Medical Examination
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

CREATE OR ALTER PROCEDURE sp_LayLichKhamHomNay
    @MaBS NVARCHAR(10),
    @NgayKham DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Default to today if no date specified
    SET @NgayKham = ISNULL(@NgayKham, CAST(GETDATE() AS DATE));
    
    SELECT
        lk.MaLich,
        lk.MaDot,
        lk.NgayKham,
        lk.TrangThai,
        lk.LoaiLich,
        bn.MaBN,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bn.SoDienThoai,
        dk.LoaiDot,
        pk.MaPK,
        pk.TrieuChung,
        pk.ChanDoan,
        pk.GhiChu,
        pk.KetLuan,
        pk.LoiDan
    FROM LichKham lk
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    LEFT JOIN PhieuKham pk ON lk.MaLich = pk.MaLich
    WHERE lk.MaBS = @MaBS
      AND lk.NgayKham = @NgayKham
      AND lk.TrangThai NOT IN (N'Hủy', N'Dời lịch')
    ORDER BY 
        CASE lk.TrangThai
            WHEN N'Chờ khám' THEN 1
            WHEN N'Đã khám' THEN 2
            ELSE 3
        END,
        lk.MaLich ASC;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_LayLichKhamHomNay';
GO

-- =============================================
-- Stored Procedure: sp_NhapChuanDoanBanDau
-- Description: Enter initial diagnosis (for BS Chuẩn Đoán only)
-- Parameters:
--   @MaPK: Medical record ID
--   @TrieuChung: Symptoms
--   @GhiChu: Notes
-- Returns:
--   KetQua: 1 (success), -1 (record not found)
-- Requirements: 5.4, 5.5
-- =============================================
CREATE OR ALTER PROCEDURE sp_NhapChuanDoanBanDau
    @MaPK INT,
    @TrieuChung NVARCHAR(500),
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if medical record exists
    IF NOT EXISTS (SELECT 1 FROM PhieuKham WHERE MaPK = @MaPK)
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Phiếu khám không tồn tại' AS ThongBao;
        RETURN;
    END
    
    -- Update initial diagnosis
    UPDATE PhieuKham
    SET TrieuChung = @TrieuChung,
        GhiChu = @GhiChu
    WHERE MaPK = @MaPK;
    
    SELECT 
        1 AS KetQua,
        N'Lưu chuẩn đoán ban đầu thành công' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_NhapChuanDoanBanDau';
GO

-- =============================================
-- Stored Procedure: sp_NhapKetQuaKham
-- Description: Enter examination results and update appointment status to 'Đã khám'
-- Parameters:
--   @MaLich: Appointment ID
--   @TrieuChung: Symptoms
--   @ChanDoan: Diagnosis
--   @GhiChu: Notes
-- Returns:
--   KetQua: 1 (success), -1 (appointment not found), -2 (already completed)
-- Requirements: 6.3, 6.4
-- Note: Trigger trg_LogTrangThaiLich will automatically log status change
-- =============================================
CREATE OR ALTER PROCEDURE sp_NhapKetQuaKham
    @MaLich INT,
    @TrieuChung NVARCHAR(500),
    @ChanDoan NVARCHAR(500),
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TrangThaiHienTai NVARCHAR(20);
    DECLARE @MaPK INT;
    
    -- Check if appointment exists
    SELECT @TrangThaiHienTai = TrangThai
    FROM LichKham
    WHERE MaLich = @MaLich;
    
    IF @TrangThaiHienTai IS NULL
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Lịch khám không tồn tại' AS ThongBao;
        RETURN;
    END
    
    -- Check if already completed
    IF @TrangThaiHienTai = N'Đã khám'
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Lịch khám đã hoàn thành trước đó' AS ThongBao;
        RETURN;
    END
    
    BEGIN TRANSACTION
    BEGIN TRY
        -- Update medical record
        UPDATE PhieuKham
        SET TrieuChung = @TrieuChung,
            ChanDoan = @ChanDoan,
            GhiChu = @GhiChu
        WHERE MaLich = @MaLich;
        
        -- Update appointment status
        UPDATE LichKham
        SET TrangThai = N'Đã khám'
        WHERE MaLich = @MaLich;
        
        -- Trigger trg_LogTrangThaiLich will automatically log the status change
        
        COMMIT TRANSACTION;
        
        SELECT 
            1 AS KetQua,
            N'Lưu kết quả khám thành công' AS ThongBao;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        
        SELECT 
            -3 AS KetQua,
            N'Lỗi khi lưu kết quả khám: ' + ERROR_MESSAGE() AS ThongBao;
    END CATCH
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_NhapKetQuaKham';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - MEDICAL EXAMINATION (TASK 13.1)';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 3 stored procedures:';
PRINT N'   • sp_LayLichKhamHomNay - Lấy lịch khám hôm nay của bác sĩ';
PRINT N'   • sp_NhapChuanDoanBanDau - Nhập chuẩn đoán ban đầu (BS Chuẩn Đoán)';
PRINT N'   • sp_NhapKetQuaKham - Nhập kết quả khám và cập nhật trạng thái';
PRINT N'';
GO

-- =============================================
-- Stored Procedure: sp_GetLichSuTrangThai
-- Description: Get status change history for appointment
-- Parameters:
--   @MaLich: Appointment ID
-- Returns:
--   Status change history ordered by time (newest first)
-- Requirements: 5.15
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetLichSuTrangThai
    @MaLich INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get status change history for the appointment, newest first
    SELECT 
        MaLog,
        MaLich,
        TrangThaiCu,
        TrangThaiMoi,
        ThoiGian,
        NguoiThucHien,
        GhiChu
    FROM LichSuTrangThai
    WHERE MaLich = @MaLich
    ORDER BY ThoiGian DESC;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetLichSuTrangThai';
GO

-- =============================================
-- Drop existing procedure - Automatic Specialist Assignment
-- =============================================
IF OBJECT_ID('sp_BacSi_ChiDinhTuDong', 'P') IS NOT NULL DROP PROCEDURE sp_BacSi_ChiDinhTuDong;
GO

-- =============================================
-- Stored Procedure: sp_BacSi_ChiDinhTuDong
-- Description: Automatically assign specialist doctor (least busy, random tie-break)
-- Parameters:
--   @MaCK: Specialty ID
--   @NgayKham: Appointment date
--   @GioiHanToiDa: Maximum appointments per day (default 30)
-- Returns:
--   MaBS, TenBS, SoPhong, SoLich of selected doctor
--   Or error message if no doctor available
-- Requirements: 5.6, 5.7, 5.8, 5.9, 15.1, 15.2, 15.3, 15.4, 15.5, 15.6, 15.7
-- Algorithm:
--   1. Filter valid doctors: correct specialty, ChuyenKhoa type, active account, not on leave
--   2. Select doctor with least appointments (excluding Hủy/Không đến/Dời lịch)
--   3. Tie-break using ORDER BY NEWID() for randomness
--   4. Exclude doctors who reached limit (30 appointments/day)
-- =============================================
