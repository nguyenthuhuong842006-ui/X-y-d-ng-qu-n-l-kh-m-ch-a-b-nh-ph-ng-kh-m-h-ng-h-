-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Database Triggers Creation Script
-- Version: 1.0
-- Date: 2025
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing triggers if they exist
-- =============================================
IF OBJECT_ID('trg_TuDongTaoPhieuKham', 'TR') IS NOT NULL
    DROP TRIGGER trg_TuDongTaoPhieuKham;
GO

IF OBJECT_ID('trg_LogTrangThaiLich', 'TR') IS NOT NULL
    DROP TRIGGER trg_LogTrangThaiLich;
GO

-- =============================================
-- Trigger 1: trg_TuDongTaoPhieuKham
-- Purpose: Automatically create PhieuKham when LichKham is inserted
-- Validates: Requirements 3.5, 11.1
-- =============================================
CREATE TRIGGER trg_TuDongTaoPhieuKham
ON LichKham
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Automatically insert into PhieuKham for each new LichKham
    -- This ensures every appointment automatically gets an examination record
    INSERT INTO PhieuKham (MaLich, NgayKham)
    SELECT MaLich, NgayKham 
    FROM inserted;
END;
GO

-- =============================================
-- Trigger 2: trg_LogTrangThaiLich
-- Purpose: Log status changes for appointments
-- Validates: Requirements 11.1, 11.2, 11.3
-- =============================================
CREATE TRIGGER trg_LogTrangThaiLich
ON LichKham
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Only log when TrangThai column is actually updated
    IF UPDATE(TrangThai)
    BEGIN
        -- Insert log entry only when TrangThai has actually changed
        -- This prevents duplicate logs when other columns are updated
        INSERT INTO LichSuTrangThai (MaLich, TrangThaiCu, TrangThaiMoi, NguoiThucHien)
        SELECT 
            i.MaLich, 
            d.TrangThai AS TrangThaiCu, 
            i.TrangThai AS TrangThaiMoi, 
            SYSTEM_USER AS NguoiThucHien
        FROM inserted i 
        JOIN deleted d ON i.MaLich = d.MaLich
        WHERE i.TrangThai <> d.TrangThai;  -- Only log when status actually changed
    END;
END;
GO

PRINT N'✅ Đã tạo thành công 2 triggers: trg_TuDongTaoPhieuKham, trg_LogTrangThaiLich';
GO
