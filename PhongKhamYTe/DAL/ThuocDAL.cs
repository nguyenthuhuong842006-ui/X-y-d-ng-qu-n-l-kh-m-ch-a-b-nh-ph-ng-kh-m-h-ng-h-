using System;
using System.Data;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.DAL
{
    /// <summary>
    /// Data Access Layer cho Thuoc và DonThuoc — bọc stored procedures danh mục thuốc và đơn thuốc.
    /// Không chứa business logic, không có try/catch.
    /// </summary>
    public static class ThuocDAL
    {
        /// <summary>sp_GetAllThuoc — lấy danh sách thuốc với filter tùy chọn.</summary>
        public static DataTable GetAll(string tenThuoc = null, string nhaSanXuat = null)
        {
            return DatabaseHelper.ExecuteSP("sp_GetAllThuoc",
                DatabaseHelper.CreateParameter("@TenThuoc", (object)tenThuoc ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@NhaSanXuat", (object)nhaSanXuat ?? DBNull.Value));
        }

        /// <summary>sp_GetDanhSachNhaSanXuat — lấy danh sách nhà sản xuất thuốc.</summary>
        public static DataTable GetDanhSachNhaSX()
        {
            return DatabaseHelper.ExecuteSP("sp_GetDanhSachNhaSanXuat");
        }

        /// <summary>sp_ThemThuoc — thêm thuốc mới. Trả về KetQua, ThongBao, MaThuoc.</summary>
        public static DataTable Them(string tenThuoc, string donVi, string nhaSanXuat, string moTa)
        {
            return DatabaseHelper.ExecuteSP("sp_ThemThuoc",
                DatabaseHelper.CreateParameter("@TenThuoc", tenThuoc),
                DatabaseHelper.CreateParameter("@DonVi", donVi),
                DatabaseHelper.CreateParameter("@NhaSanXuat", nhaSanXuat),
                DatabaseHelper.CreateParameter("@MoTa", moTa));
        }

        /// <summary>sp_SuaThuoc — cập nhật thông tin thuốc.</summary>
        public static DataTable Sua(int maThuoc, string tenThuoc, string donVi, string nhaSanXuat, string moTa)
        {
            return DatabaseHelper.ExecuteSP("sp_SuaThuoc",
                DatabaseHelper.CreateParameter("@MaThuoc", maThuoc),
                DatabaseHelper.CreateParameter("@TenThuoc", tenThuoc),
                DatabaseHelper.CreateParameter("@DonVi", donVi),
                DatabaseHelper.CreateParameter("@NhaSanXuat", nhaSanXuat),
                DatabaseHelper.CreateParameter("@MoTa", moTa));
        }

        /// <summary>sp_XoaThuoc — xóa thuốc khỏi danh mục.</summary>
        public static DataTable Xoa(int maThuoc)
        {
            return DatabaseHelper.ExecuteSP("sp_XoaThuoc",
                DatabaseHelper.CreateParameter("@MaThuoc", maThuoc));
        }

        /// <summary>sp_LuuDonThuoc — lưu đơn thuốc (danh sách JSON). Trả về KetQua, ThongBao, MaDon.</summary>
        public static DataTable LuuDonThuoc(int maPK, string danhSachThuocJson)
        {
            return DatabaseHelper.ExecuteSP("sp_LuuDonThuoc",
                DatabaseHelper.CreateParameter("@MaPK", maPK),
                DatabaseHelper.CreateParameter("@DanhSachThuoc", danhSachThuocJson));
        }

        /// <summary>sp_GetDonThuoc — lấy đơn thuốc (nhiều result set). Trả về DataSet.</summary>
        public static DataSet GetDonThuoc(int maPK)
        {
            return DatabaseHelper.ExecuteSPMultipleResults("sp_GetDonThuoc",
                DatabaseHelper.CreateParameter("@MaPK", maPK));
        }
    }
}
