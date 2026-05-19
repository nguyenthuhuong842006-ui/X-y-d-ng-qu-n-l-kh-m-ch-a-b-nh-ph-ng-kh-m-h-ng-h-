-- =============================================
-- Test Queries for PhongKhamYTe Database
-- =============================================

USE PhongKhamYTe;
GO

-- =============================================
-- 1. Kiểm Tra Cấu Trúc Database
-- =============================================

-- Liệt kê tất cả bảng
SELECT TABLE_NAME, TABLE_TYPE 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Liệt kê tất cả stored procedures
SELECT ROUTINE_NAME, ROUTINE_TYPE, CREATED, LAST_ALTERED
FROM INFORMATION_SCHEMA.ROUTINES 
WHERE ROUTINE_TYPE = 'PROCEDURE'
ORDER BY ROUTINE_NAME;

-- Liệt kê tất cả triggers
SELECT name, type_desc, create_date, modify_date
FROM sys.triggers 
WHERE parent_class = 1
ORDER BY name;

-- =============================================
-- 2. Kiểm Tra Dữ Liệu Mẫu
-- =============================================

-- Đếm số lượng bản ghi trong mỗi bảng
SELECT 'ChuyenKhoa' as TableName, COUNT(*) as RecordCount FROM ChuyenKhoa
UNION ALL SELECT 'Phong', COUNT(*) FROM Phong
UNION ALL SELECT 'TaiKhoan', COUNT(*) FROM TaiKhoan
UNION ALL SELECT 'BacSi', COUNT(*) FROM BacSi
UNION ALL SELECT 'LeTan', COUNT(*) FROM LeTan
UNION ALL SELECT 'QuanLy', COUNT(*) FROM QuanLy
UNION ALL SELECT 'BenhNhan', COUNT(*) FROM BenhNhan
UNION ALL SELECT 'Thuoc', COUNT(*) FROM Thuoc
UNION ALL SELECT 'DotKham', COUNT(*) FROM DotKham
UNION ALL SELECT 'LichKham', COUNT(*) FROM LichKham
UNION ALL SELECT 'PhieuKham', COUNT(*) FROM PhieuKham
UNION ALL SELECT 'DonThuoc', COUNT(*) FROM DonThuoc
UNION ALL SELECT 'TheoDoiChuyenKhoa', COUNT(*) FROM TheoDoiChuyenKhoa
UNION ALL SELECT 'PhieuTongHop', COUNT(*) FROM PhieuTongHop
UNION ALL SELECT 'LichSuTrangThai', COUNT(*) FROM LichSuTrangThai
UNION ALL SELECT 'DonThuoc_ChiTiet', COUNT(*) FROM DonThuoc_ChiTiet;

-- =============================================
-- 3. Xem Dữ Liệu Mẫu
-- =============================================

-- Xem tất cả chuyên khoa
SELECT * FROM ChuyenKhoa ORDER BY MaCK;

-- Xem tất cả phòng khám
SELECT * FROM Phong ORDER BY MaPhong;

-- Xem tất cả tài khoản
SELECT MaTK, TenDangNhap, VaiTro, TrangThai, SoLanSaiMatKhau 
FROM TaiKhoan 
ORDER BY MaTK;

-- Xem tất cả bác sĩ
SELECT b.MaBS, b.TenBS, c.TenCK, b.LoaiBacSi, b.SoPhong, b.GioiTinh, b.SoDienThoai, b.TrangThai
FROM BacSi b
INNER JOIN ChuyenKhoa c ON b.MaCK = c.MaCK
ORDER BY b.MaBS;

-- Xem tất cả lễ tân
SELECT * FROM LeTan ORDER BY MaLT;

-- Xem tất cả quản lý
SELECT * FROM QuanLy ORDER BY MaQL;

-- Xem tất cả bệnh nhân
SELECT MaBN, TenBN, CCCD, NgaySinh, GioiTinh, SoDienThoai, TrangThai
FROM BenhNhan
ORDER BY MaBN;

-- Xem tất cả thuốc
SELECT * FROM Thuoc ORDER BY MaThuoc;

-- =============================================
-- 4. Test Stored Procedures - Authentication
-- =============================================

-- Test đăng nhập với tài khoản admin
EXEC sp_DangNhap 
    @TenDangNhap = 'admin', 
    @MatKhau = '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918';

-- Test đăng nhập với tài khoản bác sĩ
EXEC sp_DangNhap 
    @TenDangNhap = 'bsnguyenvana', 
    @MatKhau = '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918';

-- Test đăng nhập với tài khoản lễ tân
EXEC sp_DangNhap 
    @TenDangNhap = 'letan01', 
    @MatKhau = '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918';

-- =============================================
-- 5. Test Stored Procedures - Patient Management
-- =============================================

-- Tìm bệnh nhân theo CCCD
EXEC sp_TimBenhNhan @TimKiem = '001234567890';

-- Tìm bệnh nhân theo tên
EXEC sp_TimBenhNhan @TimKiem = 'Nguyễn';

-- Lấy tất cả bệnh nhân
EXEC sp_GetAllBenhNhan;

-- Lấy bệnh nhân đang hoạt động
EXEC sp_GetAllBenhNhan @TrangThai = N'Hoạt động';

-- =============================================
-- 6. Test Stored Procedures - Doctor Management
-- =============================================

-- Lấy tất cả bác sĩ
EXEC sp_GetAllBacSi;

-- Lấy bác sĩ chuẩn đoán
EXEC sp_GetAllBacSi @LoaiBacSi = N'ChuanDoan';

-- Lấy bác sĩ chuyên khoa
EXEC sp_GetAllBacSi @LoaiBacSi = N'ChuyenKhoa';

-- Lấy bác sĩ theo chuyên khoa (Tim mạch)
EXEC sp_GetAllBacSi @MaCK = 1;

-- Lấy bác sĩ khả dụng hôm nay
EXEC sp_GetBacSiKhaDung @NgayKham = '2026-05-18';

-- =============================================
-- 7. Test Stored Procedures - Specialty
-- =============================================

-- Lấy tất cả chuyên khoa
EXEC sp_GetAllChuyenKhoa;

-- =============================================
-- 8. Test Stored Procedures - Medicine
-- =============================================

-- Lấy tất cả thuốc
EXEC sp_GetAllThuoc;

-- Tìm thuốc theo tên
EXEC sp_GetAllThuoc @TenThuoc = N'Paracetamol';

-- Lấy danh sách nhà sản xuất
EXEC sp_GetDanhSachNhaSanXuat;

-- =============================================
-- 9. Test Stored Procedures - Staff Management
-- =============================================

-- Lấy tất cả lễ tân
EXEC sp_GetAllLeTan;

-- Lấy tất cả quản lý
EXEC sp_GetAllQuanLy;

-- Lấy profile theo MaTK
EXEC sp_GetProfile @MaTK = 1;

-- =============================================
-- 10. Kiểm Tra Relationships
-- =============================================

-- Kiểm tra relationship giữa BacSi và ChuyenKhoa
SELECT b.MaBS, b.TenBS, c.TenCK
FROM BacSi b
INNER JOIN ChuyenKhoa c ON b.MaCK = c.MaCK
ORDER BY b.MaBS;

-- Kiểm tra relationship giữa TaiKhoan và BacSi
SELECT t.TenDangNhap, t.VaiTro, b.TenBS, b.LoaiBacSi
FROM TaiKhoan t
INNER JOIN BacSi b ON t.MaTK = b.MaTK
ORDER BY b.MaBS;

-- Kiểm tra relationship giữa TaiKhoan và LeTan
SELECT t.TenDangNhap, t.VaiTro, l.TenLT
FROM TaiKhoan t
INNER JOIN LeTan l ON t.MaTK = l.MaTK
ORDER BY l.MaLT;

-- Kiểm tra relationship giữa TaiKhoan và QuanLy
SELECT t.TenDangNhap, t.VaiTro, q.TenQL
FROM TaiKhoan t
INNER JOIN QuanLy q ON t.MaTK = q.MaTK
ORDER BY q.MaQL;

-- =============================================
-- 11. Kiểm Tra Indexes
-- =============================================

-- Xem indexes của bảng BenhNhan
SELECT 
    i.name as IndexName,
    i.type_desc as IndexType,
    COL_NAME(ic.object_id, ic.column_id) as ColumnName
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
WHERE i.object_id = OBJECT_ID('BenhNhan')
ORDER BY i.name, ic.key_ordinal;

-- =============================================
-- 12. Kiểm Tra Triggers
-- =============================================

-- Xem chi tiết triggers
SELECT 
    t.name as TriggerName,
    OBJECT_NAME(t.parent_id) as TableName,
    t.type_desc,
    t.create_date,
    t.modify_date
FROM sys.triggers t
WHERE t.parent_class = 1
ORDER BY t.name;

-- =============================================
-- 13. Thống Kê Database
-- =============================================

-- Thống kê tổng quan
SELECT 
    (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE') as TotalTables,
    (SELECT COUNT(*) FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_TYPE = 'PROCEDURE') as TotalProcedures,
    (SELECT COUNT(*) FROM sys.triggers WHERE parent_class = 1) as TotalTriggers,
    (SELECT COUNT(*) FROM sys.indexes WHERE object_id IN (SELECT object_id FROM sys.tables)) as TotalIndexes;

-- Thống kê dữ liệu
SELECT 
    (SELECT COUNT(*) FROM TaiKhoan) as TotalAccounts,
    (SELECT COUNT(*) FROM BacSi) as TotalDoctors,
    (SELECT COUNT(*) FROM LeTan) as TotalReceptionists,
    (SELECT COUNT(*) FROM QuanLy) as TotalManagers,
    (SELECT COUNT(*) FROM BenhNhan) as TotalPatients,
    (SELECT COUNT(*) FROM ChuyenKhoa) as TotalSpecialties,
    (SELECT COUNT(*) FROM Thuoc) as TotalMedicines;

-- =============================================
-- 14. Test Password Hash
-- =============================================

-- Kiểm tra password hash của tất cả tài khoản
SELECT 
    TenDangNhap,
    VaiTro,
    CASE 
        WHEN MatKhau = '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918' 
        THEN 'Admin@123' 
        ELSE 'Unknown' 
    END as Password,
    TrangThai
FROM TaiKhoan
ORDER BY MaTK;

-- =============================================
-- 15. Cleanup (Nếu Cần)
-- =============================================

-- Xóa tất cả dữ liệu test (CẢNH BÁO: Chỉ dùng khi cần reset)
-- EXEC sp_MSforeachtable 'DELETE FROM ?';

-- Drop database (CẢNH BÁO: Xóa toàn bộ database)
-- USE master;
-- DROP DATABASE PhongKhamYTe;
