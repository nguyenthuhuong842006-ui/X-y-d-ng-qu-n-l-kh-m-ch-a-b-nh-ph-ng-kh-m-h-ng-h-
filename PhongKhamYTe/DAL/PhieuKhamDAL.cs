using System;
using System.Data;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.DAL
{
    /// <summary>
    /// Data Access Layer cho PhieuKham — bọc stored procedures khám bệnh, chỉ định CK, tổng hợp.
    /// Không chứa business logic, không có try/catch.
    /// </summary>
    public static class PhieuKhamDAL
    {
        /// <summary>sp_NhapChuanDoanBanDau — lưu chuẩn đoán ban đầu của BS chuẩn đoán.</summary>
        public static DataTable NhapChuanDoanBanDau(int maPK, string trieuChung, string ghiChu)
        {
            return DatabaseHelper.ExecuteSP("sp_NhapChuanDoanBanDau",
                DatabaseHelper.CreateParameter("@MaPK", maPK),
                DatabaseHelper.CreateParameter("@TrieuChung", trieuChung),
                DatabaseHelper.CreateParameter("@GhiChu", ghiChu));
        }

        /// <summary>sp_NhapKetQuaKham — lưu kết quả khám của BS chuyên khoa.</summary>
        public static DataTable NhapKetQuaKham(int maLich, string trieuChung, string chanDoan, string ghiChu)
        {
            return DatabaseHelper.ExecuteSP("sp_NhapKetQuaKham",
                DatabaseHelper.CreateParameter("@MaLich", maLich),
                DatabaseHelper.CreateParameter("@TrieuChung", trieuChung),
                DatabaseHelper.CreateParameter("@ChanDoan", chanDoan),
                DatabaseHelper.CreateParameter("@GhiChu", ghiChu));
        }

        /// <summary>sp_GetPhieuKhamByMaLich — lấy thông tin phiếu khám theo mã lịch.</summary>
        public static DataTable GetByMaLich(int maLich)
        {
            return DatabaseHelper.ExecuteSP("sp_GetPhieuKhamByMaLich",
                DatabaseHelper.CreateParameter("@MaLich", maLich));
        }

        /// <summary>sp_BacSi_ChiDinhTuDong — tự động chỉ định BS chuyên khoa ít lịch nhất.</summary>
        public static DataTable ChiDinhTuDong(int maCK, DateTime ngayKham, int gioiHanToiDa = 30)
        {
            return DatabaseHelper.ExecuteSP("sp_BacSi_ChiDinhTuDong",
                DatabaseHelper.CreateParameter("@MaCK", maCK),
                DatabaseHelper.CreateParameter("@NgayKham", ngayKham),
                DatabaseHelper.CreateParameter("@GioiHanToiDa", gioiHanToiDa));
        }

        /// <summary>sp_TaoLichKhamTrongDot (LoaiLich = "ChiDinhCK") — tạo lịch chuyên khoa trong đợt.</summary>
        public static DataTable TaoLichCK(string maDot, string maBS, DateTime ngayKham)
        {
            return DatabaseHelper.ExecuteSP("sp_TaoLichKhamTrongDot",
                DatabaseHelper.CreateParameter("@MaDot", maDot),
                DatabaseHelper.CreateParameter("@MaBS", maBS),
                DatabaseHelper.CreateParameter("@NgayKham", ngayKham),
                DatabaseHelper.CreateParameter("@LoaiLich", "ChiDinhCK"));
        }

        /// <summary>sp_GetLichCKTrongDot — lấy danh sách lịch chuyên khoa trong đợt.</summary>
        public static DataTable GetLichCKTrongDot(string maDot)
        {
            return DatabaseHelper.ExecuteSP("sp_GetLichCKTrongDot",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_BacSi_DoiLich — dời ngày khám chuyên khoa.</summary>
        public static DataTable DoiLichCK(int maLich, DateTime ngayKhamMoi)
        {
            return DatabaseHelper.ExecuteSP("sp_BacSi_DoiLich",
                DatabaseHelper.CreateParameter("@MaLich", maLich),
                DatabaseHelper.CreateParameter("@NgayKhamMoi", ngayKhamMoi));
        }

        /// <summary>sp_BacSi_DoiBS — chuyển lịch chuyên khoa sang BS khác.</summary>
        public static DataTable DoiBSCK(int maLich, string maBSMoi)
        {
            return DatabaseHelper.ExecuteSP("sp_BacSi_DoiBS",
                DatabaseHelper.CreateParameter("@MaLich", maLich),
                DatabaseHelper.CreateParameter("@MaBSMoi", maBSMoi));
        }

        /// <summary>sp_HuyLichKham — hủy lịch chuyên khoa.</summary>
        public static DataTable HuyLichCK(int maLich, string nguoiThucHien)
        {
            return DatabaseHelper.ExecuteSP("sp_HuyLichKham",
                DatabaseHelper.CreateParameter("@MaLich", maLich),
                DatabaseHelper.CreateParameter("@NguoiThucHien", nguoiThucHien),
                DatabaseHelper.CreateParameter("@LyDo", DBNull.Value));
        }

        /// <summary>sp_GetLichSuTrangThai — lấy log thay đổi trạng thái của lịch.</summary>
        public static DataTable GetLichSuTrangThai(int maLich)
        {
            return DatabaseHelper.ExecuteSP("sp_GetLichSuTrangThai",
                DatabaseHelper.CreateParameter("@MaLich", maLich));
        }

        /// <summary>sp_KiemTraDieuKienTongHop — kiểm tra điều kiện để lập phiếu tổng hợp.</summary>
        public static DataTable KiemTraDieuKienTongHop(string maDot)
        {
            return DatabaseHelper.ExecuteSP("sp_KiemTraDieuKienTongHop",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_GetKetQuaCKTrongDot — lấy kết quả các CK trong đợt.</summary>
        public static DataTable GetKetQuaCKTrongDot(string maDot)
        {
            return DatabaseHelper.ExecuteSP("sp_GetKetQuaCKTrongDot",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_GetPhieuKhamTongHop — lấy thông tin phiếu tổng hợp.</summary>
        public static DataTable GetPhieuKhamTongHop(string maDot)
        {
            return DatabaseHelper.ExecuteSP("sp_GetPhieuKhamTongHop",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_LapPhieuTongHop — lập phiếu tổng hợp cuối đợt.</summary>
        public static DataTable LapPhieuTongHop(string maDot, string ketLuan, string loiDan, string nguoiThucHien)
        {
            return DatabaseHelper.ExecuteSP("sp_LapPhieuTongHop",
                DatabaseHelper.CreateParameter("@MaDot", maDot),
                DatabaseHelper.CreateParameter("@KetLuan", ketLuan),
                DatabaseHelper.CreateParameter("@LoiDan", loiDan),
                DatabaseHelper.CreateParameter("@NguoiThucHien", nguoiThucHien));
        }

        /// <summary>sp_GetMaPKChuanDoan — lấy MaPK của BS chuẩn đoán trong đợt.</summary>
        public static DataTable GetMaPKChuanDoan(string maDot)
        {
            return DatabaseHelper.ExecuteSP("sp_GetMaPKChuanDoan",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_GetLichSuKham_ChoBacSi — lấy lịch sử khám của bệnh nhân cho BS xem.</summary>
        public static DataTable GetLichSuKhamChoBacSi(int maBN, string maDotHienTai)
        {
            return DatabaseHelper.ExecuteSP("sp_GetLichSuKham_ChoBacSi",
                DatabaseHelper.CreateParameter("@MaBN", maBN),
                DatabaseHelper.CreateParameter("@MaDotHienTai", maDotHienTai));
        }

        /// <summary>sp_TimPhieuKham — tìm phiếu khám theo từ khóa và khoảng ngày.</summary>
        public static DataTable TimPhieuKham(string timKiem, DateTime tuNgay, DateTime denNgay)
        {
            return DatabaseHelper.ExecuteSP("sp_TimPhieuKham",
                DatabaseHelper.CreateParameter("@TimKiem", (object)timKiem ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@TuNgay", tuNgay),
                DatabaseHelper.CreateParameter("@DenNgay", denNgay));
        }
    }
}
