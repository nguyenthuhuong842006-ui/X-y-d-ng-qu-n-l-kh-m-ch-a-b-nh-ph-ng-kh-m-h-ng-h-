-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Module: QT2 Workflow
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_ChiDinhChuyenKhoa', 'P') IS NOT NULL DROP PROCEDURE sp_ChiDinhChuyenKhoa;
IF OBJECT_ID('sp_GetTheoDoiCK', 'P') IS NOT NULL DROP PROCEDURE sp_GetTheoDoiCK;
IF OBJECT_ID('sp_KiemTraDieuKienTongHop', 'P') IS NOT NULL DROP PROCEDURE sp_KiemTraDieuKienTongHop;
IF OBJECT_ID('sp_GetKetQuaCKTrongDot', 'P') IS NOT NULL DROP PROCEDURE sp_GetKetQuaCKTrongDot;
IF OBJECT_ID('sp_LapPhieuTongHop', 'P') IS NOT NULL DROP PROCEDURE sp_LapPhieuTongHop;
IF OBJECT_ID('sp_GetMaPKChuanDoan', 'P') IS NOT NULL DROP PROCEDURE sp_GetMaPKChuanDoan;
IF OBJECT_ID('sp_GetLichSuKham_ChoBacSi', 'P') IS NOT NULL DROP PROCEDURE sp_GetLichSuKham_ChoBacSi;
IF OBJECT_ID('sp_GetLichCKTrongDot', 'P') IS NOT NULL DROP PROCEDURE sp_GetLichCKTrongDot;
GO

-- =============================================
-- Stored Procedure: sp_ChiDinhChuyenKhoa
-- Description: Assign specialist for patient (automatic or manual)
-- Parameters:
--   @MaDot: Visit ID
--   @MaCK: Specialty ID
--   @MaBS: Doctor ID (NULL for automatic assignment)
--   @NgayKham: Examination date
-- Returns:
--   KetQua: 1 (success), 0 (error)
--   MaLich: New appointment ID
-- Requirements: 5.6, 5.7, 5.8, 5.9, 15.1-15.7
-- Note: If MaBS is NULL, automatically assigns doctor with least appointments
-- =============================================
CREATE OR ALTER PROCEDURE sp_ChiDinhChuyenKhoa
    @MaDot NVARCHAR(20),
    @MaCK INT,
    @MaBS NVARCHAR(10) = NULL,
    @NgayKham DATE
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- If no doctor specified, auto-assign
        IF @MaBS IS NULL
        BEGIN
            -- Find doctor with least appointments on that day
            SELECT TOP 1 @MaBS = bs.MaBS
            FROM BacSi bs
            INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
            LEFT JOIN (
                -- Count appointments for the specified date (excluding cancelled/no-show/rescheduled)
                SELECT 
                    MaBS, 
                    COUNT(*) AS SoLich 
                FROM LichKham
                WHERE CAST(NgayKham AS DATE) = @NgayKham
                  AND TrangThai NOT IN (N'Hủy', N'Không đến', N'Dời lịch')
                GROUP BY MaBS
            ) lk ON bs.MaBS = lk.MaBS
            WHERE bs.MaCK = @MaCK
              AND bs.LoaiBacSi = N'ChuyenKhoa'
              AND tk.TrangThai = N'Hoạt động'
              AND bs.MaBS NOT IN (
                  -- Exclude doctors on leave
                  SELECT MaBS FROM LichNghi WHERE NgayNghi = @NgayKham
              )
              AND ISNULL(lk.SoLich, 0) < 30
            ORDER BY ISNULL(lk.SoLich, 0) ASC, NEWID();
            
            IF @MaBS IS NULL
            BEGIN
                SELECT 0 AS KetQua, N'Không tìm thấy bác sĩ khả dụng' AS ThongBao, NULL AS MaLich;
                RETURN;
            END
        END
        
        -- Create specialist appointment
        INSERT INTO LichKham (MaDot, MaBS, NgayKham, LoaiLich, TrangThai)
        VALUES (@MaDot, @MaBS, @NgayKham, N'ChiDinhCK', N'Chờ khám');
        
        DECLARE @MaLich INT = SCOPE_IDENTITY();
        
        SELECT 1 AS KetQua, N'Chỉ định chuyên khoa thành công' AS ThongBao, @MaLich AS MaLich;
    END TRY
    BEGIN CATCH
        SELECT 0 AS KetQua, ERROR_MESSAGE() AS ThongBao, NULL AS MaLich;
    END CATCH
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_ChiDinhChuyenKhoa';
GO

-- =============================================
-- Stored Procedure: sp_GetTheoDoiCK
-- Description: Get list of specialist appointments for monitoring
-- Parameters:
--   @MaDot: Visit ID
-- Returns:
--   List of specialist appointments with status
-- Requirements: 7.1, 7.2
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetTheoDoiCK
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        lk.MaLich,
        lk.NgayKham,
        lk.TrangThai,
        bs.TenBS,
        bs.MaBS,
        ck.TenCK,
        ck.MaCK,
        pk.ChanDoan,
        pk.GhiChu
    FROM LichKham lk
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN PhieuKham pk ON lk.MaLich = pk.MaLich
    WHERE lk.MaDot = @MaDot
      AND lk.LoaiLich = N'ChiDinhCK'
      AND lk.TrangThai NOT IN (N'Hủy', N'Dời lịch')
    ORDER BY lk.NgayKham, ck.TenCK;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetTheoDoiCK';
GO

-- =============================================
-- Stored Procedure: sp_KiemTraDieuKienTongHop
-- Description: Check if all specialist appointments in visit are completed
-- Parameters:
--   @MaDot: Visit ID (NVARCHAR(20) - format: DOT + YYYYMMDDHHMMSS)
-- Returns:
--   TongCK: Total specialist appointments
--   DaKham: Completed appointments
--   SanSangTongHop: 1 if ready for summary, 0 otherwise
-- Requirements: 7.2, 7.3
-- Note: Only counts appointments with LoaiLich = 'ChiDinhCK' and excludes Hủy/Dời lịch
-- =============================================
CREATE OR ALTER PROCEDURE sp_KiemTraDieuKienTongHop
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TongCK INT;
    DECLARE @DaKham INT;
    DECLARE @SanSangTongHop BIT;
    
    -- Count total CK appointments
    SELECT @TongCK = COUNT(*)
    FROM LichKham
    WHERE MaDot = @MaDot AND LoaiLich = N'ChiDinhCK';
    
    -- Count completed CK appointments
    SELECT @DaKham = COUNT(*)
    FROM LichKham
    WHERE MaDot = @MaDot 
      AND LoaiLich = N'ChiDinhCK' 
      AND TrangThai = N'Đã khám';
    
    -- Check if ready for summary
    IF @TongCK > 0 AND @DaKham = @TongCK
        SET @SanSangTongHop = 1;
    ELSE
        SET @SanSangTongHop = 0;
    
    -- Return result
    SELECT 
        @TongCK AS TongCK,
        @DaKham AS DaKham,
        @SanSangTongHop AS SanSangTongHop;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_KiemTraDieuKienTongHop';
GO

-- =============================================
-- Stored Procedure: sp_GetKetQuaCKTrongDot
-- Description: Get all CK results for summary display
-- Parameters:
--   @MaDot: Visit ID (NVARCHAR(20) - format: DOT + YYYYMMDDHHMMSS)
-- Returns:
--   List of specialist examination results
-- Requirements: 7.2
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetKetQuaCKTrongDot
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT
        ck.TenCK,
        bs.TenBS,
        pk.ChanDoan,
        pk.GhiChu,
        pk.TrieuChung,
        lk.TrangThai,
        lk.NgayKham
    FROM LichKham lk
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN PhieuKham pk ON pk.MaLich = lk.MaLich
    WHERE lk.MaDot = @MaDot AND lk.LoaiLich = N'ChiDinhCK'
    ORDER BY lk.NgayKham;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetKetQuaCKTrongDot';
GO

-- =============================================
-- Stored Procedure: sp_LapPhieuTongHop
-- Description: Create summary report after all specialist examinations complete
-- Parameters:
--   @MaDot: Visit ID (NVARCHAR(20) - format: DOT + YYYYMMDDHHMMSS)
--   @KetLuan: Final conclusion
--   @LoiDan: Medical advice
--   @NguoiThucHien: User who performed the action
-- Returns:
--   KetQua: 1 (success), 0 (error)
-- Requirements: 7.1, 7.2, 7.3, 7.8, 7.9
-- =============================================
CREATE OR ALTER PROCEDURE sp_LapPhieuTongHop
    @MaDot NVARCHAR(20),
    @KetLuan NVARCHAR(1000),
    @LoiDan NVARCHAR(500),
    @NguoiThucHien NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if all specialist appointments (ChiDinhCK) are done
        -- Note: KhamChuanDoan (diagnostic) is not required to be completed
        DECLARE @TongCK INT, @DaKham INT;
        
        SELECT @TongCK = COUNT(*)
        FROM LichKham
        WHERE MaDot = @MaDot AND LoaiLich = N'ChiDinhCK';
        
        SELECT @DaKham = COUNT(*)
        FROM LichKham
        WHERE MaDot = @MaDot 
          AND LoaiLich = N'ChiDinhCK' 
          AND TrangThai = N'Đã khám';
        
        IF @TongCK = 0
        BEGIN
            SELECT 0 AS KetQua, N'không có lịch chuyên khoa nào trong đợt này.' AS ThongBao;
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @DaKham < @TongCK
        BEGIN
            DECLARE @ConLai INT = @TongCK - @DaKham;
            SELECT 0 AS KetQua, 
                   N'Chưa thể lập phiếu tổng hợp. Còn ' + CAST(@ConLai AS NVARCHAR) + N' CK chưa hoàn thành.' AS ThongBao;
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Check if summary report already exists (prevent duplicate creation)
        DECLARE @ExistingMaPK INT;
        SELECT @ExistingMaPK = pk.MaPK
        FROM PhieuKham pk
        INNER JOIN LichKham lk ON pk.MaLich = lk.MaLich
        WHERE lk.MaDot = @MaDot AND lk.LoaiLich = N'KhamChuanDoan' AND pk.KetLuan IS NOT NULL;
        
        IF @ExistingMaPK IS NOT NULL
        BEGIN
            -- Summary already exists - only allow update if within 24 hours
            DECLARE @NgayTao DATETIME;
            SELECT @NgayTao = pk.NgayTao
            FROM PhieuKham pk
            WHERE pk.MaPK = @ExistingMaPK;
            
            IF DATEDIFF(HOUR, @NgayTao, GETDATE()) >= 24
            BEGIN
                SELECT 0 AS KetQua, N'Không thể sửa phiếu tổng hợp. Đã quá 24 giờ kể từ lần lập phiếu.' AS ThongBao;
                ROLLBACK TRANSACTION;
                RETURN;
            END
        END
        
        -- Update PhieuKham of KhamChuanDoan with conclusion and NgayTao
        UPDATE pk
        SET pk.KetLuan = @KetLuan,
            pk.LoiDan = @LoiDan,
            pk.NgayTao = CASE WHEN pk.NgayTao IS NULL THEN GETDATE() ELSE pk.NgayTao END
        FROM PhieuKham pk
        INNER JOIN LichKham lk ON pk.MaLich = lk.MaLich
        WHERE lk.MaDot = @MaDot AND lk.LoaiLich = N'KhamChuanDoan';
        
        -- Update all LichKham (specialist appointments AND diagnostic appointment) status to 'Đa khám'
        UPDATE LichKham
        SET TrangThai = N'Đa khám'
        WHERE MaDot = @MaDot AND TrangThai = N'Chờ khám';
        
        -- Update DotKham status to 'Hoàn tất'
        UPDATE DotKham
        SET TrangThai = N'Hoàn tất'
        WHERE MaDot = @MaDot;
        
        COMMIT TRANSACTION;
        
        SELECT 1 AS KetQua, N'Đã lập phiếu tổng hợp thành công. Đợt khám đã hoàn tất.' AS ThongBao;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        SELECT 0 AS KetQua, N'Lỗi: ' + @ErrorMsg AS ThongBao;
    END CATCH
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_LapPhieuTongHop';
GO

-- =============================================
-- Stored Procedure: sp_GetMaPKChuanDoan
-- Description: Get MaPK of diagnostic examination in a visit
-- Parameters:
--   @MaDot: Visit ID (NVARCHAR(20) - format: DOT + YYYYMMDDHHMMSS)
-- Returns:
--   MaPK: Examination record ID
-- Requirements: 7.4
-- Note: Used by frmPhieuKham_Tab3 to open frmDonThuoc for diagnostic doctor
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetMaPKChuanDoan
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT pk.MaPK
    FROM PhieuKham pk
    INNER JOIN LichKham lk ON pk.MaLich = lk.MaLich
    WHERE lk.MaDot = @MaDot AND lk.LoaiLich = N'KhamChuanDoan';
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetMaPKChuanDoan';
GO

-- =============================================
-- Stored Procedure: sp_GetLichSuKham_ChoBacSi
-- Description: Get patient medical history for doctor (only completed visits, not current visit)
-- Parameters:
--   @MaBN: Patient ID
--   @MaDotHienTai: Current visit ID to exclude (optional)
-- Returns:
--   List of completed medical visits
-- Requirements: 2.9
-- Note: Only returns completed visits (TrangThai = 'Hoàn tất'), excludes current visit
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetLichSuKham_ChoBacSi
    @MaBN INT,
    @MaDotHienTai NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        dk.MaDot,
        dk.LoaiDot,
        dk.NgayTao,
        lk.MaLich,
        lk.NgayKham,
        lk.LoaiLich,
        bs.TenBS,
        bs.MaBS,
        ck.TenCK,
        pk.TrieuChung,
        pk.ChanDoan,
        pk.GhiChu,
        pk.KetLuan,
        pk.LoiDan
    FROM DotKham dk
    INNER JOIN LichKham lk ON dk.MaDot = lk.MaDot
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN PhieuKham pk ON lk.MaLich = pk.MaLich
    WHERE dk.MaBN = @MaBN
      AND dk.TrangThai = N'Hoàn tất'
      AND (@MaDotHienTai IS NULL OR dk.MaDot != @MaDotHienTai)
    ORDER BY dk.NgayTao DESC, lk.NgayKham DESC;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetLichSuKham_ChoBacSi';
GO

-- =============================================
-- Stored Procedure: sp_GetLichCKTrongDot
-- Description: Get all specialist appointments in visit with details
-- Parameters:
--   @MaDot: Visit ID
-- Returns:
--   List of specialist appointments with doctor and specialty info
-- Requirements: 13.6
-- Note: Returns all specialist appointments (LoaiLich = 'ChiDinhCK') with latest status update time
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetLichCKTrongDot
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get all specialist appointments in the visit with details
    SELECT 
        lk.MaLich,
        lk.MaDot,
        lk.NgayKham,
        lk.TrangThai,
        lk.LoaiLich,
        bs.MaBS,
        bs.TenBS,
        bs.SoPhong,
        ck.MaCK,
        ck.TenCK,
        pk.MaPK,
        pk.TrieuChung,
        pk.ChanDoan,
        pk.GhiChu,
        -- Get the latest status update time from LichSuTrangThai
        (
            SELECT TOP 1 ThoiGian
            FROM LichSuTrangThai
            WHERE MaLich = lk.MaLich
            ORDER BY ThoiGian DESC
        ) AS CapNhatLuc
    FROM LichKham lk
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    LEFT JOIN PhieuKham pk ON lk.MaLich = pk.MaLich
    WHERE lk.MaDot = @MaDot
      AND lk.LoaiLich = N'ChiDinhCK'
    ORDER BY lk.NgayKham ASC, ck.TenCK ASC;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetLichCKTrongDot';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - QT2 WORKFLOW MODULE';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 8 stored procedures:';
PRINT N'   • sp_ChiDinhChuyenKhoa - Chỉ định chuyên khoa (tự động hoặc thủ công)';
PRINT N'   • sp_GetTheoDoiCK - Lấy danh sách theo dõi chuyên khoa';
PRINT N'   • sp_KiemTraDieuKienTongHop - Kiểm tra điều kiện lập phiếu tổng hợp';
PRINT N'   • sp_GetKetQuaCKTrongDot - Lấy kết quả tất cả CK trong đợt';
PRINT N'   • sp_LapPhieuTongHop - Lập phiếu tổng hợp (BS Chuẩn Đoán)';
PRINT N'   • sp_GetMaPKChuanDoan - Lấy MaPK của phiếu khám chuẩn đoán';
PRINT N'   • sp_GetLichSuKham_ChoBacSi - Lấy lịch sử khám cho bác sĩ xem';
PRINT N'   • sp_GetLichCKTrongDot - Lấy tất cả lịch CK trong đợt với thông tin đầy đủ';
PRINT N'';
GO
-- =============================================
-- Stored Procedure: sp_GetPhieuKhamTongHop
-- Description: Get summary report info (NgayTao for 24h lock check)
-- Parameters:
--   @MaDot: Visit ID
-- Returns:
--   NgayTao of summary report
-- Requirements: 7.1, 7.2, 7.3
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetPhieuKhamTongHop
    @MaDot NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        pk.MaPK,
        pk.KetLuan,
        pk.LoiDan,
        pk.NgayTao
    FROM PhieuKham pk
    INNER JOIN LichKham lk ON pk.MaLich = lk.MaLich
    WHERE lk.MaDot = @MaDot AND lk.LoaiLich = N'KhamChuanDoan';
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetPhieuKhamTongHop';
GO


