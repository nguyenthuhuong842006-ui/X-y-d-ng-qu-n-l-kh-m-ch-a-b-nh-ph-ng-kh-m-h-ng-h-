using System.Data;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.DAL
{
    /// <summary>
    /// Data Access Layer cho TaiKhoan — bọc các stored procedure xác thực và tài khoản.
    /// Không chứa business logic, không có try/catch.
    /// </summary>
    public static class TaiKhoanDAL
    {
        /// <summary>sp_DangNhap — xác thực đăng nhập. Trả về KetQua, ThongBao, MaTK, VaiTro, TenNhanVien, MaNhanVien, LoaiBacSi.</summary>
        public static DataTable DangNhap(string tenDangNhap, string matKhauHash)
        {
            return DatabaseHelper.ExecuteSP("sp_DangNhap",
                DatabaseHelper.CreateParameter("@TenDangNhap", tenDangNhap),
                DatabaseHelper.CreateParameter("@MatKhau", matKhauHash));
        }

        /// <summary>sp_DoiMatKhau — đổi mật khẩu. Trả về KetQua, ThongBao.</summary>
        public static DataTable DoiMatKhau(int maTK, string matKhauCuHash, string matKhauMoiHash)
        {
            return DatabaseHelper.ExecuteSP("sp_DoiMatKhau",
                DatabaseHelper.CreateParameter("@MaTK", maTK),
                DatabaseHelper.CreateParameter("@MatKhauCu", matKhauCuHash),
                DatabaseHelper.CreateParameter("@MatKhauMoi", matKhauMoiHash));
        }

        /// <summary>sp_KhoaTaiKhoan — khóa tài khoản.</summary>
        public static DataTable KhoaTaiKhoan(int maTK)
        {
            return DatabaseHelper.ExecuteSP("sp_KhoaTaiKhoan",
                DatabaseHelper.CreateParameter("@MaTK", maTK));
        }

        /// <summary>sp_MoKhoaTaiKhoan — mở khóa tài khoản.</summary>
        public static DataTable MoKhoaTaiKhoan(int maTK)
        {
            return DatabaseHelper.ExecuteSP("sp_MoKhoaTaiKhoan",
                DatabaseHelper.CreateParameter("@MaTK", maTK));
        }

        /// <summary>sp_GetProfile — lấy thông tin profile của người dùng.</summary>
        public static DataTable GetProfile(int maTK)
        {
            return DatabaseHelper.ExecuteSP("sp_GetProfile",
                DatabaseHelper.CreateParameter("@MaTK", maTK));
        }
    }
}
