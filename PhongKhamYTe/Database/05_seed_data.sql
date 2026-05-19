-- =============================================
-- Hệ Thống Quản Lý Phòng Khám Y Tế Hưng Hà
-- Seed Data Script
-- Version: 1.0
-- Date: 2025
-- =============================================

USE PhongKhamYTe;
GO

PRINT N'🌱 Bắt đầu seed data cho hệ thống...';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
GO

-- =============================================
-- 1. Seed ChuyenKhoa (20 chuyên khoa)
-- =============================================
PRINT N'';
PRINT N'📋 Đang thêm 20 chuyên khoa...';

SET IDENTITY_INSERT ChuyenKhoa ON;

INSERT INTO ChuyenKhoa (MaCK, TenCK) VALUES
(1, N'Tim mạch'),
(2, N'Tiêu hóa'),
(3, N'Hô hấp'),
(4, N'Thần kinh'),
(5, N'Nội tiết'),
(6, N'Thận - Tiết niệu'),
(7, N'Da liễu'),
(8, N'Tai Mũi Họng'),
(9, N'Mắt'),
(10, N'Răng Hàm Mặt'),
(11, N'Xương khớp'),
(12, N'Nội tổng quát'),
(13, N'Ngoại tổng quát'),
(14, N'Sản phụ khoa'),
(15, N'Nhi khoa'),
(16, N'Tâm thần'),
(17, N'Ung bướu'),
(18, N'Dinh dưỡng'),
(19, N'Y học cổ truyền'),
(20, N'Phục hồi chức năng');

SET IDENTITY_INSERT ChuyenKhoa OFF;

PRINT N'   ✅ Đã thêm 20 chuyên khoa';

-- =============================================
-- 2. Seed Phong (20 phòng khám)
-- =============================================
PRINT N'';
PRINT N'🏥 Đang thêm 20 phòng khám...';

SET IDENTITY_INSERT Phong ON;

INSERT INTO Phong (MaPhong, TenPhong, SoPhong) VALUES
(1, N'Phòng khám Tim mạch', N'P.101'),
(2, N'Phòng khám Tiêu hóa', N'P.102'),
(3, N'Phòng khám Hô hấp', N'P.103'),
(4, N'Phòng khám Thần kinh', N'P.104'),
(5, N'Phòng khám Nội tiết', N'P.105'),
(6, N'Phòng khám Thận - Tiết niệu', N'P.106'),
(7, N'Phòng khám Da liễu', N'P.201'),
(8, N'Phòng khám Tai Mũi Họng', N'P.202'),
(9, N'Phòng khám Mắt', N'P.203'),
(10, N'Phòng khám Răng Hàm Mặt', N'P.204'),
(11, N'Phòng khám Xương khớp', N'P.205'),
(12, N'Phòng khám Nội tổng quát 1', N'P.301'),
(13, N'Phòng khám Nội tổng quát 2', N'P.302'),
(14, N'Phòng khám Ngoại tổng quát', N'P.303'),
(15, N'Phòng khám Sản phụ khoa', N'P.304'),
(16, N'Phòng khám Nhi khoa', N'P.305'),
(17, N'Phòng khám Tâm thần', N'P.401'),
(18, N'Phòng khám Ung bướu', N'P.402'),
(19, N'Phòng khám Y học cổ truyền', N'P.403'),
(20, N'Phòng khám Phục hồi chức năng', N'P.404');

SET IDENTITY_INSERT Phong OFF;

PRINT N'   ✅ Đã thêm 20 phòng khám';

-- =============================================
-- 3. Seed TaiKhoan (20 tài khoản)
-- Admin password: Admin@123
-- Hash SHA-256: 8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918
-- =============================================
PRINT N'';
PRINT N'👤 Đang thêm 20 tài khoản...';

SET IDENTITY_INSERT TaiKhoan ON;

INSERT INTO TaiKhoan (MaTK, TenDangNhap, MatKhau, VaiTro, TrangThai, SoLanSaiMatKhau, ThoiGianKhoa) VALUES
-- Admin account (MaTK = 1)
(1, N'admin', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'QuanLy', N'Hoạt động', 0, NULL),
-- Quản lý accounts (MaTK = 2) 
(2, N'quanly01', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'QuanLy', N'Hoạt động', 0, NULL),
-- Lễ tân accounts (MaTK = 3-5)
(3, N'letan01', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'LeTan', N'Hoạt động', 0, NULL),
(4, N'letan02', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'LeTan', N'Hoạt động', 0, NULL),
(5, N'letan03', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'LeTan', N'Hoạt động', 0, NULL),
-- Bác sĩ accounts (MaTK = 6-20)
(6, N'bsnguyenvana', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(7, N'bstranthib', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(8, N'bslevand', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(9, N'bsphamthie', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(10, N'bshoangvanf', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(11, N'bsvuthig', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(12, N'bsdovanh', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(13, N'bsngothii', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(14, N'bsbuivank', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(15, N'bslythil', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(16, N'bsduongvanm', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(17, N'bstranvanp', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(18, N'bsnguyenthiq', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(19, N'bsphamvanr', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL),
(20, N'bshoangthis', N'8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', N'BacSi', N'Hoạt động', 0, NULL);

-- Kiểm tra lại sau khi cập nhật
SELECT TenDangNhap, MatKhau FROM TaiKhoan;
SET IDENTITY_INSERT TaiKhoan OFF;

PRINT N'   ✅ Đã thêm 20 tài khoản (admin/Admin@123)';

-- =============================================
-- 4. Seed QuanLy (2 quản lý)
-- =============================================
PRINT N'';
PRINT N'👔 Đang thêm 2 quản lý...';

INSERT INTO QuanLy (MaQL, MaTK, TenQL, SoDienThoai) VALUES
(N'QL001', 1, N'Nguyễn Văn Admin', N'0901234567'),
(N'QL002', 2, N'Trần Thị Quản Lý', N'0902345678');

PRINT N'   ✅ Đã thêm 2 quản lý';

-- =============================================
-- 5. Seed LeTan (3 lễ tân)
-- =============================================
PRINT N'';
PRINT N'💁 Đang thêm 3 lễ tân...';

INSERT INTO LeTan (MaLT, MaTK, TenLT, SoDienThoai) VALUES
(N'LT001', 3, N'Lê Thị Lễ Tân A', N'0903456789'),
(N'LT002', 4, N'Phạm Văn Lễ Tân B', N'0904567890'),
(N'LT003', 5, N'Hoàng Thị Lễ Tân C', N'0905678901');

PRINT N'   ✅ Đã thêm 3 lễ tân';

-- =============================================
-- 6. Seed BacSi (15 bác sĩ)
-- =============================================
PRINT N'';
PRINT N'👨‍⚕️ Đang thêm 15 bác sĩ...';

INSERT INTO BacSi (MaBS, MaTK, TenBS, MaCK, LoaiBacSi, SoPhong, GioiTinh, SoDienThoai) VALUES
-- Bác sĩ chuẩn đoán (3 người)
(N'BS001', 6, N'BS. Nguyễn Văn A', 12, N'ChuanDoan', N'P.301', N'Nam', N'0906789012'),
(N'BS002', 7, N'BS. Trần Thị B', 12, N'ChuanDoan', N'P.302', N'Nữ', N'0907890123'),
(N'BS003', 8, N'BS. Lê Văn D', 13, N'ChuanDoan', N'P.303', N'Nam', N'0908901234'),
-- Bác sĩ chuyên khoa (12 người)
(N'BS004', 9, N'BS. Phạm Thị E', 1, N'ChuyenKhoa', N'P.101', N'Nữ', N'0909012345'),
(N'BS005', 10, N'BS. Hoàng Văn F', 2, N'ChuyenKhoa', N'P.102', N'Nam', N'0910123456'),
(N'BS006', 11, N'BS. Vũ Thị G', 3, N'ChuyenKhoa', N'P.103', N'Nữ', N'0911234567'),
(N'BS007', 12, N'BS. Đỗ Văn H', 4, N'ChuyenKhoa', N'P.104', N'Nam', N'0912345678'),
(N'BS008', 13, N'BS. Ngô Thị I', 5, N'ChuyenKhoa', N'P.105', N'Nữ', N'0913456789'),
(N'BS009', 14, N'BS. Bùi Văn K', 6, N'ChuyenKhoa', N'P.106', N'Nam', N'0914567890'),
(N'BS010', 15, N'BS. Lý Thị L', 7, N'ChuyenKhoa', N'P.201', N'Nữ', N'0915678901'),
(N'BS011', 16, N'BS. Dương Văn M', 8, N'ChuyenKhoa', N'P.202', N'Nam', N'0916789012'),
(N'BS012', 17, N'BS. Trần Văn P', 9, N'ChuyenKhoa', N'P.203', N'Nam', N'0917890123'),
(N'BS013', 18, N'BS. Nguyễn Thị Q', 10, N'ChuyenKhoa', N'P.204', N'Nữ', N'0918901234'),
(N'BS014', 19, N'BS. Phạm Văn R', 11, N'ChuyenKhoa', N'P.205', N'Nam', N'0919012345'),
(N'BS015', 20, N'BS. Hoàng Thị S', 15, N'ChuyenKhoa', N'P.305', N'Nữ', N'0920123456');

PRINT N'   ✅ Đã thêm 15 bác sĩ (3 chuẩn đoán, 12 chuyên khoa)';

-- =============================================
-- 7. Seed BenhNhan (20 bệnh nhân)
-- =============================================
PRINT N'';
PRINT N'🏥 Đang thêm 20 bệnh nhân...';

SET IDENTITY_INSERT BenhNhan ON;

INSERT INTO BenhNhan (MaBN, TenBN, CCCD, NgaySinh, GioiTinh, SoDienThoai, DiaChi, TrangThai, NgayTao) VALUES
(1, N'Nguyễn Văn An', N'001234567890', '1985-03-15', N'Nam', N'0921234567', N'123 Đường Lê Lợi, Quận 1, TP.HCM', N'Hoạt động', GETDATE()),
(2, N'Trần Thị Bình', N'001234567891', '1990-07-22', N'Nữ', N'0922345678', N'456 Đường Nguyễn Huệ, Quận 1, TP.HCM', N'Hoạt động', GETDATE()),
(3, N'Lê Văn Cường', N'001234567892', '1978-11-30', N'Nam', N'0923456789', N'789 Đường Trần Hưng Đạo, Quận 5, TP.HCM', N'Hoạt động', GETDATE()),
(4, N'Phạm Thị Dung', N'001234567893', '1995-02-14', N'Nữ', N'0924567890', N'321 Đường Hai Bà Trưng, Quận 3, TP.HCM', N'Hoạt động', GETDATE()),
(5, N'Hoàng Văn Em', N'001234567894', '1982-09-08', N'Nam', N'0925678901', N'654 Đường Võ Văn Tần, Quận 3, TP.HCM', N'Hoạt động', GETDATE()),
(6, N'Vũ Thị Phượng', N'001234567895', '1988-05-19', N'Nữ', N'0926789012', N'987 Đường Pasteur, Quận 1, TP.HCM', N'Hoạt động', GETDATE()),
(7, N'Đỗ Văn Giang', N'001234567896', '1975-12-25', N'Nam', N'0927890123', N'147 Đường Cách Mạng Tháng 8, Quận 10, TP.HCM', N'Hoạt động', GETDATE()),
(8, N'Ngô Thị Hoa', N'001234567897', '1992-08-17', N'Nữ', N'0928901234', N'258 Đường Lý Thường Kiệt, Quận 10, TP.HCM', N'Hoạt động', GETDATE()),
(9, N'Bùi Văn Inh', N'001234567898', '1980-04-03', N'Nam', N'0929012345', N'369 Đường Điện Biên Phủ, Quận Bình Thạnh, TP.HCM', N'Hoạt động', GETDATE()),
(10, N'Lý Thị Kim', N'001234567899', '1987-10-11', N'Nữ', N'0930123456', N'741 Đường Xô Viết Nghệ Tĩnh, Quận Bình Thạnh, TP.HCM', N'Hoạt động', GETDATE()),
(11, N'Dương Văn Long', N'001234567800', '1993-06-28', N'Nam', N'0931234567', N'852 Đường Phan Văn Trị, Quận Gò Vấp, TP.HCM', N'Hoạt động', GETDATE()),
(12, N'Trần Thị Mai', N'001234567801', '1984-01-09', N'Nữ', N'0932345678', N'963 Đường Quang Trung, Quận Gò Vấp, TP.HCM', N'Hoạt động', GETDATE()),
(13, N'Nguyễn Văn Nam', N'001234567802', '1991-03-21', N'Nam', N'0933456789', N'159 Đường Lê Văn Việt, Quận 9, TP.HCM', N'Hoạt động', GETDATE()),
(14, N'Phạm Thị Oanh', N'001234567803', '1986-11-05', N'Nữ', N'0934567890', N'357 Đường Võ Nguyên Giáp, Quận 9, TP.HCM', N'Hoạt động', GETDATE()),
(15, N'Hoàng Văn Phúc', N'001234567804', '1979-07-16', N'Nam', N'0935678901', N'486 Đường Nguyễn Văn Linh, Quận 7, TP.HCM', N'Hoạt động', GETDATE()),
(16, N'Vũ Thị Quỳnh', N'001234567805', '1994-09-23', N'Nữ', N'0936789012', N'597 Đường Huỳnh Tấn Phát, Quận 7, TP.HCM', N'Hoạt động', GETDATE()),
(17, N'Đỗ Văn Rồng', N'001234567806', '1981-02-12', N'Nam', N'0937890123', N'624 Đường Lê Đại Hành, Quận 11, TP.HCM', N'Hoạt động', GETDATE()),
(18, N'Ngô Thị Sương', N'001234567807', '1989-12-07', N'Nữ', N'0938901234', N'735 Đường Lạc Long Quân, Quận 11, TP.HCM', N'Hoạt động', GETDATE()),
(19, N'Bùi Văn Tài', N'001234567808', '1996-05-30', N'Nam', N'0939012345', N'846 Đường Âu Cơ, Quận Tân Bình, TP.HCM', N'Hoạt động', GETDATE()),
(20, N'Lý Thị Uyên', N'001234567809', '1983-08-18', N'Nữ', N'0940123456', N'957 Đường Cộng Hòa, Quận Tân Bình, TP.HCM', N'Hoạt động', GETDATE());

SET IDENTITY_INSERT BenhNhan OFF;

PRINT N'   ✅ Đã thêm 20 bệnh nhân';

-- =============================================
-- 8. Seed Thuoc (20 thuốc)
-- =============================================
PRINT N'';
PRINT N'💊 Đang thêm 20 thuốc...';

SET IDENTITY_INSERT Thuoc ON;

INSERT INTO Thuoc (MaThuoc, TenThuoc, DonVi, NhaSanXuat, MoTa) VALUES
(1, N'Paracetamol 500mg', N'Viên', N'Pymepharco', N'Giảm đau, hạ sốt'),
(2, N'Amoxicillin 500mg', N'Viên', N'Imexpharm', N'Kháng sinh nhóm Penicillin'),
(3, N'Vitamin C 1000mg', N'Viên', N'DHG Pharma', N'Bổ sung vitamin C'),
(4, N'Omeprazole 20mg', N'Viên', N'Teva', N'Điều trị loét dạ dày'),
(5, N'Aspirin 100mg', N'Viên', N'Bayer', N'Chống đông máu, giảm đau'),
(6, N'Metformin 500mg', N'Viên', N'Sanofi', N'Điều trị đái tháo đường type 2'),
(7, N'Atorvastatin 10mg', N'Viên', N'Pfizer', N'Giảm cholesterol'),
(8, N'Losartan 50mg', N'Viên', N'Merck', N'Điều trị tăng huyết áp'),
(9, N'Cetirizine 10mg', N'Viên', N'UCB', N'Chống dị ứng'),
(10, N'Ibuprofen 400mg', N'Viên', N'Abbott', N'Giảm đau, chống viêm'),
(11, N'Clopidogrel 75mg', N'Viên', N'Sanofi', N'Chống đông máu'),
(12, N'Amlodipine 5mg', N'Viên', N'Pfizer', N'Điều trị tăng huyết áp'),
(13, N'Simvastatin 20mg', N'Viên', N'Merck', N'Giảm cholesterol'),
(14, N'Ranitidine 150mg', N'Viên', N'GSK', N'Điều trị loét dạ dày'),
(15, N'Diazepam 5mg', N'Viên', N'Roche', N'An thần, giảm lo âu'),
(16, N'Salbutamol 2mg', N'Viên', N'GSK', N'Điều trị hen phế quản'),
(17, N'Prednisolone 5mg', N'Viên', N'Pfizer', N'Chống viêm, ức chế miễn dịch'),
(18, N'Ciprofloxacin 500mg', N'Viên', N'Bayer', N'Kháng sinh nhóm Quinolone'),
(19, N'Dexamethasone 0.5mg', N'Viên', N'Merck', N'Chống viêm, chống dị ứng'),
(20, N'Furosemide 40mg', N'Viên', N'Sanofi', N'Lợi tiểu');

SET IDENTITY_INSERT Thuoc OFF;

PRINT N'   ✅ Đã thêm 20 thuốc';

-- =============================================
-- Summary
-- =============================================
PRINT N'';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'✅ HOÀN TẤT SEED DATA';
PRINT N'━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━';
PRINT N'';
PRINT N'📊 Tổng kết:';
PRINT N'   • 20 Chuyên khoa';
PRINT N'   • 20 Phòng khám';
PRINT N'   • 20 Tài khoản (admin/Admin@123)';
PRINT N'   • 2 Quản lý';
PRINT N'   • 3 Lễ tân';
PRINT N'   • 15 Bác sĩ (3 chuẩn đoán, 12 chuyên khoa)';
PRINT N'   • 20 Bệnh nhân';
PRINT N'   • 20 Thuốc';
PRINT N'';
PRINT N'🔑 Tài khoản đăng nhập:';
PRINT N'   • Admin: admin / Admin@123';
PRINT N'   • Quản lý: quanly01 / Admin@123';
PRINT N'   • Lễ tân: letan01 / Admin@123';
PRINT N'   • Bác sĩ: bsnguyenvana / Admin@123';
PRINT N'';
PRINT N'✅ Hệ thống đã sẵn sàng sử dụng!';
GO
