using System;
using System.Data;
using PhongKhamYTe.DAL;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.BLL
{
    /// <summary>
    /// Business Logic Layer cho Bệnh nhân.
    /// </summary>
    public static class BenhNhanBLL
    {
        /// <summary>Tìm bệnh nhân theo CCCD hoặc SĐT.</summary>
        public static DataTable TimBenhNhan(string timKiem)
        {
            return BenhNhanDAL.TimBenhNhan(timKiem);
        }

        /// <summary>Lấy thông tin bệnh nhân theo ID.</summary>
        public static DataTable GetById(int maBN)
        {
            return BenhNhanDAL.GetById(maBN);
        }

        /// <summary>Lấy danh sách bệnh nhân với filter tùy chọn.</summary>
        public static DataTable GetAll(string gioiTinh = null, string trangThai = null,
            DateTime? ngaySinhTu = null, DateTime? ngaySinhDen = null)
        {
            return BenhNhanDAL.GetAll(gioiTinh, trangThai, ngaySinhTu, ngaySinhDen);
        }

        /// <summary>Thêm bệnh nhân mới. Trả về DataTable với KetQua, ThongBao, MaBN.</summary>
        public static DataTable Them(string tenBN, string cccd, DateTime ngaySinh,
            string gioiTinh, string soDienThoai, string diaChi)
        {
            return BenhNhanDAL.Them(tenBN, cccd, ngaySinh, gioiTinh, soDienThoai, diaChi);
        }

        /// <summary>Cập nhật thông tin bệnh nhân.</summary>
        public static DataTable CapNhat(int maBN, string tenBN, DateTime ngaySinh,
            string gioiTinh, string soDienThoai, string diaChi)
        {
            return BenhNhanDAL.CapNhat(maBN, tenBN, ngaySinh, gioiTinh, soDienThoai, diaChi);
        }

        /// <summary>Xóa mềm bệnh nhân.</summary>
        public static DataTable XoaMem(int maBN)
        {
            return BenhNhanDAL.XoaMem(maBN);
        }

        /// <summary>Khôi phục bệnh nhân đã xóa mềm.</summary>
        public static DataTable KhoiPhuc(int maBN)
        {
            return BenhNhanDAL.KhoiPhuc(maBN);
        }

        /// <summary>Kiểm tra quyền sửa bệnh nhân theo vai trò hiện tại (lấy từ SessionManager).</summary>
        public static DataTable KiemTraQuyenSua(int maBN)
        {
            return BenhNhanDAL.KiemTraQuyenSua(maBN, SessionManager.VaiTro);
        }

        /// <summary>Lấy lịch sử khám của bệnh nhân.</summary>
        public static DataTable GetLichSuKham(int maBN)
        {
            return BenhNhanDAL.GetLichSuKham(maBN);
        }
    }
}
