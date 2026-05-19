using System;
using System.Data;
using PhongKhamYTe.DAL;

namespace PhongKhamYTe.BLL
{
    /// <summary>
    /// Business Logic Layer cho Báo cáo và thống kê.
    /// Xử lý validation khoảng ngày trước khi gọi DAL.
    /// </summary>
    public static class BaoCaoBLL
    {
        /// <summary>
        /// Thống kê lịch khám theo khoảng ngày.
        /// Ném ArgumentException nếu tuNgay > denNgay.
        /// </summary>
        public static DataTable ThongKeLichKham(string timKiem, DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay > denNgay)
                throw new ArgumentException("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.");
            return BaoCaoDAL.ThongKeLichKham(timKiem, tuNgay, denNgay);
        }

        /// <summary>Lấy hiệu suất bác sĩ theo tháng/năm.</summary>
        public static DataTable HieuSuatBacSi(string maBS, int thang, int nam)
        {
            return BaoCaoDAL.HieuSuatBacSi(maBS, thang, nam);
        }

        /// <summary>Lấy danh sách tất cả bác sĩ (dùng cho filter trong báo cáo).</summary>
        public static DataTable GetAllBacSiForFilter()
        {
            return NhanVienDAL.GetAllBacSi();
        }
    }
}
