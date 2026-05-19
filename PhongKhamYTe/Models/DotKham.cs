using System;

namespace PhongKhamYTe.Models
{
    public class DotKham
    {
        public string MaDot { get; set; }
        public int MaBN { get; set; }
        public string LoaiDot { get; set; }  // "QT1" | "QT2"
        public string TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public string MaLT { get; set; }
    }
}
