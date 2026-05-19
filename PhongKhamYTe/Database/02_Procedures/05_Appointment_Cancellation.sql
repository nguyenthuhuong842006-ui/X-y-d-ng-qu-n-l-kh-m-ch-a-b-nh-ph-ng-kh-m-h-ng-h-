-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà 
-- Module: Appointment Cancellation
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

CREATE OR ALTER PROCEDURE sp_HuyLichKham
    @MaLich INT,
    @NguoiThucHien NVARCHAR(50),
    @LyDo NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TrangThaiHienTai NVARCHAR(20);
    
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
    
    -- Cannot cancel completed appointment
    IF @TrangThaiHienTai = N'Đã khám'
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Không thể hủy lịch khám đã hoàn thành' AS ThongBao;
        RETURN;
    END
    
    -- Update appointment status to 'Hủy'
    UPDATE LichKham
    SET TrangThai = N'Hủy'
    WHERE MaLich = @MaLich;
    
    -- Trigger trg_LogTrangThaiLich will automatically log the status change
    
    -- Optionally log to AuditLog if reason provided
    IF @LyDo IS NOT NULL
    BEGIN
        INSERT INTO AuditLog (HanhDong, BangDuLieu, ThoiGian, GhiChu)
        VALUES (
            N'Hủy lịch khám',
            'LichKham',
            GETDATE(),
            N'MaLich: ' + CAST(@MaLich AS NVARCHAR(10)) + N', Người thực hiện: ' + @NguoiThucHien + N', Lý do: ' + @LyDo
        );
    END
    
    SELECT 
        1 AS KetQua,
        N'Hủy lịch khám thành công' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_HuyLichKham';
GO

-- =============================================
-- Stored Procedure: sp_DanhDauKhongDen
-- Description: Mark appointment as 'Không đến' (no-show)
-- Parameters:
--   @MaLich: Appointment ID
--   @NguoiThucHien: User who performed the action
-- Returns:
--   KetQua: 1 (success), -1 (appointment not found), -2 (already completed)
-- Requirements: 3.11
-- Note: Trigger trg_LogTrangThaiLich will automatically log the status change
-- =============================================
CREATE OR ALTER PROCEDURE sp_DanhDauKhongDen
    @MaLich INT,
    @NguoiThucHien NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TrangThaiHienTai NVARCHAR(20);
    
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
    
    -- Cannot mark completed appointment as no-show
    IF @TrangThaiHienTai = N'Đã khám'
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Không thể đánh dấu vắng mặt cho lịch khám đã hoàn thành' AS ThongBao;
        RETURN;
    END
    
    -- Update appointment status to 'Không đến'
    UPDATE LichKham
    SET TrangThai = N'Không đến'
    WHERE MaLich = @MaLich;
    
    -- Trigger trg_LogTrangThaiLich will automatically log the status change
    
    -- Log to AuditLog
    INSERT INTO AuditLog (HanhDong, BangDuLieu, ThoiGian, GhiChu)
    VALUES (
        N'Đánh dấu không đến',
        'LichKham',
        GETDATE(),
        N'MaLich: ' + CAST(@MaLich AS NVARCHAR(10)) + N', Người thực hiện: ' + @NguoiThucHien
    );
    
    SELECT 
        1 AS KetQua,
        N'Đã đánh dấu bệnh nhân không đến' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_DanhDauKhongDen';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - APPOINTMENT CANCELLATION (TASK 10.3)';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 2 stored procedures:';
PRINT N'   • sp_HuyLichKham - Hủy lịch khám (đánh dấu Hủy, ghi log)';
PRINT N'   • sp_DanhDauKhongDen - Đánh dấu bệnh nhân không đến';
PRINT N'';
GO

-- =============================================
-- Stored Procedure: sp_LayLichKhamTheoDot
-- Description: Get all appointments in a specific dot
-- Parameters:
--   @MaDot: Dot ID
-- Returns:
--   List of appointments with MaLich, MaBS, TrangThai
-- Requirements: Support for cancel/absent functionality
-- =============================================
CREATE OR ALTER PROCEDURE sp_LayLichKhamTheoDot
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        MaLich,
        MaBS,
        NgayKham,
        LoaiLich,
        TrangThai
    FROM LichKham
    WHERE MaDot = @MaDot
    ORDER BY MaLich;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_LayLichKhamTheoDot';
GO

-- =============================================
-- SPRINT 3: KHÁM BỆNH + CHỈ ĐỊNH CHUYÊN KHOA
-- =============================================

-- =============================================
-- Drop existing procedures - Medical Examination
-- =============================================
IF OBJECT_ID('sp_LayLichKhamHomNay', 'P') IS NOT NULL DROP PROCEDURE sp_LayLichKhamHomNay;
IF OBJECT_ID('sp_NhapChuanDoanBanDau', 'P') IS NOT NULL DROP PROCEDURE sp_NhapChuanDoanBanDau;
IF OBJECT_ID('sp_NhapKetQuaKham', 'P') IS NOT NULL DROP PROCEDURE sp_NhapKetQuaKham;
GO

-- =============================================
-- Stored Procedure: sp_LayLichKhamHomNay
-- Description: Get today's appointments for logged-in doctor with patient info
-- Parameters:
--   @MaBS: Doctor ID
--   @NgayKham: Appointment date (defaults to today if NULL)
-- Returns:
--   List of appointments with patient and visit information
-- Requirements: 5.1, 6.1
-- =============================================
