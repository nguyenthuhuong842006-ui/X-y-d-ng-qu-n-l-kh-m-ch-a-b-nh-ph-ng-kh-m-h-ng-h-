using System.Data;
using PhongKhamYTe.DAL;

namespace PhongKhamYTe.BLL
{
    /// <summary>
    /// Business Logic Layer cho Nhân viên (BacSi, LeTan, QuanLy, ChuyenKhoa).
    /// Hash mật khẩu khi tạo/thêm nhân viên mới bằng AuthBLL.HashPassword.
    /// </summary>
    public static class NhanVienBLL
    {
        // ===================== BAC SI =====================

        /// <summary>Lấy danh sách bác sĩ với filter tùy chọn.</summary>
        public static DataTable GetAllBacSi(int? maCK = null, string loaiBacSi = null,
            string gioiTinh = null, string trangThai = null)
        {
            return NhanVienDAL.GetAllBacSi(maCK, loaiBacSi, gioiTinh, trangThai);
        }

        /// <summary>Thêm bác sĩ mới kèm tài khoản. Mật khẩu được hash tự động.</summary>
        public static DataTable ThemBacSi(string tenDangNhap, string matKhau,
            string tenBS, int maCK, string loaiBacSi, string soPhong, string gioiTinh, string soDT)
        {
            string hash = AuthBLL.HashPassword(matKhau);
            return NhanVienDAL.ThemBacSi(tenDangNhap, hash, tenBS, maCK, loaiBacSi, soPhong, gioiTinh, soDT);
        }

        /// <summary>Cập nhật thông tin bác sĩ.</summary>
        public static DataTable SuaBacSi(string maBS, string tenBS, int maCK,
            string loaiBacSi, string soPhong, string gioiTinh, string soDT)
        {
            return NhanVienDAL.SuaBacSi(maBS, tenBS, maCK, loaiBacSi, soPhong, gioiTinh, soDT);
        }

        /// <summary>Xóa mềm bác sĩ.</summary>
        public static DataTable XoaMemBacSi(string maBS)
        {
            return NhanVienDAL.XoaMemBacSi(maBS);
        }

        /// <summary>Khôi phục bác sĩ đã xóa mềm.</summary>
        public static DataTable KhoiPhucBacSi(string maBS)
        {
            return NhanVienDAL.KhoiPhucBacSi(maBS);
        }

        /// <summary>Lấy hiệu suất bác sĩ.</summary>
        public static DataTable GetHieuSuatBacSi(string maBS)
        {
            return NhanVienDAL.GetHieuSuatBacSi(maBS);
        }

        // ===================== LE TAN =====================

        /// <summary>Lấy danh sách lễ tân.</summary>
        public static DataTable GetAllLeTan(string trangThai = null)
        {
            return NhanVienDAL.GetAllLeTan(trangThai);
        }

        /// <summary>Thêm lễ tân mới kèm tài khoản. Mật khẩu được hash tự động.</summary>
        public static DataTable ThemLeTan(string tenDangNhap, string matKhau, string tenLT, string soDT)
        {
            string hash = AuthBLL.HashPassword(matKhau);
            return NhanVienDAL.ThemLeTan(tenDangNhap, hash, tenLT, soDT);
        }

        /// <summary>Cập nhật thông tin lễ tân.</summary>
        public static DataTable SuaLeTan(string maLT, string tenLT, string soDT)
        {
            return NhanVienDAL.SuaLeTan(maLT, tenLT, soDT);
        }

        /// <summary>Xóa mềm lễ tân.</summary>
        public static DataTable XoaMemLeTan(string maLT)
        {
            return NhanVienDAL.XoaMemLeTan(maLT);
        }

        /// <summary>Khôi phục lễ tân đã xóa mềm.</summary>
        public static DataTable KhoiPhucLeTan(string maLT)
        {
            return NhanVienDAL.KhoiPhucLeTan(maLT);
        }

        // ===================== QUAN LY =====================

        /// <summary>Lấy danh sách quản lý.</summary>
        public static DataTable GetAllQuanLy(string trangThai = null)
        {
            return NhanVienDAL.GetAllQuanLy(trangThai);
        }

        /// <summary>Tạo tài khoản quản lý mới. Mật khẩu được hash tự động.</summary>
        public static DataTable TaoTaiKhoanQuanLy(string tenDangNhap, string matKhau, string tenQL, string soDT)
        {
            string hash = AuthBLL.HashPassword(matKhau);
            return NhanVienDAL.TaoTaiKhoanQuanLy(tenDangNhap, hash, tenQL, soDT);
        }

        /// <summary>Xóa mềm quản lý.</summary>
        public static DataTable XoaMemQuanLy(string maQL)
        {
            return NhanVienDAL.XoaMemQuanLy(maQL);
        }

        /// <summary>Khôi phục quản lý đã xóa mềm.</summary>
        public static DataTable KhoiPhucQuanLy(string maQL)
        {
            return NhanVienDAL.KhoiPhucQuanLy(maQL);
        }

        // ===================== CHUYEN KHOA =====================

        /// <summary>Lấy danh sách chuyên khoa.</summary>
        public static DataTable GetAllChuyenKhoa()
        {
            return NhanVienDAL.GetAllChuyenKhoa();
        }
    }
}
