using System;
using System.Data;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.DAL
{
    /// <summary>
    /// Data Access Layer cho LichKham và DotKham — bọc stored procedures đặt lịch, hủy lịch, thống kê.
    /// Không chứa business logic, không có try/catch.
    /// </summary>
    public static class LichKhamDAL
    {
        /// <summary>sp_KiemTraDotDangMo — kiểm tra bệnh nhân có đợt khám đang mở không.</summary>
        public static DataTable KiemTraDotDangMo(int maBN)
        {
            return DatabaseHelper.ExecuteSP("sp_KiemTraDotDangMo",
                DatabaseHelper.CreateParameter("@MaBN", maBN));
        }

        /// <summary>sp_TaoDotKham — tạo đợt khám mới. Trả về KetQua, ThongBao, MaDot.</summary>
        public static DataTable TaoDotKham(int maBN, string loaiDot, string maLT)
        {
            return DatabaseHelper.ExecuteSP("sp_TaoDotKham",
                DatabaseHelper.CreateParameter("@MaBN", maBN),
                DatabaseHelper.CreateParameter("@LoaiDot", loaiDot),
                DatabaseHelper.CreateParameter("@MaLT", maLT));
        }

        /// <summary>sp_TaoLichKhamTrongDot — tạo lịch khám trong đợt. Trả về KetQua, ThongBao, MaLich.</summary>
        public static DataTable TaoLichKhamTrongDot(string maDot, string maBS, DateTime ngayKham, string loaiLich)
        {
            return DatabaseHelper.ExecuteSP("sp_TaoLichKhamTrongDot",
                DatabaseHelper.CreateParameter("@MaDot", maDot),
                DatabaseHelper.CreateParameter("@MaBS", maBS),
                DatabaseHelper.CreateParameter("@NgayKham", ngayKham),
                DatabaseHelper.CreateParameter("@LoaiLich", loaiLich));
        }

        /// <summary>sp_GetBacSiKhaDung — lấy danh sách bác sĩ khả dụng theo ngày và loại.</summary>
        public static DataTable GetBacSiKhaDung(DateTime ngayKham, string loaiBacSi)
        {
            return DatabaseHelper.ExecuteSP("sp_GetBacSiKhaDung",
                DatabaseHelper.CreateParameter("@NgayKham", ngayKham),
                DatabaseHelper.CreateParameter("@LoaiBacSi", loaiBacSi));
        }

        /// <summary>sp_HuyLichKham — hủy lịch khám.</summary>
        public static DataTable HuyLichKham(int maLich, string nguoiThucHien, string lyDo = null)
        {
            return DatabaseHelper.ExecuteSP("sp_HuyLichKham",
                DatabaseHelper.CreateParameter("@MaLich", maLich),
                DatabaseHelper.CreateParameter("@NguoiThucHien", nguoiThucHien),
                DatabaseHelper.CreateParameter("@LyDo", (object)lyDo ?? DBNull.Value));
        }

        /// <summary>sp_DanhDauKhongDen — đánh dấu bệnh nhân không đến.</summary>
        public static DataTable DanhDauKhongDen(int maLich)
        {
            return DatabaseHelper.ExecuteSP("sp_DanhDauKhongDen",
                DatabaseHelper.CreateParameter("@MaLich", maLich));
        }

        /// <summary>sp_LayLichKhamTheoDot — lấy danh sách lịch khám trong một đợt.</summary>
        public static DataTable LayLichKhamTheoDot(string maDot)
        {
            return DatabaseHelper.ExecuteSP("sp_LayLichKhamTheoDot",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_LayLichKhamHomNay — lấy lịch khám hôm nay (có thể lọc theo BS).</summary>
        public static DataTable LayLichKhamHomNay(string maBS, DateTime ngayKham)
        {
            return DatabaseHelper.ExecuteSP("sp_LayLichKhamHomNay",
                DatabaseHelper.CreateParameter("@MaBS", maBS),
                DatabaseHelper.CreateParameter("@NgayKham", ngayKham));
        }

        /// <summary>sp_BacSi_DoiLich — bác sĩ dời ngày khám.</summary>
        public static DataTable DoiLich(int maLich, DateTime ngayKhamMoi)
        {
            return DatabaseHelper.ExecuteSP("sp_BacSi_DoiLich",
                DatabaseHelper.CreateParameter("@MaLich", maLich),
                DatabaseHelper.CreateParameter("@NgayKhamMoi", ngayKhamMoi));
        }

        /// <summary>sp_BacSi_DoiBS — bác sĩ chuyển lịch sang bác sĩ khác.</summary>
        public static DataTable DoiBS(int maLich, string maBSMoi)
        {
            return DatabaseHelper.ExecuteSP("sp_BacSi_DoiBS",
                DatabaseHelper.CreateParameter("@MaLich", maLich),
                DatabaseHelper.CreateParameter("@MaBSMoi", maBSMoi));
        }

        /// <summary>sp_BacSi_ChuyenPhong — bác sĩ chuyển phòng.</summary>
        public static DataTable ChuyenPhong(int maLich, string maBSNhan, DateTime ngayKhamMoi, string lyDo)
        {
            return DatabaseHelper.ExecuteSP("sp_BacSi_ChuyenPhong",
                DatabaseHelper.CreateParameter("@MaLich", maLich),
                DatabaseHelper.CreateParameter("@MaBSNhan", maBSNhan),
                DatabaseHelper.CreateParameter("@NgayKhamMoi", ngayKhamMoi),
                DatabaseHelper.CreateParameter("@LyDo", lyDo));
        }

        /// <summary>sp_BacSi_HuyDotKham — bác sĩ hủy toàn bộ đợt khám.</summary>
        public static DataTable HuyDotKham(string maDot, string lyDo, string nguoiThucHien)
        {
            return DatabaseHelper.ExecuteSP("sp_BacSi_HuyDotKham",
                DatabaseHelper.CreateParameter("@MaDot", maDot),
                DatabaseHelper.CreateParameter("@LyDo", lyDo),
                DatabaseHelper.CreateParameter("@NguoiThucHien", nguoiThucHien));
        }

        /// <summary>sp_ThongKeLichKhamHomNay — lấy thống kê lịch khám (TongLich, ChoKham, DaKham, v.v.).</summary>
        public static DataTable ThongKeLichKhamHomNay(DateTime ngayKham, string maBS = null)
        {
            return DatabaseHelper.ExecuteSP("sp_ThongKeLichKhamHomNay",
                DatabaseHelper.CreateParameter("@NgayKham", ngayKham),
                DatabaseHelper.CreateParameter("@MaBS", (object)maBS ?? DBNull.Value));
        }

        /// <summary>sp_LayDanhSachLichKhamTheoNgay — lấy danh sách lịch khám theo ngày.</summary>
        public static DataTable LayDanhSachLichKhamTheoNgay(DateTime ngayKham, string maBS = null)
        {
            return DatabaseHelper.ExecuteSP("sp_LayDanhSachLichKhamTheoNgay",
                DatabaseHelper.CreateParameter("@NgayKham", ngayKham),
                DatabaseHelper.CreateParameter("@MaBS", (object)maBS ?? DBNull.Value));
        }

        /// <summary>sp_GetLichKhamByID — lấy thông tin chi tiết một lịch khám.</summary>
        public static DataTable GetLichKhamById(int maLich)
        {
            return DatabaseHelper.ExecuteSP("sp_GetLichKhamByID",
                DatabaseHelper.CreateParameter("@MaLich", maLich));
        }

        /// <summary>sp_GetLichSuTrangThai — lấy lịch sử thay đổi trạng thái của lịch khám.</summary>
        public static DataTable GetLichSuTrangThai(int maLich)
        {
            return DatabaseHelper.ExecuteSP("sp_GetLichSuTrangThai",
                DatabaseHelper.CreateParameter("@MaLich", maLich));
        }
    }
}
