-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Module: Staff Management
-- Version: 1.0
-- Date: 2026-04-29
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing procedures
-- =============================================
IF OBJECT_ID('sp_ThemBacSi_Full', 'P') IS NOT NULL DROP PROCEDURE sp_ThemBacSi_Full;
IF OBJECT_ID('sp_SuaBacSi', 'P') IS NOT NULL DROP PROCEDURE sp_SuaBacSi;
IF OBJECT_ID('sp_XoaMem_BacSi', 'P') IS NOT NULL DROP PROCEDURE sp_XoaMem_BacSi;
IF OBJECT_ID('sp_KhoiPhuc_BacSi', 'P') IS NOT NULL DROP PROCEDURE sp_KhoiPhuc_BacSi;
IF OBJECT_ID('sp_GetAllBacSi', 'P') IS NOT NULL DROP PROCEDURE sp_GetAllBacSi;
IF OBJECT_ID('sp_ThemLeTan_Full', 'P') IS NOT NULL DROP PROCEDURE sp_ThemLeTan_Full;
IF OBJECT_ID('sp_SuaLeTan', 'P') IS NOT NULL DROP PROCEDURE sp_SuaLeTan;
IF OBJECT_ID('sp_XoaMem_LeTan', 'P') IS NOT NULL DROP PROCEDURE sp_XoaMem_LeTan;
IF OBJECT_ID('sp_KhoiPhuc_LeTan', 'P') IS NOT NULL DROP PROCEDURE sp_KhoiPhuc_LeTan;
IF OBJECT_ID('sp_GetAllLeTan', 'P') IS NOT NULL DROP PROCEDURE sp_GetAllLeTan;
IF OBJECT_ID('sp_TaoTaiKhoan_QuanLy', 'P') IS NOT NULL DROP PROCEDURE sp_TaoTaiKhoan_QuanLy;
IF OBJECT_ID('sp_GetHieuSuat_BacSi', 'P') IS NOT NULL DROP PROCEDURE sp_GetHieuSuat_BacSi;
IF OBJECT_ID('sp_GetProfile', 'P') IS NOT NULL DROP PROCEDURE sp_GetProfile;
IF OBJECT_ID('sp_GetAllQuanLy', 'P') IS NOT NULL DROP PROCEDURE sp_GetAllQuanLy;
IF OBJECT_ID('sp_XoaMem_QuanLy', 'P') IS NOT NULL DROP PROCEDURE sp_XoaMem_QuanLy;
IF OBJECT_ID('sp_KhoiPhuc_QuanLy', 'P') IS NOT NULL DROP PROCEDURE sp_KhoiPhuc_QuanLy;
GO

-- =============================================
-- TASK 22.1: Nhóm Quản Lý Nhân Sự - Bác Sĩ
-- sp_ThemBacSi_Full, sp_SuaBacSi, sp_XoaMem_BacSi, sp_KhoiPhuc_BacSi, sp_GetAllBacSi
-- Requirements: 9.5, 9.6, 9.7, 9.8
-- =============================================
CREATE OR ALTER PROCEDURE sp_ThemBacSi_Full
    @TenDangNhap NVARCHAR(50),
    @MatKhau     NVARCHAR(255),
    @TenBS       NVARCHAR(100),
    @MaCK        INT,
    @LoaiBacSi   NVARCHAR(20),
    @SoPhong     NVARCHAR(10),
    @GioiTinh    NVARCHAR(5),
    @SoDT        VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Kiểm tra tên đăng nhập đã tồn tại (Requirement 9.6, BR-42)
        IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap)
        BEGIN
            SELECT -1 AS KetQua, N'Tên đăng nhập đã tồn tại trong hệ thống.' AS ThongBao;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Tạo TaiKhoan (Requirement 9.5, BR-43)
        INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, TrangThai, SoLanSaiMatKhau)
        VALUES (@TenDangNhap, @MatKhau, N'BacSi', N'Hoạt động', 0);

        DECLARE @MaTK INT = SCOPE_IDENTITY();
        DECLARE @MaBS NVARCHAR(10) = 'BS' + RIGHT('000' + CAST(@MaTK AS NVARCHAR), 3);

        -- Tạo BacSi (Requirement 9.5, BR-43)
        INSERT INTO BacSi (MaBS, MaTK, TenBS, MaCK, LoaiBacSi, SoPhong, GioiTinh, SoDienThoai)
        VALUES (@MaBS, @MaTK, @TenBS, @MaCK, @LoaiBacSi, @SoPhong, @GioiTinh, @SoDT);

        COMMIT TRANSACTION;
        SELECT 1 AS KetQua, N'Thêm bác sĩ thành công.' AS ThongBao, @MaBS AS MaBS, @MaTK AS MaTK;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT -1 AS KetQua, ERROR_MESSAGE() AS ThongBao;
    END CATCH
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_ThemBacSi_Full';
GO

-- =============================================
-- Stored Procedure: sp_SuaBacSi
-- Description: Cập nhật thông tin bác sĩ (không sửa MaBS, MaTK)
-- Parameters:
--   @MaBS: Mã bác sĩ cần cập nhật
--   @TenBS: Họ tên mới
--   @MaCK: Mã chuyên khoa mới
--   @LoaiBacSi: Loại bác sĩ mới
--   @SoPhong: Số phòng mới
--   @GioiTinh: Giới tính mới
--   @SoDT: Số điện thoại mới
-- Returns:
--   KetQua: 1 (thành công), -1 (không tìm thấy)
--   ThongBao: Thông báo kết quả
-- Requirements: 9.7
-- =============================================
CREATE OR ALTER PROCEDURE sp_SuaBacSi
    @MaBS      NVARCHAR(10),
    @TenBS     NVARCHAR(100),
    @MaCK      INT,
    @LoaiBacSi NVARCHAR(20),
    @SoPhong   NVARCHAR(10),
    @GioiTinh  NVARCHAR(5),
    @SoDT      VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra bác sĩ tồn tại
    IF NOT EXISTS (SELECT 1 FROM BacSi WHERE MaBS = @MaBS)
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy bác sĩ.' AS ThongBao;
        RETURN;
    END

    UPDATE BacSi
    SET TenBS       = @TenBS,
        MaCK        = @MaCK,
        LoaiBacSi   = @LoaiBacSi,
        SoPhong     = @SoPhong,
        GioiTinh    = @GioiTinh,
        SoDienThoai = @SoDT
    WHERE MaBS = @MaBS;

    SELECT 1 AS KetQua, N'Cập nhật thông tin bác sĩ thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_SuaBacSi';
GO

-- =============================================
-- Stored Procedure: sp_XoaMem_BacSi
-- Description: Đánh dấu TrangThai TaiKhoan='Ngừng hoạt động' (xóa mềm)
--              Không xóa vĩnh viễn khỏi database (BR-44)
-- Parameters:
--   @MaBS: Mã bác sĩ cần xóa mềm
-- Returns:
--   KetQua: 1 (thành công), -1 (không tìm thấy)
--   ThongBao: Thông báo kết quả
-- Requirements: 9.8, BR-44
-- =============================================
CREATE OR ALTER PROCEDURE sp_XoaMem_BacSi
    @MaBS NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTK INT;
    SELECT @MaTK = MaTK FROM BacSi WHERE MaBS = @MaBS;

    IF @MaTK IS NULL
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy bác sĩ.' AS ThongBao;
        RETURN;
    END

    -- Xóa mềm: đánh dấu TrangThai='Ngừng hoạt động' (Requirement 9.8, BR-44)
    UPDATE TaiKhoan
    SET TrangThai = N'Ngừng hoạt động'
    WHERE MaTK = @MaTK;

    SELECT 1 AS KetQua, N'Đã xóa mềm bác sĩ thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_XoaMem_BacSi';
GO

-- =============================================
-- Stored Procedure: sp_KhoiPhuc_BacSi
-- Description: Khôi phục bác sĩ đã ngừng hoạt động
-- Parameters:
--   @MaBS: Mã bác sĩ cần khôi phục
-- Returns:
--   KetQua: 1 (thành công), -1 (không tìm thấy)
--   ThongBao: Thông báo kết quả
-- Requirements: 9.9, BR-45
-- =============================================
CREATE OR ALTER PROCEDURE sp_KhoiPhuc_BacSi
    @MaBS NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTK INT;
    SELECT @MaTK = MaTK FROM BacSi WHERE MaBS = @MaBS;

    IF @MaTK IS NULL
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy bác sĩ.' AS ThongBao;
        RETURN;
    END

    -- Khôi phục: đánh dấu TrangThai='Hoạt động' (Requirement 9.9, BR-45)
    UPDATE TaiKhoan
    SET TrangThai = N'Hoạt động'
    WHERE MaTK = @MaTK;

    SELECT 1 AS KetQua, N'Đã khôi phục bác sĩ thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_KhoiPhuc_BacSi';
GO

-- =============================================
-- Stored Procedure: sp_GetAllBacSi
-- Description: Lấy danh sách tất cả bác sĩ với filter
-- Parameters:
--   @MaCK: Mã chuyên khoa (NULL = tất cả)
--   @LoaiBacSi: Loại bác sĩ (NULL = tất cả)
--   @GioiTinh: Giới tính (NULL = tất cả)
--   @TrangThai: Trạng thái (NULL = tất cả)
-- Returns:
--   Danh sách bác sĩ với thông tin đầy đủ
-- Requirements: 9.16
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetAllBacSi
    @MaCK       INT = NULL,
    @LoaiBacSi  NVARCHAR(20) = NULL,
    @GioiTinh   NVARCHAR(5) = NULL,
    @TrangThai  NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        bs.MaBS,
        bs.TenBS,
        bs.MaCK,
        ck.TenCK AS ChuyenKhoa,
        bs.LoaiBacSi,
        bs.SoPhong,
        bs.GioiTinh,
        bs.SoDienThoai,
        tk.TrangThai,
        tk.TenDangNhap,
        tk.MaTK
    FROM BacSi bs
    INNER JOIN TaiKhoan tk ON bs.MaTK = tk.MaTK
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE (@MaCK IS NULL OR bs.MaCK = @MaCK)
      AND (@LoaiBacSi IS NULL OR bs.LoaiBacSi = @LoaiBacSi)
      AND (@GioiTinh IS NULL OR bs.GioiTinh = @GioiTinh)
      AND (@TrangThai IS NULL OR tk.TrangThai = @TrangThai)
    ORDER BY tk.TrangThai DESC, bs.TenBS ASC;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetAllBacSi';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - TASK 22.1 (NHÓM QUẢN LÝ BÁC SĨ)';
PRINT N'   • sp_ThemBacSi_Full   - Tạo TaiKhoan + BacSi trong 1 transaction';
PRINT N'   • sp_SuaBacSi         - Cập nhật thông tin bác sĩ';
PRINT N'   • sp_XoaMem_BacSi     - Xóa mềm bác sĩ (đánh dấu Ngừng hoạt động)';
PRINT N'   • sp_KhoiPhuc_BacSi   - Khôi phục bác sĩ đã ngừng hoạt động';
PRINT N'   • sp_GetAllBacSi      - Lấy danh sách bác sĩ với filter';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
GO

-- =============================================
-- TASK 22.3: Nhóm Quản Lý Nhân Sự - Lễ Tân
-- sp_ThemLeTan_Full, sp_SuaLeTan, sp_XoaMem_LeTan, sp_KhoiPhuc_LeTan, sp_GetAllLeTan
-- Requirements: 9.5, 9.6, 9.7, 9.8
-- =============================================

-- Drop existing procedures - Nhóm Quản Lý Lễ Tân (Task 22.3)
-- =============================================
IF OBJECT_ID('sp_ThemLeTan_Full', 'P') IS NOT NULL DROP PROCEDURE sp_ThemLeTan_Full;
IF OBJECT_ID('sp_SuaLeTan', 'P') IS NOT NULL DROP PROCEDURE sp_SuaLeTan;
IF OBJECT_ID('sp_XoaMem_LeTan', 'P') IS NOT NULL DROP PROCEDURE sp_XoaMem_LeTan;
IF OBJECT_ID('sp_KhoiPhuc_LeTan', 'P') IS NOT NULL DROP PROCEDURE sp_KhoiPhuc_LeTan;
IF OBJECT_ID('sp_GetAllLeTan', 'P') IS NOT NULL DROP PROCEDURE sp_GetAllLeTan;
GO

-- =============================================
-- Stored Procedure: sp_ThemLeTan_Full
-- Description: Tạo TaiKhoan + LeTan trong 1 transaction
--              Kiểm tra TenDangNhap unique
-- Parameters:
--   @TenDangNhap: Tên đăng nhập (phải duy nhất)
--   @MatKhau: Mật khẩu đã hash SHA-256
--   @TenLT: Họ tên lễ tân
--   @SoDT: Số điện thoại
-- Returns:
--   KetQua: 1 (thành công), -1 (tên đăng nhập đã tồn tại)
--   ThongBao: Thông báo kết quả
--   MaLT: Mã lễ tân mới (khi thành công)
-- Requirements: 9.5, 9.6, BR-42, BR-43
-- =============================================
CREATE OR ALTER PROCEDURE sp_ThemLeTan_Full
    @TenDangNhap NVARCHAR(50),
    @MatKhau     NVARCHAR(255),
    @TenLT       NVARCHAR(100),
    @SoDT        VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Kiểm tra tên đăng nhập đã tồn tại (Requirement 9.6, BR-42)
        IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap)
        BEGIN
            SELECT -1 AS KetQua, N'Tên đăng nhập đã tồn tại trong hệ thống.' AS ThongBao;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Tạo TaiKhoan (Requirement 9.5, BR-43)
        INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, TrangThai, SoLanSaiMatKhau)
        VALUES (@TenDangNhap, @MatKhau, N'LeTan', N'Hoạt động', 0);

        DECLARE @MaTK INT = SCOPE_IDENTITY();
        DECLARE @MaLT NVARCHAR(10) = 'LT' + RIGHT('000' + CAST(@MaTK AS NVARCHAR), 3);

        -- Tạo LeTan (Requirement 9.5, BR-43)
        INSERT INTO LeTan (MaLT, MaTK, TenLT, SoDienThoai)
        VALUES (@MaLT, @MaTK, @TenLT, @SoDT);

        COMMIT TRANSACTION;
        SELECT 1 AS KetQua, N'Thêm lễ tân thành công.' AS ThongBao, @MaLT AS MaLT, @MaTK AS MaTK;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT -1 AS KetQua, ERROR_MESSAGE() AS ThongBao;
    END CATCH
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_ThemLeTan_Full';
GO

-- =============================================
-- Stored Procedure: sp_SuaLeTan
-- Description: Cập nhật thông tin lễ tân (không sửa MaLT, MaTK)
-- Parameters:
--   @MaLT: Mã lễ tân cần cập nhật
--   @TenLT: Họ tên mới
--   @SoDT: Số điện thoại mới
-- Returns:
--   KetQua: 1 (thành công), -1 (không tìm thấy)
--   ThongBao: Thông báo kết quả
-- Requirements: 9.7
-- =============================================
CREATE OR ALTER PROCEDURE sp_SuaLeTan
    @MaLT  NVARCHAR(10),
    @TenLT NVARCHAR(100),
    @SoDT  VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra lễ tân tồn tại
    IF NOT EXISTS (SELECT 1 FROM LeTan WHERE MaLT = @MaLT)
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy lễ tân.' AS ThongBao;
        RETURN;
    END

    UPDATE LeTan
    SET TenLT       = @TenLT,
        SoDienThoai = @SoDT
    WHERE MaLT = @MaLT;

    SELECT 1 AS KetQua, N'Cập nhật thông tin lễ tân thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_SuaLeTan';
GO

-- =============================================
-- Stored Procedure: sp_XoaMem_LeTan
-- Description: Đánh dấu TrangThai TaiKhoan='Ngừng hoạt động' (xóa mềm)
--              Không xóa vĩnh viễn khỏi database (BR-44)
-- Parameters:
--   @MaLT: Mã lễ tân cần xóa mềm
-- Returns:
--   KetQua: 1 (thành công), -1 (không tìm thấy)
--   ThongBao: Thông báo kết quả
-- Requirements: 9.8, BR-44
-- =============================================
CREATE OR ALTER PROCEDURE sp_XoaMem_LeTan
    @MaLT NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTK INT;
    SELECT @MaTK = MaTK FROM LeTan WHERE MaLT = @MaLT;

    IF @MaTK IS NULL
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy lễ tân.' AS ThongBao;
        RETURN;
    END

    -- Xóa mềm: đánh dấu TrangThai='Ngừng hoạt động' (Requirement 9.8, BR-44)
    UPDATE TaiKhoan
    SET TrangThai = N'Ngừng hoạt động'
    WHERE MaTK = @MaTK;

    SELECT 1 AS KetQua, N'Đã xóa mềm lễ tân thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_XoaMem_LeTan';
GO

-- =============================================
-- Stored Procedure: sp_KhoiPhuc_LeTan
-- Description: Khôi phục lễ tân đã ngừng hoạt động
-- Parameters:
--   @MaLT: Mã lễ tân cần khôi phục
-- Returns:
--   KetQua: 1 (thành công), -1 (không tìm thấy)
--   ThongBao: Thông báo kết quả
-- Requirements: 9.9, BR-45
-- =============================================
CREATE OR ALTER PROCEDURE sp_KhoiPhuc_LeTan
    @MaLT NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTK INT;
    SELECT @MaTK = MaTK FROM LeTan WHERE MaLT = @MaLT;

    IF @MaTK IS NULL
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy lễ tân.' AS ThongBao;
        RETURN;
    END

    -- Khôi phục: đánh dấu TrangThai='Hoạt động' (Requirement 9.9, BR-45)
    UPDATE TaiKhoan
    SET TrangThai = N'Hoạt động'
    WHERE MaTK = @MaTK;

    SELECT 1 AS KetQua, N'Đã khôi phục lễ tân thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_KhoiPhuc_LeTan';
GO

-- =============================================
-- Stored Procedure: sp_GetAllLeTan
-- Description: Lấy danh sách tất cả lễ tân với filter
-- Parameters:
--   @TrangThai: Trạng thái (NULL = tất cả)
-- Returns:
--   Danh sách lễ tân với thông tin đầy đủ
-- Requirements: 9.16
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetAllLeTan
    @TrangThai NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        lt.MaLT,
        lt.TenLT,
        lt.SoDienThoai,
        tk.TrangThai,
        tk.TenDangNhap,
        tk.MaTK
    FROM LeTan lt
    INNER JOIN TaiKhoan tk ON lt.MaTK = tk.MaTK
    WHERE (@TrangThai IS NULL OR tk.TrangThai = @TrangThai)
    ORDER BY tk.TrangThai DESC, lt.TenLT ASC;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetAllLeTan';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - TASK 22.3 (NHÓM QUẢN LÝ LỄ TÂN)';
PRINT N'   • sp_ThemLeTan_Full   - Tạo TaiKhoan + LeTan trong 1 transaction';
PRINT N'   • sp_SuaLeTan         - Cập nhật thông tin lễ tân';
PRINT N'   • sp_XoaMem_LeTan     - Xóa mềm lễ tân (đánh dấu Ngừng hoạt động)';
PRINT N'   • sp_KhoiPhuc_LeTan   - Khôi phục lễ tân đã ngừng hoạt động';
PRINT N'   • sp_GetAllLeTan      - Lấy danh sách lễ tân với filter';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
GO

-- =============================================
-- TASK 22.4: Nhóm Quản Lý Nhân Sự - Quản Lý & Profile & Hiệu Suất
-- sp_TaoTaiKhoan_QuanLy, sp_GetHieuSuat_BacSi, sp_GetProfile, sp_GetAllQuanLy
-- Requirements: 9.10, 9.11, 9.12, 9.14
-- =============================================

-- Drop existing procedures - Nhóm Quản Lý & Profile (Task 22.4)
-- =============================================
IF OBJECT_ID('sp_TaoTaiKhoan_QuanLy', 'P') IS NOT NULL DROP PROCEDURE sp_TaoTaiKhoan_QuanLy;
IF OBJECT_ID('sp_GetHieuSuat_BacSi', 'P') IS NOT NULL DROP PROCEDURE sp_GetHieuSuat_BacSi;
IF OBJECT_ID('sp_GetProfile', 'P') IS NOT NULL DROP PROCEDURE sp_GetProfile;
IF OBJECT_ID('sp_GetAllQuanLy', 'P') IS NOT NULL DROP PROCEDURE sp_GetAllQuanLy;
IF OBJECT_ID('sp_XoaMem_QuanLy', 'P') IS NOT NULL DROP PROCEDURE sp_XoaMem_QuanLy;
IF OBJECT_ID('sp_KhoiPhuc_QuanLy', 'P') IS NOT NULL DROP PROCEDURE sp_KhoiPhuc_QuanLy;
GO

-- =============================================
-- Stored Procedure: sp_TaoTaiKhoan_QuanLy
-- Description: Tạo TaiKhoan VaiTro='QuanLy' + QuanLy record trong 1 transaction
--              Với cảnh báo toàn quyền
-- Parameters:
--   @TenDangNhap: Tên đăng nhập (phải duy nhất)
--   @MatKhau: Mật khẩu đã hash SHA-256
--   @TenQL: Họ tên quản lý
--   @SoDT: Số điện thoại
-- Returns:
--   KetQua: 1 (thành công), -1 (tên đăng nhập đã tồn tại)
--   ThongBao: Thông báo kết quả
--   MaQL: Mã quản lý mới (khi thành công)
-- Requirements: 9.12, BR-42, BR-43
-- =============================================
CREATE OR ALTER PROCEDURE sp_TaoTaiKhoan_QuanLy
    @TenDangNhap NVARCHAR(50),
    @MatKhau     NVARCHAR(255),
    @TenQL       NVARCHAR(100),
    @SoDT        VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Kiểm tra tên đăng nhập đã tồn tại (Requirement 9.12, BR-42)
        IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap)
        BEGIN
            SELECT -1 AS KetQua, N'Tên đăng nhập đã tồn tại trong hệ thống.' AS ThongBao;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Tạo TaiKhoan (Requirement 9.12, BR-43)
        INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, TrangThai, SoLanSaiMatKhau)
        VALUES (@TenDangNhap, @MatKhau, N'QuanLy', N'Hoạt động', 0);

        DECLARE @MaTK INT = SCOPE_IDENTITY();
        DECLARE @MaQL NVARCHAR(10) = 'QL' + RIGHT('000' + CAST(@MaTK AS NVARCHAR), 3);

        -- Tạo QuanLy (Requirement 9.12, BR-43)
        INSERT INTO QuanLy (MaQL, MaTK, TenQL, SoDienThoai)
        VALUES (@MaQL, @MaTK, @TenQL, @SoDT);

        COMMIT TRANSACTION;
        SELECT 1 AS KetQua, N'Thêm quản lý thành công. ⚠️ Tài khoản này có toàn quyền hệ thống.' AS ThongBao, @MaQL AS MaQL, @MaTK AS MaTK;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT -1 AS KetQua, ERROR_MESSAGE() AS ThongBao;
    END CATCH
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_TaoTaiKhoan_QuanLy';
GO

-- =============================================
-- Stored Procedure: sp_GetHieuSuat_BacSi
-- Description: Thống kê hiệu suất làm việc của bác sĩ theo tháng
--              (tổng lịch, đã khám, hủy/vắng, tỷ lệ hoàn thành)
-- Parameters:
--   @MaBS: Mã bác sĩ
--   @Thang: Tháng (1-12)
--   @Nam: Năm (YYYY)
-- Returns:
--   Thống kê hiệu suất bác sĩ
-- Requirements: 9.10, 9.11
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetHieuSuat_BacSi
    @MaBS  NVARCHAR(10),
    @Thang INT,
    @Nam   INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Tổng lịch (không tính Dời lịch)
    DECLARE @TongLich INT;
    SELECT @TongLich = COUNT(*)
    FROM LichKham
    WHERE MaBS = @MaBS
      AND MONTH(NgayKham) = @Thang
      AND YEAR(NgayKham) = @Nam
      AND TrangThai != N'Dời lịch';

    -- Đã khám
    DECLARE @DaKham INT;
    SELECT @DaKham = COUNT(*)
    FROM LichKham
    WHERE MaBS = @MaBS
      AND MONTH(NgayKham) = @Thang
      AND YEAR(NgayKham) = @Nam
      AND TrangThai = N'Đã khám';

    -- Hủy/Vắng
    DECLARE @HuyVang INT;
    SELECT @HuyVang = COUNT(*)
    FROM LichKham
    WHERE MaBS = @MaBS
      AND MONTH(NgayKham) = @Thang
      AND YEAR(NgayKham) = @Nam
      AND TrangThai IN (N'Hủy', N'Không đến');

    -- Tỷ lệ hoàn thành
    DECLARE @TyLeHoanThanh DECIMAL(5,2);
    IF @TongLich > 0
        SET @TyLeHoanThanh = CAST(@DaKham AS DECIMAL(5,2)) / @TongLich * 100;
    ELSE
        SET @TyLeHoanThanh = 0;

    -- Trả về kết quả
    SELECT
        @MaBS AS MaBS,
        @Thang AS Thang,
        @Nam AS Nam,
        @TongLich AS TongLich,
        @DaKham AS DaKham,
        @HuyVang AS HuyVang,
        @TyLeHoanThanh AS TyLeHoanThanh;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetHieuSuat_BacSi';
GO

-- =============================================
-- Stored Procedure: sp_GetProfile
-- Description: Lấy thông tin profile theo MaTK
--              Dùng cho dropdown TopBar → "Xem profile"
-- Parameters:
--   @MaTK: Mã tài khoản
-- Returns:
--   Thông tin profile đầy đủ theo vai trò
-- Requirements: 9.14
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetProfile
    @MaTK INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @VaiTro NVARCHAR(20);
    SELECT @VaiTro = VaiTro FROM TaiKhoan WHERE MaTK = @MaTK;

    IF @VaiTro = N'BacSi'
    BEGIN
        SELECT
            tk.MaTK,
            tk.TenDangNhap,
            tk.VaiTro,
            tk.TrangThai,
            bs.MaBS AS MaNhanVien,
            bs.TenBS AS TenNhanVien,
            bs.SoDienThoai,
            ck.TenCK AS ChuyenKhoa,
            bs.LoaiBacSi,
            bs.SoPhong,
            bs.GioiTinh
        FROM TaiKhoan tk
        INNER JOIN BacSi bs ON tk.MaTK = bs.MaTK
        INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
        WHERE tk.MaTK = @MaTK;
    END
    ELSE IF @VaiTro = N'LeTan'
    BEGIN
        SELECT
            tk.MaTK,
            tk.TenDangNhap,
            tk.VaiTro,
            tk.TrangThai,
            lt.MaLT AS MaNhanVien,
            lt.TenLT AS TenNhanVien,
            lt.SoDienThoai,
            NULL AS ChuyenKhoa,
            NULL AS LoaiBacSi,
            NULL AS SoPhong,
            NULL AS GioiTinh
        FROM TaiKhoan tk
        INNER JOIN LeTan lt ON tk.MaTK = lt.MaTK
        WHERE tk.MaTK = @MaTK;
    END
    ELSE IF @VaiTro = N'QuanLy'
    BEGIN
        SELECT
            tk.MaTK,
            tk.TenDangNhap,
            tk.VaiTro,
            tk.TrangThai,
            ql.MaQL AS MaNhanVien,
            ql.TenQL AS TenNhanVien,
            ql.SoDienThoai,
            NULL AS ChuyenKhoa,
            NULL AS LoaiBacSi,
            NULL AS SoPhong,
            NULL AS GioiTinh
        FROM TaiKhoan tk
        INNER JOIN QuanLy ql ON tk.MaTK = ql.MaTK
        WHERE tk.MaTK = @MaTK;
    END
    ELSE
    BEGIN
        -- Tài khoản không thuộc vai trò nào
        SELECT
            tk.MaTK,
            tk.TenDangNhap,
            tk.VaiTro,
            tk.TrangThai,
            NULL AS MaNhanVien,
            NULL AS TenNhanVien,
            NULL AS SoDienThoai,
            NULL AS ChuyenKhoa,
            NULL AS LoaiBacSi,
            NULL AS SoPhong,
            NULL AS GioiTinh
        FROM TaiKhoan tk
        WHERE tk.MaTK = @MaTK;
    END
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetProfile';
GO

-- =============================================
-- Stored Procedure: sp_GetAllQuanLy
-- Description: Lấy danh sách tất cả quản lý với filter
-- Parameters:
--   @TrangThai: Trạng thái (NULL = tất cả)
-- Returns:
--   Danh sách quản lý với thông tin đầy đủ
-- Requirements: 9.13
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetAllQuanLy
    @TrangThai NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ql.MaQL,
        ql.TenQL,
        ql.SoDienThoai,
        tk.TrangThai,
        tk.TenDangNhap,
        tk.MaTK
    FROM QuanLy ql
    INNER JOIN TaiKhoan tk ON ql.MaTK = tk.MaTK
    WHERE (@TrangThai IS NULL OR tk.TrangThai = @TrangThai)
    ORDER BY tk.TrangThai DESC, ql.TenQL ASC;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_GetAllQuanLy';
GO

-- =============================================
-- Stored Procedure: sp_XoaMem_QuanLy
-- Description: Xóa mềm quản lý (đánh dấu Ngừng hoạt động)
--              Không cho xóa quản lý đang đăng nhập
-- Parameters:
--   @MaQL: Mã quản lý cần xóa mềm
--   @MaTKDangNhap: Mã tài khoản đang đăng nhập (để kiểm tra)
-- Returns:
--   KetQua: 1 (thành công), -1 (không tìm thấy), -2 (không cho xóa chính mình)
--   ThongBao: Thông báo kết quả
-- Requirements: 9.13, BR-44
-- =============================================
CREATE OR ALTER PROCEDURE sp_XoaMem_QuanLy
    @MaQL          NVARCHAR(10),
    @MaTKDangNhap  INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTK INT;
    SELECT @MaTK = MaTK FROM QuanLy WHERE MaQL = @MaQL;

    IF @MaTK IS NULL
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy quản lý.' AS ThongBao;
        RETURN;
    END

    -- Không cho xóa quản lý đang đăng nhập (Requirement 9.13)
    IF @MaTK = @MaTKDangNhap
    BEGIN
        SELECT -2 AS KetQua, N'Không thể xóa tài khoản quản lý đang đăng nhập.' AS ThongBao;
        RETURN;
    END

    -- Xóa mềm: đánh dấu TrangThai='Ngừng hoạt động' (BR-44)
    UPDATE TaiKhoan
    SET TrangThai = N'Ngừng hoạt động'
    WHERE MaTK = @MaTK;

    SELECT 1 AS KetQua, N'Đã xóa mềm quản lý thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_XoaMem_QuanLy';
GO

-- =============================================
-- Stored Procedure: sp_KhoiPhuc_QuanLy
-- Description: Khôi phục quản lý đã ngừng hoạt động
-- Parameters:
--   @MaQL: Mã quản lý cần khôi phục
-- Returns:
--   KetQua: 1 (thành công), -1 (không tìm thấy)
--   ThongBao: Thông báo kết quả
-- Requirements: BR-45
-- =============================================
CREATE OR ALTER PROCEDURE sp_KhoiPhuc_QuanLy
    @MaQL NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTK INT;
    SELECT @MaTK = MaTK FROM QuanLy WHERE MaQL = @MaQL;

    IF @MaTK IS NULL
    BEGIN
        SELECT -1 AS KetQua, N'Không tìm thấy quản lý.' AS ThongBao;
        RETURN;
    END

    -- Khôi phục: đánh dấu TrangThai='Hoạt động' (BR-45)
    UPDATE TaiKhoan
    SET TrangThai = N'Hoạt động'
    WHERE MaTK = @MaTK;

    SELECT 1 AS KetQua, N'Đã khôi phục quản lý thành công.' AS ThongBao;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_KhoiPhuc_QuanLy';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - TASK 22.4 (QUẢN LÝ & PROFILE & HIỆU SUẤT)';
PRINT N'   • sp_TaoTaiKhoan_QuanLy - Tạo TaiKhoan + QuanLy trong 1 transaction';
PRINT N'   • sp_GetHieuSuat_BacSi  - Thống kê hiệu suất bác sĩ theo tháng';
PRINT N'   • sp_GetProfile         - Lấy thông tin profile theo MaTK';
PRINT N'   • sp_GetAllQuanLy       - Lấy danh sách quản lý với filter';
PRINT N'   • sp_XoaMem_QuanLy      - Xóa mềm quản lý (không cho xóa chính mình)';
PRINT N'   • sp_KhoiPhuc_QuanLy    - Khôi phục quản lý đã ngừng hoạt động';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'🎉 HOÀN TẤT MODULE 14: STAFF MANAGEMENT';
PRINT N'   • 15 Stored Procedures đã được tạo thành công';
PRINT N'   • Bác sĩ: 5 SPs (Thêm, Sửa, Xóa mềm, Khôi phục, Lấy danh sách)';
PRINT N'   • Lễ tân: 5 SPs (Thêm, Sửa, Xóa mềm, Khôi phục, Lấy danh sách)';
PRINT N'   • Quản lý: 5 SPs (Thêm, Sửa, Xóa mềm, Khôi phục, Lấy danh sách)';
PRINT N'   • Utilities: 2 SPs (Hiệu suất bác sĩ, Profile)';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
GO

-- =============================================
-- SPRINT 5 - TASK 25: STORED PROCEDURES NHÓM BÁO CÁO
-- =============================================
IF OBJECT_ID('sp_ThongKeLichKhamHomNay', 'P') IS NOT NULL DROP PROCEDURE sp_ThongKeLichKhamHomNay;
IF OBJECT_ID('sp_LayDanhSachLichKhamTheoNgay', 'P') IS NOT NULL DROP PROCEDURE sp_LayDanhSachLichKhamTheoNgay;
IF OBJECT_ID('sp_TimPhieuKham', 'P') IS NOT NULL DROP PROCEDURE sp_TimPhieuKham;
GO

-- =============================================
-- sp_ThongKeLichKhamHomNay
-- Mô tả: Đếm số lịch khám theo 4 trạng thái trong ngày được chọn
-- Tham số:
--   @NgayKham DATE (optional) - Ngày cần thống kê (mặc định = hôm nay)
--   @MaBS NVARCHAR(10) (optional) - Mã bác sĩ (NULL = tất cả bác sĩ)
-- Trả về:
--   TongLich, ChoKham, DaKham, Huy, VangMat
-- Requirements: 10.1, 10.2, 10.8
-- =============================================
CREATE OR ALTER PROCEDURE sp_ThongKeLichKhamHomNay
    @NgayKham DATE = NULL,
    @MaBS NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Mặc định là hôm nay nếu không truyền tham số
    SET @NgayKham = ISNULL(@NgayKham, CAST(GETDATE() AS DATE));

    SELECT
        COUNT(*) AS TongLich,
        SUM(CASE WHEN TrangThai = N'Chờ khám' THEN 1 ELSE 0 END) AS ChoKham,
        SUM(CASE WHEN TrangThai = N'Đã khám' THEN 1 ELSE 0 END) AS DaKham,
        SUM(CASE WHEN TrangThai = N'Hủy' THEN 1 ELSE 0 END) AS Huy,
        SUM(CASE WHEN TrangThai = N'Không đến' THEN 1 ELSE 0 END) AS VangMat
    FROM LichKham
    WHERE NgayKham = @NgayKham
      AND (@MaBS IS NULL OR MaBS = @MaBS)
      AND TrangThai NOT IN (N'Dời lịch');  -- Không tính lịch đã dời
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_ThongKeLichKhamHomNay';
GO

-- =============================================
-- sp_LayDanhSachLichKhamTheoNgay
-- Mô tả: Lấy chi tiết danh sách lịch khám theo ngày
-- Tham số:
--   @NgayKham DATE (optional) - Ngày cần lấy (mặc định = hôm nay)
--   @MaBS NVARCHAR(10) (optional) - Mã bác sĩ (NULL = tất cả bác sĩ)
-- Trả về:
--   MaLich, MaDot, TenBN, TenBS, TenCK, SoPhong, TrangThai, LoaiLich, NgayKham
-- Requirements: 10.3, 10.8
-- =============================================
CREATE OR ALTER PROCEDURE sp_LayDanhSachLichKhamTheoNgay
    @NgayKham DATE = NULL,
    @MaBS NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Mặc định là hôm nay nếu không truyền tham số
    SET @NgayKham = ISNULL(@NgayKham, CAST(GETDATE() AS DATE));

    SELECT
        lk.MaLich,
        lk.MaDot,
        bn.TenBN,
        bn.NgaySinh,
        bn.GioiTinh,
        bs.TenBS,
        ck.TenCK,
        bs.SoPhong,
        lk.TrangThai,
        lk.LoaiLich,
        lk.NgayKham,
        -- Thêm thông tin đợt khám
        dk.LoaiDot,
        dk.TrangThai AS TrangThaiDot
    FROM LichKham lk
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE lk.NgayKham = @NgayKham
      AND (@MaBS IS NULL OR lk.MaBS = @MaBS)
      AND lk.TrangThai NOT IN (N'Dời lịch')  -- Không hiển thị lịch đã dời
    ORDER BY
        -- Sắp xếp theo trạng thái: Chờ khám trước, sau đó Đã khám, cuối cùng Hủy/Vắng
        CASE lk.TrangThai
            WHEN N'Chờ khám' THEN 1
            WHEN N'Đã khám' THEN 2
            WHEN N'Hủy' THEN 3
            WHEN N'Không đến' THEN 4
            ELSE 5
        END,
        lk.MaLich ASC;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_LayDanhSachLichKhamTheoNgay';
GO

-- =============================================
-- sp_TimPhieuKham
-- Mô tả: Tìm kiếm phiếu khám theo tên BN, mã đợt, hoặc ngày khám
-- Tham số:
--   @TimKiem NVARCHAR(100) (optional) - Tên BN hoặc mã đợt (LIKE %x%)
--   @TuNgay DATE (optional) - Từ ngày
--   @DenNgay DATE (optional) - Đến ngày
-- Trả về:
--   MaPK, MaLich, MaDot, TenBN, TenBS, TenCK, NgayKham, TrangThai, TrieuChung, ChanDoan
-- Requirements: 10.4
-- =============================================
CREATE OR ALTER PROCEDURE sp_TimPhieuKham
    @TimKiem NVARCHAR(100) = NULL,
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Mặc định tìm trong 30 ngày gần nhất nếu không truyền khoảng ngày
    IF @TuNgay IS NULL AND @DenNgay IS NULL
    BEGIN
        SET @DenNgay = CAST(GETDATE() AS DATE);
        SET @TuNgay = DATEADD(DAY, -30, @DenNgay);
    END
    ELSE IF @TuNgay IS NULL
    BEGIN
        SET @TuNgay = DATEADD(DAY, -30, @DenNgay);
    END
    ELSE IF @DenNgay IS NULL
    BEGIN
        SET @DenNgay = CAST(GETDATE() AS DATE);
    END

    SELECT
        pk.MaPK,
        pk.MaLich,
        lk.MaDot,
        bn.TenBN,
        bn.CCCD,
        bn.NgaySinh,
        bn.GioiTinh,
        bs.TenBS,
        ck.TenCK,
        bs.SoPhong,
        pk.NgayKham,
        lk.TrangThai AS TrangThaiLich,
        dk.TrangThai AS TrangThaiDot,
        dk.LoaiDot,
        pk.TrieuChung,
        pk.ChanDoan,
        pk.GhiChu,
        pk.KetLuan,
        pk.LoiDan
    FROM PhieuKham pk
    INNER JOIN LichKham lk ON pk.MaLich = lk.MaLich
    INNER JOIN DotKham dk ON lk.MaDot = dk.MaDot
    INNER JOIN BenhNhan bn ON dk.MaBN = bn.MaBN
    INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
    INNER JOIN ChuyenKhoa ck ON bs.MaCK = ck.MaCK
    WHERE
        -- Tìm theo tên bệnh nhân (LIKE %x%)
        (@TimKiem IS NULL OR bn.TenBN LIKE N'%' + @TimKiem + '%')
        -- Hoặc tìm theo mã đợt
        OR (@TimKiem IS NULL OR lk.MaDot LIKE N'%' + @TimKiem + '%')
        -- Trong khoảng ngày
        AND pk.NgayKham BETWEEN @TuNgay AND @DenNgay
    ORDER BY
        pk.NgayKham DESC,
        pk.MaPK DESC;
END;
GO

PRINT N'✅ Đã tạo stored procedure: sp_TimPhieuKham';
GO

PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT TẠO STORED PROCEDURES - TASK 25.1 (BÁO CÁO & THỐNG KÊ)';
PRINT N'   • sp_ThongKeLichKhamHomNay - Đếm lịch khám theo 4 trạng thái (Chờ/Đã/Hủy/Vắng)';
PRINT N'   • sp_LayDanhSachLichKhamTheoNgay - Lấy chi tiết lịch khám theo ngày';
PRINT N'   • sp_TimPhieuKham - Tìm kiếm phiếu khám theo tên BN, mã đợt, ngày khám';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'🎉 HOÀN TẤT MODULE 14: STAFF MANAGEMENT + SPRINT 5 REPORTS';
PRINT N'   • Staff Management: 15 SPs (Bác sĩ, Lễ tân, Quản lý, Utilities)';
PRINT N'   • Sprint 5 Reports: 3 SPs (Thống kê, Danh sách, Tìm kiếm)';
PRINT N'   • Tổng cộng: 18 Stored Procedures';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
GO
