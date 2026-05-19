using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.BLL
{
    /// <summary>
    /// Business Logic Layer cho In ấn.
    /// Là cổng duy nhất từ Forms đến chức năng in — Forms không gọi PrintHelper trực tiếp nữa.
    /// Phase 6 sẽ refactor PrintHelper để dùng InAnDAL thay vì DatabaseHelper.
    /// </summary>
    public static class InAnBLL
    {
        /// <summary>In phiếu hẹn ban đầu.</summary>
        public static void InPhieuHen(string maDot)
        {
            PrintHelper.PrintPhieuHen(maDot);
        }

        /// <summary>In phiếu đợt khám đầy đủ.</summary>
        public static void InPhieuDotKham(string maDot)
        {
            PrintHelper.PrintPhieuDotKham(maDot);
        }

        /// <summary>In phiếu chuyển phòng.</summary>
        public static void InPhieuChuyenPhong(int maLich)
        {
            PrintHelper.PrintPhieuChuyenPhong(maLich);
        }

        /// <summary>In phiếu kết quả khám chuyên khoa.</summary>
        public static void InPhieuKetQuaCK(int maLich)
        {
            PrintHelper.PrintPhieuKetQuaCK(maLich);
        }

        /// <summary>In phiếu tổng hợp cuối đợt.</summary>
        public static void InPhieuTongHop(string maDot)
        {
            PrintHelper.PrintPhieuTongHop(maDot);
        }

        /// <summary>In đơn thuốc theo MaDon.</summary>
        public static void InDonThuoc(int maDon)
        {
            PrintHelper.PrintDonThuoc(maDon);
        }

        /// <summary>In phiếu kết quả chuyên khoa trong đợt.</summary>
        public static void InKetQuaCK(int maLich)
        {
            PrintHelper.PrintPhieuKetQuaCK(maLich);
        }
    }
}
