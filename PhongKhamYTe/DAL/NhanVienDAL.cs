using System;
using System.Data;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.DAL
{
    /// <summary>
    /// Data Access Layer cho Nhân viên — bọc stored procedures cho BacSi, LeTan, QuanLy và ChuyenKhoa.
    /// Không chứa business logic, không có try/catch.
    /// </summary>
    public static class NhanVienDAL
    {
        // ===================== BAC SI =====================

        /// <summary>sp_GetAllBacSi — lấy danh sách bác sĩ với filter tùy chọn.</summary>
        public static DataTable GetAllBacSi(int? maCK = null, string loaiBacSi = null,
            string gioiTinh = null, string trangThai = null)
        {
            return DatabaseHelper.ExecuteSP("sp_GetAllBacSi",
                DatabaseHelper.CreateParameter("@MaCK", (object)maCK ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@LoaiBacSi", (object)loaiBacSi ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@GioiTinh", (object)gioiTinh ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@TrangThai", (object)trangThai ?? DBNull.Value));
        }

        /// <summary>sp_ThemBacSi_Full — thêm bác sĩ mới kèm tài khoản. Trả về KetQua, ThongBao, MaBS.</summary>
        public static DataTable ThemBacSi(string tenDangNhap, string matKhauHash,
            string tenBS, int maCK, string loaiBacSi, string soPhong, string gioiTinh, string soDT)
        {
            return DatabaseHelper.ExecuteSP("sp_ThemBacSi_Full",
                DatabaseHelper.CreateParameter("@TenDangNhap", tenDangNhap),
                DatabaseHelper.CreateParameter("@MatKhau", matKhauHash),
                DatabaseHelper.CreateParameter("@TenBS", tenBS),
                DatabaseHelper.CreateParameter("@MaCK", maCK),
                DatabaseHelper.CreateParameter("@LoaiBacSi", loaiBacSi),
                DatabaseHelper.CreateParameter("@SoPhong", soPhong),
                DatabaseHelper.CreateParameter("@GioiTinh", gioiTinh),
                DatabaseHelper.CreateParameter("@SoDT", soDT));
        }

        /// <summary>sp_SuaBacSi — cập nhật thông tin bác sĩ.</summary>
        public static DataTable SuaBacSi(string maBS, string tenBS, int maCK,
            string loaiBacSi, string soPhong, string gioiTinh, string soDT)
        {
            return DatabaseHelper.ExecuteSP("sp_SuaBacSi",
                DatabaseHelper.CreateParameter("@MaBS", maBS),
                DatabaseHelper.CreateParameter("@TenBS", tenBS),
                DatabaseHelper.CreateParameter("@MaCK", maCK),
                DatabaseHelper.CreateParameter("@LoaiBacSi", loaiBacSi),
                DatabaseHelper.CreateParameter("@SoPhong", soPhong),
                DatabaseHelper.CreateParameter("@GioiTinh", gioiTinh),
                DatabaseHelper.CreateParameter("@SoDT", soDT));
        }

        /// <summary>sp_XoaMem_BacSi — xóa mềm bác sĩ.</summary>
        public static DataTable XoaMemBacSi(string maBS)
        {
            return DatabaseHelper.ExecuteSP("sp_XoaMem_BacSi",
                DatabaseHelper.CreateParameter("@MaBS", maBS));
        }

        /// <summary>sp_KhoiPhuc_BacSi — khôi phục bác sĩ đã xóa mềm.</summary>
        public static DataTable KhoiPhucBacSi(string maBS)
        {
            return DatabaseHelper.ExecuteSP("sp_KhoiPhuc_BacSi",
                DatabaseHelper.CreateParameter("@MaBS", maBS));
        }

        /// <summary>sp_GetHieuSuat_BacSi — lấy hiệu suất bác sĩ.</summary>
        public static DataTable GetHieuSuatBacSi(string maBS)
        {
            return DatabaseHelper.ExecuteSP("sp_GetHieuSuat_BacSi",
                DatabaseHelper.CreateParameter("@MaBS", maBS));
        }

        // ===================== LE TAN =====================

        /// <summary>sp_GetAllLeTan — lấy danh sách lễ tân.</summary>
        public static DataTable GetAllLeTan(string trangThai = null)
        {
            return DatabaseHelper.ExecuteSP("sp_GetAllLeTan",
                DatabaseHelper.CreateParameter("@TrangThai", (object)trangThai ?? DBNull.Value));
        }

        /// <summary>sp_ThemLeTan_Full — thêm lễ tân mới kèm tài khoản. Trả về KetQua, ThongBao, MaLT.</summary>
        public static DataTable ThemLeTan(string tenDangNhap, string matKhauHash,
            string tenLT, string soDT)
        {
            return DatabaseHelper.ExecuteSP("sp_ThemLeTan_Full",
                DatabaseHelper.CreateParameter("@TenDangNhap", tenDangNhap),
                DatabaseHelper.CreateParameter("@MatKhau", matKhauHash),
                DatabaseHelper.CreateParameter("@TenLT", tenLT),
                DatabaseHelper.CreateParameter("@SoDT", soDT));
        }

        /// <summary>sp_SuaLeTan — cập nhật thông tin lễ tân.</summary>
        public static DataTable SuaLeTan(string maLT, string tenLT, string soDT)
        {
            return DatabaseHelper.ExecuteSP("sp_SuaLeTan",
                DatabaseHelper.CreateParameter("@MaLT", maLT),
                DatabaseHelper.CreateParameter("@TenLT", tenLT),
                DatabaseHelper.CreateParameter("@SoDT", soDT));
        }

        /// <summary>sp_XoaMem_LeTan — xóa mềm lễ tân.</summary>
        public static DataTable XoaMemLeTan(string maLT)
        {
            return DatabaseHelper.ExecuteSP("sp_XoaMem_LeTan",
                DatabaseHelper.CreateParameter("@MaLT", maLT));
        }

        /// <summary>sp_KhoiPhuc_LeTan — khôi phục lễ tân đã xóa mềm.</summary>
        public static DataTable KhoiPhucLeTan(string maLT)
        {
            return DatabaseHelper.ExecuteSP("sp_KhoiPhuc_LeTan",
                DatabaseHelper.CreateParameter("@MaLT", maLT));
        }

        // ===================== QUAN LY =====================

        /// <summary>sp_GetAllQuanLy — lấy danh sách quản lý.</summary>
        public static DataTable GetAllQuanLy(string trangThai = null)
        {
            return DatabaseHelper.ExecuteSP("sp_GetAllQuanLy",
                DatabaseHelper.CreateParameter("@TrangThai", (object)trangThai ?? DBNull.Value));
        }

        /// <summary>sp_TaoTaiKhoan_QuanLy — tạo tài khoản quản lý mới. Trả về KetQua, ThongBao, MaQL.</summary>
        public static DataTable TaoTaiKhoanQuanLy(string tenDangNhap, string matKhauHash,
            string tenQL, string soDT)
        {
            return DatabaseHelper.ExecuteSP("sp_TaoTaiKhoan_QuanLy",
                DatabaseHelper.CreateParameter("@TenDangNhap", tenDangNhap),
                DatabaseHelper.CreateParameter("@MatKhau", matKhauHash),
                DatabaseHelper.CreateParameter("@TenQL", tenQL),
                DatabaseHelper.CreateParameter("@SoDT", soDT));
        }

        /// <summary>sp_XoaMem_QuanLy — xóa mềm quản lý.</summary>
        public static DataTable XoaMemQuanLy(string maQL)
        {
            return DatabaseHelper.ExecuteSP("sp_XoaMem_QuanLy",
                DatabaseHelper.CreateParameter("@MaQL", maQL));
        }

        /// <summary>sp_KhoiPhuc_QuanLy — khôi phục quản lý đã xóa mềm.</summary>
        public static DataTable KhoiPhucQuanLy(string maQL)
        {
            return DatabaseHelper.ExecuteSP("sp_KhoiPhuc_QuanLy",
                DatabaseHelper.CreateParameter("@MaQL", maQL));
        }

        // ===================== CHUYEN KHOA =====================

        /// <summary>sp_GetAllChuyenKhoa — lấy danh sách chuyên khoa.</summary>
        public static DataTable GetAllChuyenKhoa()
        {
            return DatabaseHelper.ExecuteSP("sp_GetAllChuyenKhoa");
        }
    }
}
