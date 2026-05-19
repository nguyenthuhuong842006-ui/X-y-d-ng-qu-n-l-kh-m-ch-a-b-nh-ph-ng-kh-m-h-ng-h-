using System;
using System.Data;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.DAL
{
    /// <summary>
    /// Data Access Layer cho BenhNhan — bọc các stored procedure quản lý bệnh nhân.
    /// Không chứa business logic, không có try/catch.
    /// </summary>
    public static class BenhNhanDAL
    {
        /// <summary>sp_TimBenhNhan — tìm bệnh nhân theo CCCD hoặc SĐT.</summary>
        public static DataTable TimBenhNhan(string timKiem)
        {
            return DatabaseHelper.ExecuteSP("sp_TimBenhNhan",
                DatabaseHelper.CreateParameter("@TimKiem", timKiem));
        }

        /// <summary>sp_GetBenhNhanByID — lấy thông tin bệnh nhân theo ID.</summary>
        public static DataTable GetById(int maBN)
        {
            return DatabaseHelper.ExecuteSP("sp_GetBenhNhanByID",
                DatabaseHelper.CreateParameter("@MaBN", maBN));
        }

        /// <summary>sp_GetAllBenhNhan — lấy danh sách bệnh nhân với filter tùy chọn.</summary>
        public static DataTable GetAll(string gioiTinh = null, string trangThai = null,
            DateTime? ngaySinhTu = null, DateTime? ngaySinhDen = null)
        {
            return DatabaseHelper.ExecuteSP("sp_GetAllBenhNhan",
                DatabaseHelper.CreateParameter("@GioiTinh", (object)gioiTinh ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@TrangThai", (object)trangThai ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@NgaySinhTu", (object)ngaySinhTu ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@NgaySinhDen", (object)ngaySinhDen ?? DBNull.Value));
        }

        /// <summary>sp_ThemBenhNhan — thêm bệnh nhân mới. Trả về KetQua, ThongBao, MaBN.</summary>
        public static DataTable Them(string tenBN, string cccd, DateTime ngaySinh,
            string gioiTinh, string soDienThoai, string diaChi)
        {
            return DatabaseHelper.ExecuteSP("sp_ThemBenhNhan",
                DatabaseHelper.CreateParameter("@TenBN", tenBN),
                DatabaseHelper.CreateParameter("@CCCD", cccd),
                DatabaseHelper.CreateParameter("@NgaySinh", ngaySinh),
                DatabaseHelper.CreateParameter("@GioiTinh", gioiTinh),
                DatabaseHelper.CreateParameter("@SoDienThoai", soDienThoai),
                DatabaseHelper.CreateParameter("@DiaChi", diaChi));
        }

        /// <summary>sp_CapNhatBenhNhan — cập nhật thông tin bệnh nhân.</summary>
        public static DataTable CapNhat(int maBN, string tenBN, DateTime ngaySinh,
            string gioiTinh, string soDienThoai, string diaChi)
        {
            return DatabaseHelper.ExecuteSP("sp_CapNhatBenhNhan",
                DatabaseHelper.CreateParameter("@MaBN", maBN),
                DatabaseHelper.CreateParameter("@TenBN", tenBN),
                DatabaseHelper.CreateParameter("@NgaySinh", ngaySinh),
                DatabaseHelper.CreateParameter("@GioiTinh", gioiTinh),
                DatabaseHelper.CreateParameter("@SoDienThoai", soDienThoai),
                DatabaseHelper.CreateParameter("@DiaChi", diaChi));
        }

        /// <summary>sp_XoaMem_BenhNhan — xóa mềm bệnh nhân (đặt TrangThai = Ngừng hoạt động).</summary>
        public static DataTable XoaMem(int maBN)
        {
            return DatabaseHelper.ExecuteSP("sp_XoaMem_BenhNhan",
                DatabaseHelper.CreateParameter("@MaBN", maBN));
        }

        /// <summary>sp_KhoiPhuc_BenhNhan — khôi phục bệnh nhân đã xóa mềm.</summary>
        public static DataTable KhoiPhuc(int maBN)
        {
            return DatabaseHelper.ExecuteSP("sp_KhoiPhuc_BenhNhan",
                DatabaseHelper.CreateParameter("@MaBN", maBN));
        }

        /// <summary>sp_KiemTraQuyenSuaBN — kiểm tra quyền sửa bệnh nhân theo vai trò.</summary>
        public static DataTable KiemTraQuyenSua(int maBN, string vaiTro)
        {
            return DatabaseHelper.ExecuteSP("sp_KiemTraQuyenSuaBN",
                DatabaseHelper.CreateParameter("@MaBN", maBN),
                DatabaseHelper.CreateParameter("@VaiTro", vaiTro));
        }

        /// <summary>sp_GetLichSuKham_BenhNhan — lấy lịch sử khám của bệnh nhân.</summary>
        public static DataTable GetLichSuKham(int maBN)
        {
            return DatabaseHelper.ExecuteSP("sp_GetLichSuKham_BenhNhan",
                DatabaseHelper.CreateParameter("@MaBN", maBN));
        }
    }
}
