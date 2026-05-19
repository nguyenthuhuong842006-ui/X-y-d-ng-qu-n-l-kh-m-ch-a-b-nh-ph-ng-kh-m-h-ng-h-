using System;
using System.Data;
using PhongKhamYTe.DAL;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.BLL
{
    /// <summary>
    /// Business Logic Layer cho Lịch khám và Đợt khám.
    /// Xử lý role-based filtering (BS chỉ thấy lịch của mình).
    /// </summary>
    public static class LichKhamBLL
    {
        /// <summary>Kiểm tra bệnh nhân có đợt khám đang mở không.</summary>
        public static DataTable KiemTraDotDangMo(int maBN)
        {
            return LichKhamDAL.KiemTraDotDangMo(maBN);
        }

        /// <summary>Tạo đợt khám mới. Trả về KetQua, ThongBao, MaDot.</summary>
        public static DataTable TaoDotKham(int maBN, string loaiDot, string maLT)
        {
            return LichKhamDAL.TaoDotKham(maBN, loaiDot, maLT);
        }

        /// <summary>Tạo lịch khám trong đợt. Trả về KetQua, ThongBao, MaLich.</summary>
        public static DataTable TaoLichKhamTrongDot(string maDot, string maBS, DateTime ngayKham, string loaiLich)
        {
            return LichKhamDAL.TaoLichKhamTrongDot(maDot, maBS, ngayKham, loaiLich);
        }

        /// <summary>Lấy danh sách bác sĩ khả dụng theo ngày và loại bác sĩ.</summary>
        public static DataTable GetBacSiKhaDung(DateTime ngayKham, string loaiBacSi)
        {
            return LichKhamDAL.GetBacSiKhaDung(ngayKham, loaiBacSi);
        }

        /// <summary>Hủy lịch khám. NguoiThucHien lấy từ SessionManager.</summary>
        public static DataTable HuyLichKham(int maLich, string lyDo = null)
        {
            return LichKhamDAL.HuyLichKham(maLich, SessionManager.TenDangNhap, lyDo);
        }

        /// <summary>Đánh dấu bệnh nhân không đến.</summary>
        public static DataTable DanhDauKhongDen(int maLich)
        {
            return LichKhamDAL.DanhDauKhongDen(maLich);
        }

        /// <summary>Lấy danh sách lịch khám trong một đợt.</summary>
        public static DataTable LayLichKhamTheoDot(string maDot)
        {
            return LichKhamDAL.LayLichKhamTheoDot(maDot);
        }

        /// <summary>
        /// Lấy lịch khám hôm nay. Nếu người dùng là BS thì chỉ lấy lịch của BS đó.
        /// </summary>
        public static DataTable LayLichKhamHomNay()
        {
            string maBS = SessionManager.IsBacSi ? SessionManager.MaNhanVien : null;
            return LichKhamDAL.LayLichKhamHomNay(maBS, DateTime.Today);
        }

        /// <summary>Dời ngày khám sang ngày mới.</summary>
        public static DataTable DoiLich(int maLich, DateTime ngayKhamMoi)
        {
            return LichKhamDAL.DoiLich(maLich, ngayKhamMoi);
        }

        /// <summary>Chuyển lịch khám sang bác sĩ khác.</summary>
        public static DataTable DoiBS(int maLich, string maBSMoi)
        {
            return LichKhamDAL.DoiBS(maLich, maBSMoi);
        }

        /// <summary>Chuyển phòng khám.</summary>
        public static DataTable ChuyenPhong(int maLich, string maBSNhan, DateTime ngayKhamMoi, string lyDo)
        {
            return LichKhamDAL.ChuyenPhong(maLich, maBSNhan, ngayKhamMoi, lyDo);
        }

        /// <summary>Hủy toàn bộ đợt khám. NguoiThucHien lấy từ SessionManager.</summary>
        public static DataTable HuyDotKham(string maDot, string lyDo)
        {
            return LichKhamDAL.HuyDotKham(maDot, lyDo, SessionManager.TenDangNhap);
        }

        /// <summary>
        /// Lấy thống kê dashboard (TongLich, ChoKham, DaKham, v.v.).
        /// Nếu người dùng là BS thì chỉ thống kê lịch của BS đó.
        /// </summary>
        public static DataTable GetDashboardStats(DateTime ngayKham)
        {
            string maBS = SessionManager.IsBacSi ? SessionManager.MaNhanVien : null;
            return LichKhamDAL.ThongKeLichKhamHomNay(ngayKham, maBS);
        }

        /// <summary>
        /// Lấy danh sách lịch khám trên dashboard.
        /// Nếu người dùng là BS thì chỉ lấy lịch của BS đó.
        /// </summary>
        public static DataTable GetDanhSachLichKhamHomNay(DateTime ngayKham)
        {
            string maBS = SessionManager.IsBacSi ? SessionManager.MaNhanVien : null;
            return LichKhamDAL.LayDanhSachLichKhamTheoNgay(ngayKham, maBS);
        }

        /// <summary>Lấy thông tin chi tiết một lịch khám.</summary>
        public static DataTable GetLichKhamById(int maLich)
        {
            return LichKhamDAL.GetLichKhamById(maLich);
        }

        /// <summary>Lấy lịch sử thay đổi trạng thái của lịch khám.</summary>
        public static DataTable GetLichSuTrangThai(int maLich)
        {
            return LichKhamDAL.GetLichSuTrangThai(maLich);
        }
    }
}
