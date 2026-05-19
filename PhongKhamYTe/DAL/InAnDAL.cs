using System.Data;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.DAL
{
    /// <summary>
    /// Data Access Layer cho In ấn — bọc stored procedures lấy dữ liệu in phiếu.
    /// Không chứa business logic, không có try/catch.
    /// </summary>
    public static class InAnDAL
    {
        /// <summary>sp_InPhieuHen — lấy dữ liệu in phiếu hẹn ban đầu.</summary>
        public static DataTable GetPhieuHen(string maDot)
        {
            return DatabaseHelper.ExecuteSP("sp_InPhieuHen",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_InPhieuDotKham — lấy dữ liệu in phiếu đợt khám đầy đủ.</summary>
        public static DataTable GetPhieuDotKham(string maDot)
        {
            return DatabaseHelper.ExecuteSP("sp_InPhieuDotKham",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_InPhieuChuyenPhong — lấy dữ liệu in phiếu chuyển phòng.</summary>
        public static DataTable GetPhieuChuyenPhong(int maLich)
        {
            return DatabaseHelper.ExecuteSP("sp_InPhieuChuyenPhong",
                DatabaseHelper.CreateParameter("@MaLich", maLich));
        }

        /// <summary>sp_InPhieuKetQuaCK — lấy dữ liệu in phiếu kết quả chuyên khoa.</summary>
        public static DataTable GetPhieuKetQuaCK(int maLich)
        {
            return DatabaseHelper.ExecuteSP("sp_InPhieuKetQuaCK",
                DatabaseHelper.CreateParameter("@MaLich", maLich));
        }

        /// <summary>sp_GetPhieuTongHop — lấy dữ liệu in phiếu tổng hợp (nhiều result sets).</summary>
        public static DataSet GetPhieuTongHop(string maDot)
        {
            return DatabaseHelper.ExecuteSPMultipleResults("sp_GetPhieuTongHop",
                DatabaseHelper.CreateParameter("@MaDot", maDot));
        }

        /// <summary>sp_GetPhieuKhamByMaPK — lấy thông tin phiếu khám theo MaPK (dùng cho in đơn thuốc).</summary>
        public static DataTable GetPhieuKhamByMaPK(int maPK)
        {
            return DatabaseHelper.ExecuteSP("sp_GetPhieuKhamByMaPK",
                DatabaseHelper.CreateParameter("@MaPK", maPK));
        }
    }
}
