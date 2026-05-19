using System.Data;
using PhongKhamYTe.DAL;

namespace PhongKhamYTe.BLL
{
    /// <summary>
    /// Business Logic Layer cho Thuốc và Đơn thuốc.
    /// </summary>
    public static class ThuocBLL
    {
        /// <summary>Lấy danh sách thuốc với filter tùy chọn.</summary>
        public static DataTable GetAll(string tenThuoc = null, string nhaSanXuat = null)
        {
            return ThuocDAL.GetAll(tenThuoc, nhaSanXuat);
        }

        /// <summary>Lấy danh sách nhà sản xuất thuốc (dùng cho filter và autocomplete).</summary>
        public static DataTable GetDanhSachNhaSX()
        {
            return ThuocDAL.GetDanhSachNhaSX();
        }

        /// <summary>Thêm thuốc mới vào danh mục. Trả về KetQua, ThongBao, MaThuoc.</summary>
        public static DataTable Them(string tenThuoc, string donVi, string nhaSanXuat, string moTa)
        {
            return ThuocDAL.Them(tenThuoc, donVi, nhaSanXuat, moTa);
        }

        /// <summary>Cập nhật thông tin thuốc.</summary>
        public static DataTable Sua(int maThuoc, string tenThuoc, string donVi, string nhaSanXuat, string moTa)
        {
            return ThuocDAL.Sua(maThuoc, tenThuoc, donVi, nhaSanXuat, moTa);
        }

        /// <summary>Xóa thuốc khỏi danh mục.</summary>
        public static DataTable Xoa(int maThuoc)
        {
            return ThuocDAL.Xoa(maThuoc);
        }

        /// <summary>Lưu đơn thuốc (danh sách JSON). Trả về KetQua, ThongBao, MaDon.</summary>
        public static DataTable LuuDonThuoc(int maPK, string danhSachThuocJson)
        {
            return ThuocDAL.LuuDonThuoc(maPK, danhSachThuocJson);
        }

        /// <summary>Lấy đơn thuốc (DataSet nhiều result sets: thông tin đơn + chi tiết thuốc).</summary>
        public static DataSet GetDonThuoc(int maPK)
        {
            return ThuocDAL.GetDonThuoc(maPK);
        }

        /// <summary>Lấy thông tin phiếu khám theo MaPK (dùng khi mở form đơn thuốc).</summary>
        public static DataTable GetPhieuKhamByMaPK(int maPK)
        {
            return InAnDAL.GetPhieuKhamByMaPK(maPK);
        }
    }
}
