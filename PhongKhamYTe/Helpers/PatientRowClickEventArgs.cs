using System;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Event arguments for patient row click event
    /// Used to pass patient and appointment information from frmTrangChu to Mainform
    /// </summary>
    public class PatientRowClickEventArgs : EventArgs
    {
        /// <summary>
        /// Patient ID (MaBN)
        /// </summary>
        public int MaBN { get; set; }

        /// <summary>
        /// Appointment episode code (MaDot)
        /// </summary>
        public string MaDot { get; set; }

        /// <summary>
        /// Appointment ID (MaLich)
        /// </summary>
        public int MaLich { get; set; }

        /// <summary>
        /// Patient name (for display purposes)
        /// </summary>
        public string TenBN { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public PatientRowClickEventArgs(int maBN, string maDot, int maLich, string tenBN = null)
        {
            MaBN = maBN;
            MaDot = maDot;
            MaLich = maLich;
            TenBN = tenBN;
        }
    }
}
