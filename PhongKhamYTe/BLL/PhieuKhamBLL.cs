using System;
using System.Data;
using PhongKhamYTe.DAL;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.BLL
{
    /// <summary>
    /// Business Logic Layer cho Phiếu khám — khám bệnh, chỉ định CK, lập phiếu tổng hợp.
    /// </summary>
    public static class PhieuKhamBLL
    {
        /// <summary>Lưu chuẩn đoán ban đầu của BS chuẩn đoán.</summary>
        public static DataTable NhapChuanDoanBanDau(int maPK, string trieuChung, string ghiChu)
        {
            return PhieuKhamDAL.NhapChuanDoanBanDau(maPK, trieuChung, ghiChu);
        }

        /// <summary>Lưu kết quả khám của BS chuyên khoa.</summary>
        public static DataTable NhapKetQuaKham(int maLich, string trieuChung, string chanDoan, string ghiChu)
        {
            return PhieuKhamDAL.NhapKetQuaKham(maLich, trieuChung, chanDoan, ghiChu);
        }

        /// <summary>Lấy thông tin phiếu khám theo mã lịch.</summary>
        public static DataTable GetByMaLich(int maLich)
        {
            return PhieuKhamDAL.GetByMaLich(maLich);
        }

        /// <summary>Tự động chỉ định BS chuyên khoa ít lịch nhất.</summary>
        public static DataTable ChiDinhTuDong(int maCK, DateTime ngayKham, int gioiHanToiDa = 30)
        {
            return PhieuKhamDAL.ChiDinhTuDong(maCK, ngayKham, gioiHanToiDa);
        }

        /// <summary>Tạo lịch chuyên khoa trong đợt.</summary>
        public static DataTable TaoLichCK(string maDot, string maBS, DateTime ngayKham)
        {
            return PhieuKhamDAL.TaoLichCK(maDot, maBS, ngayKham);
        }

        /// <summary>Lấy danh sách lịch chuyên khoa trong đợt (bảng theo dõi Tab 2B).</summary>
        public static DataTable GetLichCKTrongDot(string maDot)
        {
            return PhieuKhamDAL.GetLichCKTrongDot(maDot);
        }

        /// <summary>Dời ngày lịch chuyên khoa.</summary>
        public static DataTable DoiLichCK(int maLich, DateTime ngayKhamMoi)
        {
            return PhieuKhamDAL.DoiLichCK(maLich, ngayKhamMoi);
        }

        /// <summary>Chuyển lịch chuyên khoa sang BS khác.</summary>
        public static DataTable DoiBSCK(int maLich, string maBSMoi)
        {
            return PhieuKhamDAL.DoiBSCK(maLich, maBSMoi);
        }

        /// <summary>Hủy lịch chuyên khoa. NguoiThucHien lấy từ SessionManager.</summary>
        public static DataTable HuyLichCK(int maLich)
        {
            return PhieuKhamDAL.HuyLichCK(maLich, SessionManager.TenDangNhap);
        }

        /// <summary>Lấy log thay đổi trạng thái lịch.</summary>
        public static DataTable GetLichSuTrangThai(int maLich)
        {
            return PhieuKhamDAL.GetLichSuTrangThai(maLich);
        }

        /// <summary>Kiểm tra điều kiện để lập phiếu tổng hợp (tất cả CK đã khám xong).</summary>
        public static DataTable KiemTraDieuKienTongHop(string maDot)
        {
            return PhieuKhamDAL.KiemTraDieuKienTongHop(maDot);
        }

        /// <summary>Lấy kết quả các chuyên khoa trong đợt (Tab 3).</summary>
        public static DataTable GetKetQuaCKTrongDot(string maDot)
        {
            return PhieuKhamDAL.GetKetQuaCKTrongDot(maDot);
        }

        /// <summary>Lấy thông tin phiếu tổng hợp hiện tại (nếu đã lập).</summary>
        public static DataTable GetPhieuKhamTongHop(string maDot)
        {
            return PhieuKhamDAL.GetPhieuKhamTongHop(maDot);
        }

        /// <summary>Lập phiếu tổng hợp cuối đợt. NguoiThucHien lấy từ SessionManager.</summary>
        public static DataTable LapPhieuTongHop(string maDot, string ketLuan, string loiDan)
        {
            return PhieuKhamDAL.LapPhieuTongHop(maDot, ketLuan, loiDan, SessionManager.TenDangNhap);
        }

        /// <summary>Lấy MaPK của BS chuẩn đoán trong đợt (để kê đơn tổng hợp).</summary>
        public static DataTable GetMaPKChuanDoan(string maDot)
        {
            return PhieuKhamDAL.GetMaPKChuanDoan(maDot);
        }

        /// <summary>Lấy lịch sử khám của bệnh nhân cho BS xem.</summary>
        public static DataTable GetLichSuKhamChoBacSi(int maBN, string maDotHienTai)
        {
            return PhieuKhamDAL.GetLichSuKhamChoBacSi(maBN, maDotHienTai);
        }

        /// <summary>Tìm phiếu khám theo từ khóa và khoảng ngày.</summary>
        public static DataTable TimPhieuKham(string timKiem, DateTime tuNgay, DateTime denNgay)
        {
            return PhieuKhamDAL.TimPhieuKham(timKiem, tuNgay, denNgay);
        }
    }
}
