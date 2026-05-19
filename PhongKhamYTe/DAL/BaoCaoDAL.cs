using System;
using System.Data;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.DAL
{
    /// <summary>
    /// Data Access Layer cho Báo cáo — bọc stored procedures thống kê và báo cáo.
    /// Không chứa business logic, không có try/catch.
    /// </summary>
    public static class BaoCaoDAL
    {
        /// <summary>sp_BaoCao_ThongKeLichKham — thống kê lịch khám theo khoảng ngày và từ khóa.</summary>
        public static DataTable ThongKeLichKham(string timKiem, DateTime tuNgay, DateTime denNgay)
        {
            return DatabaseHelper.ExecuteSP("sp_BaoCao_ThongKeLichKham",
                DatabaseHelper.CreateParameter("@TimKiem", (object)timKiem ?? DBNull.Value),
                DatabaseHelper.CreateParameter("@TuNgay", tuNgay),
                DatabaseHelper.CreateParameter("@DenNgay", denNgay));
        }

        /// <summary>sp_BaoCao_HieuSuatBacSi — lấy hiệu suất bác sĩ theo tháng/năm.</summary>
        public static DataTable HieuSuatBacSi(string maBS, int thang, int nam)
        {
            return DatabaseHelper.ExecuteSP("sp_BaoCao_HieuSuatBacSi",
                DatabaseHelper.CreateParameter("@MaBS", maBS),
                DatabaseHelper.CreateParameter("@Thang", thang),
                DatabaseHelper.CreateParameter("@Nam", nam));
        }
    }
}
