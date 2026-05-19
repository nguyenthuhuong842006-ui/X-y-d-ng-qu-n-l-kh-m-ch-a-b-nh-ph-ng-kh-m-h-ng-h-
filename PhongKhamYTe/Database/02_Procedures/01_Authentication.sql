-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Module: Authentication
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_DangNhap', 'P') IS NOT NULL DROP PROCEDURE sp_DangNhap;
IF OBJECT_ID('sp_DoiMatKhau', 'P') IS NOT NULL DROP PROCEDURE sp_DoiMatKhau;
IF OBJECT_ID('sp_KhoaTaiKhoan', 'P') IS NOT NULL DROP PROCEDURE sp_KhoaTaiKhoan;
IF OBJECT_ID('sp_MoKhoaTaiKhoan', 'P') IS NOT NULL DROP PROCEDURE sp_MoKhoaTaiKhoan;
GO

-- =============================================
-- Stored Procedure: sp_DangNhap
-- Description: Authenticate user login with account locking mechanism
-- Parameters:
--   @TenDangNhap: Username
--   @MatKhau: Password (SHA-256 hash)
-- Returns:
--   KetQua: 1 (success), -1 (not exist), -2 (locked), -3 (wrong password)
--   MaTK, VaiTro, TenNhanVien, MaNhanVien, LoaiBacSi (if success)
-- Requirements: 1.1, 1.2, 1.3
-- =============================================
CREATE OR ALTER PROCEDURE sp_DangNhap
    @TenDangNhap NVARCHAR(50),
    @MatKhau NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaTK INT;
    DECLARE @MatKhauDB NVARCHAR(255);
    DECLARE @VaiTro NVARCHAR(20);
    DECLARE @TrangThai NVARCHAR(20);
    DECLARE @SoLanSaiMatKhau INT;
    DECLARE @ThoiGianKhoa DATETIME;
    DECLARE @TenNhanVien NVARCHAR(100);
    DECLARE @MaNhanVien NVARCHAR(10);
    DECLARE @LoaiBacSi NVARCHAR(20);
    
    -- Check if account exists
    SELECT 
        @MaTK = MaTK,
        @MatKhauDB = MatKhau,
        @VaiTro = VaiTro,
        @TrangThai = TrangThai,
        @SoLanSaiMatKhau = SoLanSaiMatKhau,
        @ThoiGianKhoa = ThoiGianKhoa
    FROM TaiKhoan
    WHERE TenDangNhap = @TenDangNhap;
    
    -- Account does not exist
    IF @MaTK IS NULL
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Tài khoản không tồn tại' AS ThongBao,
            NULL AS MaTK,
            NULL AS VaiTro,
            NULL AS TenNhanVien,
            NULL AS MaNhanVien,
            NULL AS LoaiBacSi;
        RETURN;
    END
    
    -- Check if account is permanently locked (15 failed attempts)
    IF @SoLanSaiMatKhau >= 15
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Tài khoản đã bị khóa vĩnh viễn. Vui lòng liên hệ quản trị viên.' AS ThongBao,
            NULL AS MaTK,
            NULL AS VaiTro,
            NULL AS TenNhanVien,
            NULL AS MaNhanVien,
            NULL AS LoaiBacSi;
        RETURN;
    END
    
    -- Check if account is temporarily locked (30 seconds after 5 consecutive failures)
    IF @ThoiGianKhoa IS NOT NULL AND DATEDIFF(SECOND, @ThoiGianKhoa, GETDATE()) < 30
    BEGIN
        DECLARE @SecondsRemaining INT = 30 - DATEDIFF(SECOND, @ThoiGianKhoa, GETDATE());
        SELECT 
            -2 AS KetQua,
            N'Tài khoản tạm thời bị khóa. Vui lòng thử lại sau ' + CAST(@SecondsRemaining AS NVARCHAR(10)) + N' giây.' AS ThongBao,
            NULL AS MaTK,
            NULL AS VaiTro,
            NULL AS TenNhanVien,
            NULL AS MaNhanVien,
            NULL AS LoaiBacSi;
        RETURN;
    END
    
    -- Check if account is inactive
    IF @TrangThai != N'Hoạt động'
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Tài khoản đã bị vô hiệu hóa. Vui lòng liên hệ quản trị viên.' AS ThongBao,
            NULL AS MaTK,
            NULL AS VaiTro,
            NULL AS TenNhanVien,
            NULL AS MaNhanVien,
            NULL AS LoaiBacSi;
        RETURN;
    END
    
    -- Verify password
    IF @MatKhau = @MatKhauDB
    BEGIN
        -- Login successful - reset failed attempts and unlock
        UPDATE TaiKhoan
        SET SoLanSaiMatKhau = 0,
            ThoiGianKhoa = NULL
        WHERE MaTK = @MaTK;
        
        -- Get employee information based on role
        IF @VaiTro = N'BacSi'
        BEGIN
            SELECT 
                @TenNhanVien = TenBS,
                @MaNhanVien = MaBS,
                @LoaiBacSi = LoaiBacSi
            FROM BacSi
            WHERE MaTK = @MaTK;
        END
        ELSE IF @VaiTro = N'LeTan'
        BEGIN
            SELECT 
                @TenNhanVien = TenLT,
                @MaNhanVien = MaLT
            FROM LeTan
            WHERE MaTK = @MaTK;
            
            SET @LoaiBacSi = NULL;
        END
        ELSE IF @VaiTro = N'QuanLy'
        BEGIN
            SELECT 
                @TenNhanVien = TenQL,
                @MaNhanVien = MaQL
            FROM QuanLy
            WHERE MaTK = @MaTK;
            
            SET @LoaiBacSi = NULL;
        END
        
        -- Return success
        SELECT 
            1 AS KetQua,
            N'Đăng nhập thành công' AS ThongBao,
            @MaTK AS MaTK,
            @VaiTro AS VaiTro,
            @TenNhanVien AS TenNhanVien,
            @MaNhanVien AS MaNhanVien,
            @LoaiBacSi AS LoaiBacSi;
    END
    ELSE
    BEGIN
        -- Wrong password - increment failed attempts
        DECLARE @NewSoLanSai INT = @SoLanSaiMatKhau + 1;
        DECLARE @NewThoiGianKhoa DATETIME = NULL;
        
        -- Lock account temporarily after 5 consecutive failures
        IF @NewSoLanSai % 5 = 0 AND @NewSoLanSai < 15
        BEGIN
            SET @NewThoiGianKhoa = GETDATE();
        END
        
        UPDATE TaiKhoan
        SET SoLanSaiMatKhau = @NewSoLanSai,
            ThoiGianKhoa = @NewThoiGianKhoa
        WHERE MaTK = @MaTK;
        
        -- Return error message
        DECLARE @ThongBaoLoi NVARCHAR(500);
        
        IF @NewSoLanSai >= 15
        BEGIN
            SET @ThongBaoLoi = N'Mật khẩu không đúng. Tài khoản đã bị khóa vĩnh viễn sau 15 lần đăng nhập sai.';
        END
        ELSE IF @NewThoiGianKhoa IS NOT NULL
        BEGIN
            SET @ThongBaoLoi = N'Mật khẩu không đúng. Tài khoản tạm thời bị khóa 30 giây sau ' + CAST(@NewSoLanSai AS NVARCHAR(10)) + N' lần đăng nhập sai.';
        END
        ELSE
        BEGIN
            DECLARE @ConLai INT = 15 - @NewSoLanSai;
            SET @ThongBaoLoi = N'Mật khẩu không đúng. Còn ' + CAST(@ConLai AS NVARCHAR(10)) + N' lần thử trước khi tài khoản bị khóa vĩnh viễn.';
        END
        
        SELECT 
            -3 AS KetQua,
            @ThongBaoLoi AS ThongBao,
            NULL AS MaTK,
            NULL AS VaiTro,
            NULL AS TenNhanVien,
            NULL AS MaNhanVien,
            NULL AS LoaiBacSi;
    END
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_DangNhap';
GO

-- =============================================
-- Stored Procedure: sp_DoiMatKhau
-- Description: Change user password
-- Parameters:
--   @MaTK: User account ID
--   @MatKhauCu: Old password (SHA-256 hash)
--   @MatKhauMoi: New password (SHA-256 hash)
-- Returns:
--   KetQua: 1 (success), -1 (wrong old password), -2 (same as old password)
-- Requirements: 1.6, 1.11
-- =============================================
CREATE OR ALTER PROCEDURE sp_DoiMatKhau
    @MaTK INT,
    @MatKhauCu NVARCHAR(255),
    @MatKhauMoi NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MatKhauDB NVARCHAR(255);
    
    -- Get current password
    SELECT @MatKhauDB = MatKhau
    FROM TaiKhoan
    WHERE MaTK = @MaTK;
    
    -- Verify old password
    IF @MatKhauCu != @MatKhauDB
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Mật khẩu cũ không đúng' AS ThongBao;
        RETURN;
    END
    
    -- Check if new password is same as old password
    IF @MatKhauMoi = @MatKhauDB
    BEGIN
        SELECT 
            -2 AS KetQua,
            N'Mật khẩu mới phải khác mật khẩu cũ' AS ThongBao;
        RETURN;
    END
    
    -- Update password and reset failed attempts
    UPDATE TaiKhoan
    SET MatKhau = @MatKhauMoi,
        SoLanSaiMatKhau = 0,
        ThoiGianKhoa = NULL
    WHERE MaTK = @MaTK;
    
    SELECT 
        1 AS KetQua,
        N'Đổi mật khẩu thành công' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_DoiMatKhau';
GO

-- =============================================
-- Stored Procedure: sp_KhoaTaiKhoan
-- Description: Lock user account (Admin only)
-- Parameters:
--   @MaTK: User account ID to lock
-- Returns:
--   KetQua: 1 (success), -1 (account not found)
-- Requirements: 1.14
-- =============================================
CREATE OR ALTER PROCEDURE sp_KhoaTaiKhoan
    @MaTK INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if account exists
    IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE MaTK = @MaTK)
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Tài khoản không tồn tại' AS ThongBao;
        RETURN;
    END
    
    -- Lock account
    UPDATE TaiKhoan
    SET TrangThai = N'Ngừng hoạt động'
    WHERE MaTK = @MaTK;
    
    SELECT 
        1 AS KetQua,
        N'Đã khóa tài khoản thành công' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_KhoaTaiKhoan';
GO

-- =============================================
-- Stored Procedure: sp_MoKhoaTaiKhoan
-- Description: Unlock user account (Admin only)
-- Parameters:
--   @MaTK: User account ID to unlock
-- Returns:
--   KetQua: 1 (success), -1 (account not found)
-- Requirements: 1.14
-- =============================================
CREATE OR ALTER PROCEDURE sp_MoKhoaTaiKhoan
    @MaTK INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if account exists
    IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE MaTK = @MaTK)
    BEGIN
        SELECT 
            -1 AS KetQua,
            N'Tài khoản không tồn tại' AS ThongBao;
        RETURN;
    END
    
    -- Unlock account and reset failed attempts
    UPDATE TaiKhoan
    SET TrangThai = N'Hoạt động',
        SoLanSaiMatKhau = 0,
        ThoiGianKhoa = NULL
    WHERE MaTK = @MaTK;
    
    SELECT 
        1 AS KetQua,
        N'Đã mở khóa tài khoản thành công' AS ThongBao;
END
GO

PRINT N'✅ Đã tạo stored procedure: sp_MoKhoaTaiKhoan';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - AUTHENTICATION MODULE';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'Đã tạo 4 stored procedures:';
PRINT N'   • sp_DangNhap - Xác thực đăng nhập với cơ chế khóa tài khoản';
PRINT N'   • sp_DoiMatKhau - Đổi mật khẩu người dùng';
PRINT N'   • sp_KhoaTaiKhoan - Khóa tài khoản (chỉ Quản lý)';
PRINT N'   • sp_MoKhoaTaiKhoan - Mở khóa tài khoản (chỉ Quản lý)';
PRINT N'';
GO
