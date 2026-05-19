using System;

namespace PhongKhamYTe.Models
{
    public class PhieuKham
    {
        public int MaPK { get; set; }
        public int MaLich { get; set; }
        public string TrieuChung { get; set; }
        public string ChanDoan { get; set; }
        public string GhiChu { get; set; }
        public string KetLuan { get; set; }
        public string LoiDan { get; set; }
        public DateTime NgayKham { get; set; }
        public DateTime? NgayTao { get; set; }
    }
}
