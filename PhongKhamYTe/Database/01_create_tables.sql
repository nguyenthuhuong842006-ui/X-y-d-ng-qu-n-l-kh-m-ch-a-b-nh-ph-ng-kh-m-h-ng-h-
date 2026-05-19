-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Database Schema Creation Script
-- Version: 1.0
-- Date: 2025
-- =============================================

USE master;
GO

-- Create database if not exists
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'PhongKhamYTe')
BEGIN
    CREATE DATABASE PhongKhamYTe COLLATE Vietnamese_CI_AS;
END
GO

USE PhongKhamYTe;
GO

-- =============================================
-- Drop existing tables (in reverse dependency order)
-- =============================================
IF OBJECT_ID('AuditLog', 'U') IS NOT NULL DROP TABLE AuditLog;
IF OBJECT_ID('LichNghi', 'U') IS NOT NULL DROP TABLE LichNghi;
IF OBJECT_ID('ChiTietDonThuoc', 'U') IS NOT NULL DROP TABLE ChiTietDonThuoc;
IF OBJECT_ID('DonThuoc', 'U') IS NOT NULL DROP TABLE DonThuoc;
IF OBJECT_ID('Thuoc', 'U') IS NOT NULL DROP TABLE Thuoc;
IF OBJECT_ID('LichSuTrangThai', 'U') IS NOT NULL DROP TABLE LichSuTrangThai;
IF OBJECT_ID('PhieuKham', 'U') IS NOT NULL DROP TABLE PhieuKham;
IF OBJECT_ID('LichKham', 'U') IS NOT NULL DROP TABLE LichKham;
IF OBJECT_ID('DotKham', 'U') IS NOT NULL DROP TABLE DotKham;
IF OBJECT_ID('BenhNhan', 'U') IS NOT NULL DROP TABLE BenhNhan;
IF OBJECT_ID('Phong', 'U') IS NOT NULL DROP TABLE Phong;
IF OBJECT_ID('BacSi', 'U') IS NOT NULL DROP TABLE BacSi;
IF OBJECT_ID('LeTan', 'U') IS NOT NULL DROP TABLE LeTan;
IF OBJECT_ID('QuanLy', 'U') IS NOT NULL DROP TABLE QuanLy;
IF OBJECT_ID('ChuyenKhoa', 'U') IS NOT NULL DROP TABLE ChuyenKhoa;
IF OBJECT_ID('TaiKhoan', 'U') IS NOT NULL DROP TABLE TaiKhoan;
GO

-- =============================================
-- Table 1: TaiKhoan (User Accounts)
-- =============================================
CREATE TABLE TaiKhoan (
    MaTK                INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap         NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau             NVARCHAR(255) NOT NULL,
    VaiTro              NVARCHAR(20) NOT NULL CHECK (VaiTro IN (N'QuanLy', N'LeTan', N'BacSi')),
    TrangThai           NVARCHAR(30) NOT NULL DEFAULT N'Hoạt động',
    SoLanSaiMatKhau     INT NOT NULL DEFAULT 0,
    ThoiGianKhoa        DATETIME NULL
);
GO

-- =============================================
-- Table 2: ChuyenKhoa (Medical Specialties)
-- =============================================
CREATE TABLE ChuyenKhoa (
    MaCK                INT IDENTITY(1,1) PRIMARY KEY,
    TenCK               NVARCHAR(100) NOT NULL UNIQUE,
    MoTa                NVARCHAR(500) NULL
);
GO

-- =============================================
-- Table 3: Phong (Rooms)
-- =============================================
CREATE TABLE Phong (
    MaPhong             INT IDENTITY(1,1) PRIMARY KEY,
    TenPhong            NVARCHAR(100) NOT NULL,
    SoPhong             NVARCHAR(10) NOT NULL UNIQUE
);
GO

-- =============================================
-- Table 4: BacSi (Doctors)
-- =============================================
CREATE TABLE BacSi (
    MaBS                NVARCHAR(10) PRIMARY KEY,
    MaTK                INT NOT NULL UNIQUE,
    TenBS               NVARCHAR(100) NOT NULL,
    MaCK                INT NOT NULL,
    LoaiBacSi           NVARCHAR(20) NOT NULL CHECK (LoaiBacSi IN (N'ChuanDoan', N'ChuyenKhoa')),
    SoPhong             NVARCHAR(10) NULL,
    GioiTinh            NVARCHAR(5) NULL,
    SoDienThoai         VARCHAR(15) NULL,
    FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK),
    FOREIGN KEY (MaCK) REFERENCES ChuyenKhoa(MaCK)
);
GO

-- =============================================
-- Table 5: LeTan (Receptionists)
-- =============================================
CREATE TABLE LeTan (
    MaLT                NVARCHAR(10) PRIMARY KEY,
    MaTK                INT NOT NULL UNIQUE,
    TenLT               NVARCHAR(100) NOT NULL,
    SoDienThoai         VARCHAR(15) NULL,
    FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK)
);
GO

-- =============================================
-- Table 6: QuanLy (Managers)
-- =============================================
CREATE TABLE QuanLy (
    MaQL                NVARCHAR(10) PRIMARY KEY,
    MaTK                INT NOT NULL UNIQUE,
    TenQL               NVARCHAR(100) NOT NULL,
    SoDienThoai         VARCHAR(15) NULL,
    FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK)
);
GO

-- =============================================
-- Table 7: BenhNhan (Patients)
-- =============================================
CREATE TABLE BenhNhan (
    MaBN                INT IDENTITY(1,1) PRIMARY KEY,
    TenBN               NVARCHAR(100) NOT NULL,
    CCCD                VARCHAR(12) NOT NULL UNIQUE CHECK (LEN(CCCD) = 12),
    NgaySinh            DATE NOT NULL,
    GioiTinh            NVARCHAR(5) NULL,
    SoDienThoai         VARCHAR(15) NULL,
    DiaChi              NVARCHAR(255) NULL,
    TrangThai           NVARCHAR(30) NOT NULL DEFAULT N'Hoạt động',
    NgayTao             DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- =============================================
-- Table 8: DotKham (Medical Visit Sessions)
-- =============================================
CREATE TABLE DotKham (
    MaDot               NVARCHAR(20) PRIMARY KEY,
    MaBN                INT NOT NULL,
    LoaiDot             NVARCHAR(10) NOT NULL CHECK (LoaiDot IN (N'QT1', N'QT2')),
    TrangThai           NVARCHAR(30) NOT NULL DEFAULT N'Đang khám',
    NgayTao             DATETIME NOT NULL DEFAULT GETDATE(),
    MaLT                NVARCHAR(10) NOT NULL,
    FOREIGN KEY (MaBN) REFERENCES BenhNhan(MaBN),
    FOREIGN KEY (MaLT) REFERENCES LeTan(MaLT)
);
GO

-- =============================================
-- Table 9: LichKham (Appointment Schedules)
-- =============================================
CREATE TABLE LichKham (
    MaLich              INT IDENTITY(1,1) PRIMARY KEY,
    MaDot               NVARCHAR(20) NOT NULL,
    MaBS                NVARCHAR(10) NOT NULL,
    NgayKham            DATE NOT NULL,
    TrangThai           NVARCHAR(30) NOT NULL DEFAULT N'Chờ khám',
    LoaiLich            NVARCHAR(20) NULL,
    FOREIGN KEY (MaDot) REFERENCES DotKham(MaDot),
    FOREIGN KEY (MaBS) REFERENCES BacSi(MaBS)
);
GO

-- =============================================
-- Table 10: PhieuKham (Medical Examination Records)
-- =============================================
CREATE TABLE PhieuKham (
    MaPK                INT IDENTITY(1,1) PRIMARY KEY,
    MaLich              INT NOT NULL UNIQUE,
    TrieuChung          NVARCHAR(500) NULL,
    ChanDoan            NVARCHAR(500) NULL,
    GhiChu              NVARCHAR(500) NULL,
    KetLuan             NVARCHAR(1000) NULL,
    LoiDan              NVARCHAR(500) NULL,
    NgayKham            DATE NOT NULL,
    NgayTao             DATETIME DEFAULT GETDATE() NULL,
    FOREIGN KEY (MaLich) REFERENCES LichKham(MaLich)
);
GO

-- =============================================
-- Table 11: LichSuTrangThai (Status Change History)
-- =============================================
CREATE TABLE LichSuTrangThai (
    MaLog               INT IDENTITY(1,1) PRIMARY KEY,
    MaLich              INT NOT NULL,
    TrangThaiCu         NVARCHAR(30) NULL,
    TrangThaiMoi        NVARCHAR(30) NOT NULL,
    ThoiGian            DATETIME NOT NULL DEFAULT GETDATE(),
    NguoiThucHien       NVARCHAR(50) NOT NULL,
    GhiChu              NVARCHAR(255) NULL,
    FOREIGN KEY (MaLich) REFERENCES LichKham(MaLich)
);
GO

-- =============================================
-- Table 12: Thuoc (Medication Catalog)
-- =============================================
CREATE TABLE Thuoc (
    MaThuoc             INT IDENTITY(1,1) PRIMARY KEY,
    TenThuoc            NVARCHAR(100) NOT NULL UNIQUE,
    DonVi               NVARCHAR(20) NULL,
    NhaSanXuat          NVARCHAR(100) NULL,
    MoTa                NVARCHAR(500) NULL
);
GO

-- =============================================
-- Table 13: DonThuoc (Prescriptions)
-- =============================================
CREATE TABLE DonThuoc (
    MaDon               INT IDENTITY(1,1) PRIMARY KEY,
    MaPK                INT NOT NULL,
    NgayKe              DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (MaPK) REFERENCES PhieuKham(MaPK)
);
GO

-- =============================================
-- Table 14: ChiTietDonThuoc (Prescription Details)
-- =============================================
CREATE TABLE ChiTietDonThuoc (
    MaCTDT              INT IDENTITY(1,1) PRIMARY KEY,
    MaDon               INT NOT NULL,
    MaThuoc             INT NOT NULL,
    SoLuong             INT NOT NULL CHECK (SoLuong >= 1),
    LieuDung            NVARCHAR(200) NULL,
    FOREIGN KEY (MaDon) REFERENCES DonThuoc(MaDon),
    FOREIGN KEY (MaThuoc) REFERENCES Thuoc(MaThuoc)
);
GO

-- =============================================
-- Table 15: LichNghi (Doctor Leave Schedule)
-- =============================================
CREATE TABLE LichNghi (
    MaNghi              INT IDENTITY(1,1) PRIMARY KEY,
    MaBS                NVARCHAR(10) NOT NULL,
    NgayNghi            DATE NOT NULL,
    LyDo                NVARCHAR(255) NULL,
    FOREIGN KEY (MaBS) REFERENCES BacSi(MaBS)
);
GO

-- =============================================
-- Table 16: AuditLog (System Audit Trail)
-- =============================================
CREATE TABLE AuditLog (
    MaLog               INT IDENTITY(1,1) PRIMARY KEY,
    MaTK                INT NULL,
    HanhDong            NVARCHAR(100) NOT NULL,
    BangDuLieu          NVARCHAR(50) NULL,
    ThoiGian            DATETIME NOT NULL DEFAULT GETDATE(),
    GhiChu              NVARCHAR(500) NULL,
    FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK)
);
GO

PRINT N'✅ Đã tạo thành công 16 bảng trong cơ sở dữ liệu PhongKhamYTe';
GO

-- =============================================
-- CHANGE LOG
-- =============================================
-- Version 1.1 (2026-04-28):
--   - Updated MaDot column size from NVARCHAR(10) to NVARCHAR(20)
--     Reason: MaDot format is 'DOT' + YYYYMMDDHHMMSS = 17 characters
--   - TrangThai columns already set to NVARCHAR(30) for all tables
--   - ChuyenKhoa.MoTa column already exists (NVARCHAR(500))
-- =============================================

