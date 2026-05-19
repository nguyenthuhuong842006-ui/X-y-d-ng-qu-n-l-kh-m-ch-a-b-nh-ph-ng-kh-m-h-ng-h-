using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using PhongKhamYTe.DAL;

namespace PhongKhamYTe.BLL
{
    /// <summary>
    /// Business Logic Layer cho xác thực và quản lý tài khoản.
    /// Tập trung hóa SHA-256 hashing (trước đây bị duplicate ở 5 nơi khác nhau).
    /// </summary>
    public static class AuthBLL
    {
        /// <summary>
        /// Đăng nhập: hash mật khẩu rồi gọi DAL.
        /// Trả về DataTable với KetQua (1=thành công, -1=không tồn tại, -2=khóa, -3=sai mật khẩu),
        /// ThongBao, MaTK, VaiTro, TenNhanVien, MaNhanVien, LoaiBacSi.
        /// </summary>
        public static DataTable DangNhap(string tenDangNhap, string matKhau)
        {
            string hash = HashPassword(matKhau);
            return TaiKhoanDAL.DangNhap(tenDangNhap, hash);
        }

        /// <summary>
        /// Đổi mật khẩu: hash cả mật khẩu cũ và mới rồi gọi DAL.
        /// Trả về DataTable với KetQua (1=thành công, -1=sai mật khẩu cũ, -2=trùng mật khẩu cũ), ThongBao.
        /// </summary>
        public static DataTable DoiMatKhau(int maTK, string matKhauCu, string matKhauMoi)
        {
            string hashCu = HashPassword(matKhauCu);
            string hashMoi = HashPassword(matKhauMoi);
            return TaiKhoanDAL.DoiMatKhau(maTK, hashCu, hashMoi);
        }

        /// <summary>Khóa tài khoản người dùng.</summary>
        public static DataTable KhoaTaiKhoan(int maTK)
        {
            return TaiKhoanDAL.KhoaTaiKhoan(maTK);
        }

        /// <summary>Mở khóa tài khoản người dùng.</summary>
        public static DataTable MoKhoaTaiKhoan(int maTK)
        {
            return TaiKhoanDAL.MoKhoaTaiKhoan(maTK);
        }

        /// <summary>Lấy thông tin profile của người dùng hiện tại.</summary>
        public static DataTable GetProfile(int maTK)
        {
            return TaiKhoanDAL.GetProfile(maTK);
        }

        /// <summary>
        /// Hash mật khẩu bằng SHA-256. Phương thức public để các BLL khác (NhanVienBLL) dùng chung.
        /// </summary>
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
