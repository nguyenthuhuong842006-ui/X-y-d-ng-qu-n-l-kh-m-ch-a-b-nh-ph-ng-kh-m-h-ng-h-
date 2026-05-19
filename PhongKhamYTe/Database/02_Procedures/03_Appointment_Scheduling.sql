-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà 
-- Module: Appointment Scheduling
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

--   MaDot, LoaiDot, TrangThai, NgayTao if open visit exists, NULL otherwise
-- Requirements: 3.1, 13.6
-- =============================================
CREATE OR ALTER PROCEDURE sp_KiemTraDotDangMo
    @MaBN INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Return open visit if exists (Đang khám, Chờ CK, Chờ tổng hợp)
    SELECT TOP 1
        MaDot,
        MaBN,
        LoaiDot,
        TrangThai,
        NgayTao,
        MaLT
    FROM DotKham
    WHERE MaBN = @MaBN
      AND TrangThai IN (N'Đang khám', N'Chờ CK', N'Chờ tổng hợp')
    ORDER BY NgayTao DESC;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_KiemTraDotDangMo';
GO

-- =============================================
-- Stored Procedure: sp_TaoDotKham
-- Description: Create new medical visit (QT1 or QT2)
-- Parameters:
--   @MaBN: Patient ID
--   @LoaiDot: Visit type ('QT1' or 'QT2')
--   @MaLT: Receptionist ID who created the visit
-- Returns:
--   KetQua: 1 (success), -1 (patient has open visit), -2 (patient not found), -3 (invalid visit type)
--   MaDot: New visit ID if success
-- Requirements: 3.1, 3.2, 4.1
-- =============================================
CREATE OR ALTER PROCEDURE sp_TaoDotKham
    @MaBN INT,
    @LoaiDot NVARCHAR(10),
    @MaLT NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if patient exists
    IF NOT EXISTS (SELECT 1 FROM BenhNhan WHERE MaBN = @MaBN AND TrangThai = N'Hoạt động')
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Bệnh nhân không tồn tại hoặc đã ngừng hoạt động' AS ThongBao,
            NULL AS MaDot;
        RETURN;
    END
    
    -- Validate visit type
    IF @LoaiDot NOT IN ('QT1', 'QT2')
    BEGIN
        SELECT 
            -3 AS KetQua,
            N'Loại đợt khám không hợp lệ. Chỉ chấp nhận QT1 hoặc QT2' AS ThongBao,
            NULL AS MaDot;
        RETURN;
    END
    
    -- Check if patient has open visit
    IF EXISTS (
        SELECT 1 FROM DotKham 
        WHERE MaBN = @MaBN 
          AND TrangThai IN (N'Đang khám', N'Chờ CK', N'Chờ tổng hợp')
    )
    BEGIN
        DECLARE @MaDotCu NVARCHAR(10);
        SELECT TOP 1 @MaDotCu = MaDot 
        FROM DotKham 
        WHERE MaBN = @MaBN 
          AND TrangThai IN (N'Đang khám', N'Chờ CK', N'Chờ tổng hợp')
        ORDER BY NgayTao DESC;
        
        SELECT 
            -1 AS KetQua,
            N'Bệnh nhân đang có đợt khám ' + @MaDotCu + N' chưa hoàn tất' AS ThongBao,
            @MaDotCu AS MaDot;
        RETURN;
    END
    
    -- Generate new visit ID: DK + timestamp (yyyyMMddHHmmss)
    DECLARE @MaDot NVARCHAR(20) = 'DK' + FORMAT(GETDATE(), 'yyyyMMddHHmmss');
    
    -- Insert new visit
    INSERT INTO DotKham (MaDot, MaBN, LoaiDot, TrangThai, NgayTao, MaLT)
    VALUES (@MaDot, @MaBN, @LoaiDot, N'Đang khám', GETDATE(), @MaLT);
    
    SELECT 
        1 AS KetQua,
        N'Tạo đợt khám thành công' AS ThongBao,
        @MaDot AS MaDot;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_TaoDotKham';
GO

-- =============================================
-- Stored Procedure: sp_TaoLichKhamTrongDot
-- Description: Create appointment within a visit (trigger will auto-create PhieuKham)
-- Parameters:
--   @MaDot: Visit ID
--   @MaBS: Doctor ID
--   @NgayKham: Appointment date (DATE only, no time)
--   @LoaiLich: Appointment type ('KhamChuanDoan' or 'ChiDinhCK')
-- Returns:
--   KetQua: 1 (success), -1 (visit not found), -2 (doctor not found), -3 (invalid date), -4 (doctor on leave)
--   MaLich: New appointment ID if success
-- Requirements: 3.5, 4.6
-- Note: Trigger trg_TuDongTaoPhieuKham will automatically create PhieuKham
-- =============================================
CREATE OR ALTER PROCEDURE sp_TaoLichKhamTrongDot
    @MaDot NVARCHAR(20),
    @MaBS NVARCHAR(10),
    @NgayKham DATE,
    @LoaiLich NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if visit exists
    IF NOT EXISTS (SELECT 1 FROM DotKham WHERE MaDot = @MaDot)
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Đợt khám không tồn tại' AS ThongBao,
            NULL AS MaLich;
        RETURN;
    END
    
    -- Check if doctor exists and is active
    IF NOT EXISTS (
        SELECT 1 FROM BacSi bs
        INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
        WHERE bs.MaBS = @MaBS AND tk.TrangThai = N'Hoạt động'
    )
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Bác sĩ không tồn tại hoặc tài khoản không hoạt động' AS ThongBao,
            NULL AS MaLich;
        RETURN;
    END
    
    -- Check if appointment date is not in the past
    IF @NgayKham < CAST(GETDATE() AS DATE)
    BEGIN
        SELECT 
            -3 AS KetQua,
            N'Ngày khám không thể trong quá khứ' AS ThongBao,
            NULL AS MaLich;
        RETURN;
    END
    
    -- Check if doctor is on leave on that date
    IF EXISTS (
        SELECT 1 FROM LichNghi
        WHERE MaBS = @MaBS AND NgayNghi = @NgayKham
    )
    BEGIN
        SELECT 
            -4 AS KetQua,
            N'Bác sĩ đã đăng ký nghỉ vào ngày này' AS ThongBao,
            NULL AS MaLich;
        RETURN;
    END
    
    -- Insert new appointment
    INSERT INTO LichKham (MaDot, MaBS, NgayKham, TrangThai, LoaiLich)
    VALUES (@MaDot, @MaBS, @NgayKham, N'Chờ khám', @LoaiLich);
    
    DECLARE @MaLich INT = SCOPE_IDENTITY();
    
    -- Trigger trg_TuDongTaoPhieuKham will automatically create PhieuKham
    
    SELECT 
        1 AS KetQua,
        N'Tạo lịch khám thành công' AS ThongBao,
        @MaLich AS MaLich;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_TaoLichKhamTrongDot';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - APPOINTMENT SCHEDULING MODULE (TASK 10.1)';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 3 stored procedures:';
PRINT N'   • sp_KiemTraDotDangMo - Kiểm tra đợt khám đang mở của bệnh nhân';
PRINT N'   • sp_TaoDotKham - Tạo đợt khám mới (QT1 hoặc QT2)';
PRINT N'   • sp_TaoLichKhamTrongDot - Tạo lịch khám trong đợt (trigger tự tạo PhieuKham)';
PRINT N'';
GO

-- =============================================
-- Drop existing procedure - Doctor Availability
-- =============================================
IF OBJECT_ID('sp_GetBacSiKhaDung', 'P') IS NOT NULL DROP PROCEDURE sp_GetBacSiKhaDung;
GO

-- =============================================
-- Stored Procedure: sp_GetBacSiKhaDung
-- Description: Get list of available doctors with status (Sẵn sàng/Bận/Nghỉ) for a specific date
-- Parameters:
--   @NgayKham: Appointment date (defaults to today if NULL)
--   @LoaiBacSi: Doctor type filter ('ChuanDoan', 'ChuyenKhoa', or NULL for all)
-- Returns:
--   List of doctors with: MaBS, TenBS, TenCK, SoPhong, GioiTinh, LoaiBacSi, SoLich, TrangThai
--   TrangThai: 'Sẵn sàng' (green), 'Bận' (yellow), 'Nghỉ' (red)
