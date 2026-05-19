using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Helper class for printing medical documents
    /// All print methods follow the design wireframe in design.md section 8
    /// </summary>
    public static class PrintHelper
    {
        private static Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
        private static Font headerFont = new Font("Segoe UI", 12, FontStyle.Bold);
        private static Font normalFont = new Font("Segoe UI", 10, FontStyle.Regular);
        private static Font smallFont = new Font("Segoe UI", 9, FontStyle.Regular);
        
        private static DataTable currentPrintData;
        private static DataSet currentPrintDataSet; // For stored procedures with multiple result sets
        private static string currentPrintType;
        private static string currentPrintMaDot;

        #region Public Methods

        /// <summary>
        /// Print initial appointment slip (Phiếu Hẹn Ban Đầu)
        /// Requirements: 3.6, 20.1
        /// </summary>
        public static void PrintPhieuHen(string maDot)
        {
            try
            {
                // Get data from stored procedure
                currentPrintData = DatabaseHelper.ExecuteSP("sp_InPhieuHen",
                    DatabaseHelper.CreateParameter("@MaDot", maDot));

                if (currentPrintData == null || currentPrintData.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin để in phiếu hẹn.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                currentPrintType = "PhieuHen";
                currentPrintMaDot = maDot;

                // Create and configure print document
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

                // Show print preview dialog
                PrintPreviewDialog previewDialog = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 800,
                    Height = 600,
                    StartPosition = FormStartPosition.CenterScreen
                };

                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in phiếu hẹn:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Print full visit slip (Phiếu Đợt Khám Đầy Đủ) after specialist assignments
        /// Requirements: 20.2
        /// </summary>
        public static void PrintPhieuDotKham(string maDot)
        {
            try
            {
                // Get data from stored procedure
                currentPrintData = DatabaseHelper.ExecuteSP("sp_InPhieuDotKham",
                    DatabaseHelper.CreateParameter("@MaDot", maDot));

                if (currentPrintData == null || currentPrintData.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin để in phiếu đợt khám.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                currentPrintType = "DotKham";
                currentPrintMaDot = maDot;

                // Create and configure print document
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

                // Show print preview dialog
                PrintPreviewDialog previewDialog = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 800,
                    Height = 600,
                    StartPosition = FormStartPosition.CenterScreen
                };

                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in phiếu đợt khám:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Print transfer slip (Phiếu Chuyển Phòng)
        /// Requirements: 17.5, 20.3
        /// </summary>
        public static void PrintPhieuChuyenPhong(int maLichMoi)
        {
            try
            {
                // Get data from stored procedure
                currentPrintData = DatabaseHelper.ExecuteSP("sp_InPhieuChuyenPhong",
                    DatabaseHelper.CreateParameter("@MaLichMoi", maLichMoi));

                if (currentPrintData == null || currentPrintData.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin để in phiếu chuyển phòng.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                currentPrintType = "ChuyenPhong";

                // Create and configure print document
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

                // Show print preview dialog
                PrintPreviewDialog previewDialog = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 800,
                    Height = 600,
                    StartPosition = FormStartPosition.CenterScreen
                };

                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in phiếu chuyển phòng:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Print summary slip (Phiếu Tổng Hợp) for BS ChuanDoan
        /// Requirements: 7.9, 20.6
        /// </summary>
        public static void PrintPhieuTongHop(string maDot)
        {
            try
            {
                // Get data from stored procedure (returns 3 result sets)
                DataSet ds = DatabaseHelper.ExecuteSPMultipleResults("sp_GetPhieuTongHop",
                    DatabaseHelper.CreateParameter("@MaDot", maDot));

                if (ds == null || ds.Tables.Count < 3 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin để in phiếu tổng hợp.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Store all result sets for printing
                currentPrintDataSet = ds;
                currentPrintType = "TongHop";
                currentPrintMaDot = maDot;

                // Create and configure print document
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

                // Show print preview dialog
                PrintPreviewDialog previewDialog = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 800,
                    Height = 600,
                    StartPosition = FormStartPosition.CenterScreen
                };

                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in phiếu tổng hợp:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Print prescription (Đơn Thuốc)
        /// Requirements: 7.9, 20.5
        /// </summary>
        public static void PrintDonThuoc(int maDon)
        {
            try
            {
                // Get data from stored procedure (returns 2 result sets)
                DataSet ds = DatabaseHelper.ExecuteSPMultipleResults("sp_GetDonThuoc",
                    DatabaseHelper.CreateParameter("@MaDon", maDon));

                if (ds == null || ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin đơn thuốc để in.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Store both result sets for printing
                currentPrintDataSet = ds;
                currentPrintType = "DonThuoc";

                // Create and configure print document
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

                // Show print preview dialog
                PrintPreviewDialog previewDialog = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 800,
                    Height = 600,
                    StartPosition = FormStartPosition.CenterScreen
                };

                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in đơn thuốc:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Print specialist examination result slip (Phiếu Kết Quả Khám Chuyên Khoa)
        /// Requirements: 6.5, 20.4
        /// </summary>
        public static void PrintPhieuKetQuaCK(int maLich)
        {
            try
            {
                // Get data from stored procedure
                currentPrintData = DatabaseHelper.ExecuteSP("sp_InPhieuKetQuaCK",
                    DatabaseHelper.CreateParameter("@MaLich", maLich));

                if (currentPrintData == null || currentPrintData.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin để in phiếu kết quả khám.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                currentPrintType = "KetQuaCK";

                // Create and configure print document
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

                // Show print preview dialog
                PrintPreviewDialog previewDialog = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 800,
                    Height = 600,
                    StartPosition = FormStartPosition.CenterScreen
                };

                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in phiếu kết quả khám:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Private Print Methods

        private static void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            switch (currentPrintType)
            {
                case "PhieuHen":
                    if (currentPrintData == null || currentPrintData.Rows.Count == 0) return;
                    PrintPhieuHenContent(e, currentPrintData);
                    break;
                case "DotKham":
                    if (currentPrintData == null || currentPrintData.Rows.Count == 0) return;
                    PrintPhieuDotKhamContent(e, currentPrintData);
                    break;
                case "ChuyenPhong":
                    if (currentPrintData == null || currentPrintData.Rows.Count == 0) return;
                    PrintPhieuChuyenPhongContent(e, currentPrintData.Rows[0]);
                    break;
                case "KetQuaCK":
                    if (currentPrintData == null || currentPrintData.Rows.Count == 0) return;
                    PrintPhieuKetQuaCKContent(e, currentPrintData.Rows[0]);
                    break;
                case "TongHop":
                    if (currentPrintDataSet == null || currentPrintDataSet.Tables.Count < 3) return;
                    PrintPhieuTongHopContent(e, currentPrintDataSet);
                    break;
                case "DonThuoc":
                    if (currentPrintDataSet == null || currentPrintDataSet.Tables.Count < 2) return;
                    PrintDonThuocContent(e, currentPrintDataSet);
                    break;
            }
        }

        private static void PrintPhieuHenContent(PrintPageEventArgs e, DataTable dtLichKham)
        {
            Graphics g = e.Graphics;
            float yPos = 50;
            float leftMargin = 80;
            float rightMargin = e.PageBounds.Width - 80;

            if (dtLichKham.Rows.Count == 0) return;
            DataRow firstRow = dtLichKham.Rows[0];

            // Header - Clinic name
            string clinicName = "PHÒNG KHÁM HƯNG HÀ";
            SizeF clinicNameSize = g.MeasureString(clinicName, titleFont);
            g.DrawString(clinicName, titleFont, Brushes.Black,
                (e.PageBounds.Width - clinicNameSize.Width) / 2, yPos);
            yPos += clinicNameSize.Height + 10;

            // Title
            string title = "PHIẾU HẸN KHÁM BỆNH";
            SizeF titleSize = g.MeasureString(title, headerFont);
            g.DrawString(title, headerFont, Brushes.Black,
                (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += titleSize.Height + 20;

            // Separator line
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // Patient information
            g.DrawString("THÔNG TIN BỆNH NHÂN", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Họ tên: {firstRow["TenBN"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Ngày sinh: {Convert.ToDateTime(firstRow["NgaySinh"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Giới tính: {firstRow["GioiTinh"]}", normalFont, Brushes.Black, leftMargin + 250, yPos);
            yPos += 25;

            g.DrawString($"Số điện thoại: {firstRow["SoDienThoai"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Mã đợt khám: {firstRow["MaDot"]}", normalFont, Brushes.Black, leftMargin, yPos);
            string loaiDotDisplay = firstRow["LoaiDot"].ToString() == "QT1" ? "Chuẩn đoán" : "Tự chọn chuyên khoa";
            g.DrawString($"Loại: {loaiDotDisplay}", normalFont, Brushes.Black, leftMargin + 250, yPos);
            yPos += 35;

            // Appointment information
            g.DrawString("LỊCH KHÁM", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            foreach (DataRow row in dtLichKham.Rows)
            {
                g.DrawString($"• Bác sĩ: {row["TenBS"]} ({row["MaBS"]})", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 25;

                g.DrawString($"  Chuyên khoa: {row["TenCK"]}", normalFont, Brushes.Black, leftMargin, yPos);
                g.DrawString($"Phòng: {row["SoPhong"]}", normalFont, Brushes.Black, leftMargin + 250, yPos);
                yPos += 25;

                g.DrawString($"  Ngày khám: {Convert.ToDateTime(row["NgayKham"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 30;
            }

            yPos += 10;

            // Instructions
            g.DrawString("Lưu ý:", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString("• Vui lòng đến trước giờ hẹn 15 phút", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString("• Mang theo giấy tờ tùy thân và phiếu hẹn này", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString("• Liên hệ lễ tân nếu cần thay đổi lịch hẹn", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 40;

            // Footer
            g.DrawString($"Lễ tân: {firstRow["TenLT"]}", normalFont, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Ngày tạo: {Convert.ToDateTime(firstRow["NgayTao"]):dd/MM/yyyy HH:mm}", normalFont, Brushes.Black, rightMargin - 200, yPos);
            yPos += 30;

            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", smallFont, Brushes.Gray,
                leftMargin, e.PageBounds.Height - 100);
        }

        private static void PrintPhieuDotKhamContent(PrintPageEventArgs e, DataTable dtData)
        {
            Graphics g = e.Graphics;
            float yPos = 50;
            float leftMargin = 80;
            float rightMargin = e.PageBounds.Width - 80;

            // Get patient info from first result set (assuming ExecuteSP returns first table)
            if (dtData.Rows.Count == 0) return;
            DataRow patientInfo = dtData.Rows[0];

            // Header - Clinic name
            string clinicName = "PHÒNG KHÁM HƯNG HÀ";
            SizeF clinicNameSize = g.MeasureString(clinicName, titleFont);
            g.DrawString(clinicName, titleFont, Brushes.Black,
                (e.PageBounds.Width - clinicNameSize.Width) / 2, yPos);
            yPos += clinicNameSize.Height + 10;

            // Title
            string title = "PHIẾU ĐỢT KHÁM";
            SizeF titleSize = g.MeasureString(title, headerFont);
            g.DrawString(title, headerFont, Brushes.Black,
                (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += titleSize.Height + 20;

            // Separator line
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // Patient information
            g.DrawString("THÔNG TIN BỆNH NHÂN", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Họ tên: {patientInfo["TenBN"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Ngày sinh: {Convert.ToDateTime(patientInfo["NgaySinh"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Giới tính: {patientInfo["GioiTinh"]}", normalFont, Brushes.Black, leftMargin + 250, yPos);
            yPos += 25;

            g.DrawString($"Số điện thoại: {patientInfo["SoDienThoai"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"CCCD: {patientInfo["CCCD"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Mã đợt khám: {patientInfo["MaDot"]}", normalFont, Brushes.Black, leftMargin, yPos);
            string loaiDotDisplay = patientInfo["LoaiDot"].ToString() == "QT1" ? "Chuẩn đoán" : "Tự chọn chuyên khoa";
            g.DrawString($"Loại: {loaiDotDisplay}", normalFont, Brushes.Black, leftMargin + 250, yPos);
            yPos += 35;

            // Appointments list
            g.DrawString("DANH SÁCH PHÒNG KHÁM CẦN ĐẾN", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            int stt = 1;
            foreach (DataRow row in dtData.Rows)
            {
                g.DrawString($"{stt}. {row["TenCK"]}", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 25;

                g.DrawString($"   Bác sĩ: {row["TenBS"]} ({row["MaBS"]})", normalFont, Brushes.Black, leftMargin, yPos);
                g.DrawString($"Phòng: {row["SoPhong"]}", normalFont, Brushes.Black, leftMargin + 300, yPos);
                yPos += 25;

                g.DrawString($"   Ngày khám: {Convert.ToDateTime(row["NgayKham"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 30;

                stt++;
            }

            yPos += 10;

            // Instructions
            g.DrawString("Hướng dẫn:", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString("• Vui lòng đến các phòng khám theo thứ tự trên", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString("• Mang theo phiếu này khi đến khám", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString("• Sau khi khám xong tất cả các phòng, quay lại bác sĩ chuẩn đoán để tổng hợp kết quả", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 40;

            // Footer
            g.DrawString($"Ngày tạo: {Convert.ToDateTime(patientInfo["NgayTao"]):dd/MM/yyyy HH:mm}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", smallFont, Brushes.Gray,
                leftMargin, e.PageBounds.Height - 100);
        }

        private static void PrintDonThuocContent(PrintPageEventArgs e, DataSet dsData)
        {
            Graphics g = e.Graphics;
            float yPos = 50;
            float leftMargin = 80;
            float rightMargin = e.PageBounds.Width - 80;

            // Get header data (result set 1)
            if (dsData.Tables[0].Rows.Count == 0) return;
            DataRow header = dsData.Tables[0].Rows[0];

            // Get prescription details (result set 2)
            DataTable dtDetails = dsData.Tables[1];

            // Header - Clinic name
            string clinicName = "PHÒNG KHÁM HƯNG HÀ";
            SizeF clinicNameSize = g.MeasureString(clinicName, titleFont);
            g.DrawString(clinicName, titleFont, Brushes.Black,
                (e.PageBounds.Width - clinicNameSize.Width) / 2, yPos);
            yPos += clinicNameSize.Height + 10;

            // Title
            string title = "ĐƠN THUỐC";
            SizeF titleSize = g.MeasureString(title, headerFont);
            g.DrawString(title, headerFont, Brushes.Black,
                (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += titleSize.Height + 5;

            // Prescription number
            string maDonText = $"Số: {header["MaDon"]}";
            SizeF maDonSize = g.MeasureString(maDonText, normalFont);
            g.DrawString(maDonText, normalFont, Brushes.Gray,
                (e.PageBounds.Width - maDonSize.Width) / 2, yPos);
            yPos += maDonSize.Height + 15;

            // Separator line
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // Patient information
            g.DrawString("THÔNG TIN BỆNH NHÂN", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Họ tên: {header["TenBN"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Ngày sinh: {Convert.ToDateTime(header["NgaySinh"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Giới tính: {header["GioiTinh"]}", normalFont, Brushes.Black, leftMargin + 250, yPos);
            yPos += 25;

            g.DrawString($"Địa chỉ: {header["DiaChi"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            if (header["ChanDoan"] != DBNull.Value && !string.IsNullOrWhiteSpace(header["ChanDoan"].ToString()))
            {
                g.DrawString($"Chẩn đoán: {header["ChanDoan"]}", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 25;
            }
            yPos += 10;

            // Prescription details
            g.DrawString("ĐƠN THUỐC", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            // Table header
            g.DrawString("STT", normalFont, Brushes.Black, leftMargin, yPos);
            g.DrawString("Tên thuốc", normalFont, Brushes.Black, leftMargin + 50, yPos);
            g.DrawString("Số lượng", normalFont, Brushes.Black, leftMargin + 280, yPos);
            g.DrawString("Liều dùng", normalFont, Brushes.Black, leftMargin + 370, yPos);
            yPos += 20;
            g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
            yPos += 8;

            // Prescription items (from result set 2)
            int stt = 1;
            foreach (DataRow row in dtDetails.Rows)
            {
                g.DrawString(stt.ToString(), normalFont, Brushes.Black, leftMargin, yPos);
                g.DrawString($"{row["TenThuoc"]} ({row["DonVi"]})", normalFont, Brushes.Black, leftMargin + 50, yPos);
                g.DrawString(row["SoLuong"].ToString(), normalFont, Brushes.Black, leftMargin + 280, yPos);
                
                float tempY = yPos;
                DrawWrappedText(g, row["LieuDung"].ToString(), normalFont, Brushes.Black, leftMargin + 370, rightMargin, ref tempY);
                
                yPos = Math.Max(tempY, yPos + 20) + 5;
                stt++;
            }

            yPos += 15;
            g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // Instructions
            if (header["LoiDan"] != DBNull.Value && !string.IsNullOrWhiteSpace(header["LoiDan"].ToString()))
            {
                g.DrawString("Lời dặn:", headerFont, Brushes.Black, leftMargin, yPos);
                yPos += 25;
                DrawWrappedText(g, header["LoiDan"].ToString(), normalFont, Brushes.Black, leftMargin, rightMargin, ref yPos);
                yPos += 30;
            }

            // Signature area
            float signatureY = yPos;
            g.DrawString($"Ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}",
                normalFont, Brushes.Black, rightMargin - 200, signatureY);
            signatureY += 25;

            g.DrawString("Bác sĩ kê đơn", normalFont, Brushes.Black, rightMargin - 200, signatureY);
            signatureY += 25;

            g.DrawString("(Ký và ghi rõ họ tên)", smallFont, Brushes.Gray, rightMargin - 200, signatureY);
            signatureY += 60;

            g.DrawString(header["TenBS"].ToString(), normalFont, Brushes.Black, rightMargin - 200, signatureY);

            // Footer
            g.DrawString($"Ngày kê: {Convert.ToDateTime(header["NgayKe"]):dd/MM/yyyy}", smallFont, Brushes.Gray,
                leftMargin, e.PageBounds.Height - 100);
            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", smallFont, Brushes.Gray,
                rightMargin - 200, e.PageBounds.Height - 100);
        }

        private static void PrintPhieuChuyenPhongContent(PrintPageEventArgs e, DataRow data)
        {
            Graphics g = e.Graphics;
            float yPos = 50;
            float leftMargin = 80;
            float rightMargin = e.PageBounds.Width - 80;

            // Header - Clinic name
            string clinicName = "PHÒNG KHÁM HƯNG HÀ";
            SizeF clinicNameSize = g.MeasureString(clinicName, titleFont);
            g.DrawString(clinicName, titleFont, Brushes.Black,
                (e.PageBounds.Width - clinicNameSize.Width) / 2, yPos);
            yPos += clinicNameSize.Height + 10;

            // Title
            string title = "PHIẾU CHUYỂN PHÒNG";
            SizeF titleSize = g.MeasureString(title, headerFont);
            g.DrawString(title, headerFont, Brushes.Black,
                (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += titleSize.Height + 20;

            // Separator line
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // Patient information
            g.DrawString("THÔNG TIN BỆNH NHÂN", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Họ tên: {data["TenBN"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Ngày sinh: {Convert.ToDateTime(data["NgaySinh"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Giới tính: {data["GioiTinh"]}", normalFont, Brushes.Black, leftMargin + 250, yPos);
            yPos += 25;

            g.DrawString($"Số điện thoại: {data["SoDienThoai"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Mã đợt khám: {data["MaDot"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 35;

            // Transfer information
            g.DrawString("THÔNG TIN CHUYỂN PHÒNG", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Bác sĩ nhận: {data["BacSiMoi"]} ({data["MaBSMoi"]})", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Chuyên khoa: {data["ChuyenKhoaMoi"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Phòng khám: {data["SoPhongMoi"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Ngày khám mới: {Convert.ToDateTime(data["NgayKhamMoi"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            // Transfer time
            if (data["ThoiGianChuyenPhong"] != DBNull.Value)
            {
                g.DrawString($"Thời gian chuyển: {Convert.ToDateTime(data["ThoiGianChuyenPhong"]):dd/MM/yyyy HH:mm}", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 35;
            }

            // Reason for transfer
            if (data["LyDoChuyenPhong"] != DBNull.Value && !string.IsNullOrEmpty(data["LyDoChuyenPhong"].ToString()))
            {
                g.DrawString("Lý do chuyển phòng:", headerFont, Brushes.Black, leftMargin, yPos);
                yPos += 30;

                string lyDo = data["LyDoChuyenPhong"].ToString();
                DrawWrappedText(g, lyDo, normalFont, Brushes.Black, leftMargin, rightMargin, ref yPos);
                yPos += 35;
            }

            // Instructions
            g.DrawString("HƯỚNG DẪN", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString("• Bệnh nhân vui lòng mang phiếu này đến phòng khám được chỉ định", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString("• Xuất trình phiếu cho bác sĩ khi đến khám", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString("• Đến đúng ngày và giờ được hẹn", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 40;

            // Footer - Print time
            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", smallFont, Brushes.Gray,
                leftMargin, e.PageBounds.Height - 100);
        }

        private static void PrintPhieuKetQuaCKContent(PrintPageEventArgs e, DataRow data)
        {
            Graphics g = e.Graphics;
            float yPos = 50;
            float leftMargin = 80;
            float rightMargin = e.PageBounds.Width - 80;

            // Header - Clinic name
            string clinicName = "PHÒNG KHÁM HƯNG HÀ";
            SizeF clinicNameSize = g.MeasureString(clinicName, titleFont);
            g.DrawString(clinicName, titleFont, Brushes.Black,
                (e.PageBounds.Width - clinicNameSize.Width) / 2, yPos);
            yPos += clinicNameSize.Height + 10;

            // Title - Dynamic based on LoaiDot
            string loaiDot = data.Table.Columns.Contains("LoaiDot") && data["LoaiDot"] != DBNull.Value 
                ? data["LoaiDot"].ToString() 
                : "QT2";
            string title = loaiDot == "QT1" 
                ? "PHIẾU KẾT QUẢ KHÁM CHUẨN ĐOÁN" 
                : "PHIẾU KẾT QUẢ KHÁM CHUYÊN KHOA";
            SizeF titleSize = g.MeasureString(title, headerFont);
            g.DrawString(title, headerFont, Brushes.Black,
                (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += titleSize.Height + 20;

            // Separator line
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // Patient information
            g.DrawString("THÔNG TIN BỆNH NHÂN", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Họ tên: {data["TenBN"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Ngày sinh: {Convert.ToDateTime(data["NgaySinh"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Giới tính: {data["GioiTinh"]}", normalFont, Brushes.Black, leftMargin + 250, yPos);
            yPos += 25;

            g.DrawString($"Số điện thoại: {data["SoDienThoai"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Mã đợt khám: {data["MaDot"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 35;

            // Doctor and specialty information
            g.DrawString("THÔNG TIN KHÁM", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Bác sĩ: {data["TenBS"]} ({data["MaBS"]})", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Chuyên khoa: {data["TenCK"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            // SoPhong - safely check if column exists
            if (data.Table.Columns.Contains("SoPhong") && data["SoPhong"] != DBNull.Value)
            {
                g.DrawString($"Phòng khám: {data["SoPhong"]}", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 25;
            }

            g.DrawString($"Ngày khám: {Convert.ToDateTime(data["NgayKham"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 35;

            // Examination results
            g.DrawString("KẾT QUẢ KHÁM", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString("Triệu chứng:", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;
            if (data["TrieuChung"] != DBNull.Value)
            {
                DrawWrappedText(g, data["TrieuChung"].ToString(), normalFont, Brushes.Black, leftMargin + 20, rightMargin, ref yPos);
            }
            yPos += 10;

            g.DrawString("Chẩn đoán:", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;
            if (data["ChanDoan"] != DBNull.Value)
            {
                DrawWrappedText(g, data["ChanDoan"].ToString(), normalFont, Brushes.Black, leftMargin + 20, rightMargin, ref yPos);
            }
            yPos += 10;

            if (data["GhiChu"] != DBNull.Value && !string.IsNullOrWhiteSpace(data["GhiChu"].ToString()))
            {
                g.DrawString("Ghi chú:", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 25;
                DrawWrappedText(g, data["GhiChu"].ToString(), normalFont, Brushes.Black, leftMargin + 20, rightMargin, ref yPos);
                yPos += 10;
            }

            yPos += 40;

            // Signature area
            float signatureY = yPos;
            g.DrawString($"Ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}",
                normalFont, Brushes.Black, rightMargin - 200, signatureY);
            signatureY += 25;

            g.DrawString("Bác sĩ khám bệnh", normalFont, Brushes.Black, rightMargin - 200, signatureY);
            signatureY += 25;

            g.DrawString("(Ký và ghi rõ họ tên)", smallFont, Brushes.Gray, rightMargin - 200, signatureY);
            signatureY += 60;

            g.DrawString(data["TenBS"].ToString(), normalFont, Brushes.Black, rightMargin - 200, signatureY);

            // Footer - Print time
            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", smallFont, Brushes.Gray,
                leftMargin, e.PageBounds.Height - 100);
        }

        private static void PrintPhieuTongHopContent(PrintPageEventArgs e, DataSet dsData)
        {
            Graphics g = e.Graphics;
            float yPos = 50;
            float leftMargin = 80;
            float rightMargin = e.PageBounds.Width - 80;

            // Get data from result sets
            DataTable dtPatient = dsData.Tables[0]; // Patient info
            DataTable dtResults = dsData.Tables[1]; // Specialist results
            DataTable dtConclusion = dsData.Tables[2]; // Final conclusion

            if (dtPatient.Rows.Count == 0) return;
            DataRow patient = dtPatient.Rows[0];

            // Header - Clinic name
            string clinicName = "PHÒNG KHÁM HƯNG HÀ";
            SizeF clinicNameSize = g.MeasureString(clinicName, titleFont);
            g.DrawString(clinicName, titleFont, Brushes.Black,
                (e.PageBounds.Width - clinicNameSize.Width) / 2, yPos);
            yPos += clinicNameSize.Height + 10;

            // Title
            string title = "PHIẾU TỔNG HỢP KẾT QUẢ KHÁM";
            SizeF titleSize = g.MeasureString(title, headerFont);
            g.DrawString(title, headerFont, Brushes.Black,
                (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += titleSize.Height + 5;

            // Mã đợt
            string maDotText = $"Mã đợt: {patient["MaDot"]}";
            SizeF maDotSize = g.MeasureString(maDotText, normalFont);
            g.DrawString(maDotText, normalFont, Brushes.Gray,
                (e.PageBounds.Width - maDotSize.Width) / 2, yPos);
            yPos += maDotSize.Height + 15;

            // Separator line
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // Patient information
            g.DrawString("THÔNG TIN BỆNH NHÂN", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString($"Họ tên: {patient["TenBN"]}", normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 25;

            g.DrawString($"Ngày sinh: {Convert.ToDateTime(patient["NgaySinh"]):dd/MM/yyyy}", normalFont, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Giới tính: {patient["GioiTinh"]}", normalFont, Brushes.Black, leftMargin + 250, yPos);
            yPos += 25;

            if (patient["SoDienThoai"] != DBNull.Value && !string.IsNullOrWhiteSpace(patient["SoDienThoai"].ToString()))
            {
                g.DrawString($"Số điện thoại: {patient["SoDienThoai"]}", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 25;
            }

            if (patient["DiaChi"] != DBNull.Value && !string.IsNullOrWhiteSpace(patient["DiaChi"].ToString()))
            {
                g.DrawString($"Địa chỉ: {patient["DiaChi"]}", normalFont, Brushes.Black, leftMargin, yPos);
                yPos += 25;
            }

            yPos += 10;
            g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // CK Results table
            g.DrawString("KẾT QUẢ CHUYÊN KHOA", headerFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            // Table header row
            float col1 = leftMargin;
            float col2 = leftMargin + 130;
            float col3 = leftMargin + 260;
            float col4 = leftMargin + 450;

            g.DrawString("Chuyên khoa", normalFont, Brushes.Black, col1, yPos);
            g.DrawString("Bác sĩ", normalFont, Brushes.Black, col2, yPos);
            g.DrawString("Chẩn đoán", normalFont, Brushes.Black, col3, yPos);
            g.DrawString("Ghi chú", normalFont, Brushes.Black, col4, yPos);
            yPos += 20;
            g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
            yPos += 8;

            // Table rows
            foreach (DataRow row in dtResults.Rows)
            {
                string tenCK = row["TenCK"] != DBNull.Value ? row["TenCK"].ToString() : "";
                string tenBS = row["TenBS"] != DBNull.Value ? row["TenBS"].ToString() : "";
                string chanDoan = row["ChanDoan"] != DBNull.Value ? row["ChanDoan"].ToString() : "(chưa có)";
                string ghiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() : "";

                g.DrawString(tenCK, normalFont, Brushes.Black, col1, yPos);
                g.DrawString(tenBS, normalFont, Brushes.Black, col2, yPos);

                // Wrap chẩn đoán if long
                float tempY = yPos;
                DrawWrappedText(g, chanDoan, normalFont, Brushes.Black, col3, col4 - 10, ref tempY);
                g.DrawString(ghiChu, normalFont, Brushes.Black, col4, yPos);

                yPos = Math.Max(tempY, yPos + 20) + 5;
            }

            yPos += 15;
            g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
            yPos += 20;

            // Final conclusion
            if (dtConclusion.Rows.Count > 0)
            {
                DataRow conclusion = dtConclusion.Rows[0];
                
                g.DrawString("KẾT LUẬN CUỐI", headerFont, Brushes.Black, leftMargin, yPos);
                yPos += 30;

                if (conclusion["KetLuan"] != DBNull.Value && !string.IsNullOrWhiteSpace(conclusion["KetLuan"].ToString()))
                {
                    g.DrawString("Kết luận:", normalFont, Brushes.Black, leftMargin, yPos);
                    yPos += 25;
                    DrawWrappedText(g, conclusion["KetLuan"].ToString(), normalFont, Brushes.Black, leftMargin + 20, rightMargin, ref yPos);
                    yPos += 15;
                }

                if (conclusion["LoiDan"] != DBNull.Value && !string.IsNullOrWhiteSpace(conclusion["LoiDan"].ToString()))
                {
                    g.DrawString("Lời dặn:", normalFont, Brushes.Black, leftMargin, yPos);
                    yPos += 25;
                    DrawWrappedText(g, conclusion["LoiDan"].ToString(), normalFont, Brushes.Black, leftMargin + 20, rightMargin, ref yPos);
                    yPos += 30;
                }

                // Signature area
                float signatureY = yPos;
                g.DrawString($"Ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}",
                    normalFont, Brushes.Black, rightMargin - 200, signatureY);
                signatureY += 25;

                g.DrawString("Bác sĩ chuẩn đoán", normalFont, Brushes.Black, rightMargin - 200, signatureY);
                signatureY += 25;

                if (conclusion["BacSiChuanDoan"] != DBNull.Value)
                {
                    g.DrawString($"({conclusion["BacSiChuanDoan"]})", normalFont, Brushes.Black, rightMargin - 200, signatureY + 40);
                }
            }

            // Footer - Print time
            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", smallFont, Brushes.Gray,
                leftMargin, e.PageBounds.Height - 100);
        }

        private static void DrawWrappedText(Graphics g, string text, Font font, Brush brush,
            float leftMargin, float rightMargin, ref float yPos)
        {
            float maxWidth = rightMargin - leftMargin;
            string[] words = text.Split(' ');
            string currentLine = "";

            foreach (string word in words)
            {
                string testLine = currentLine + (currentLine.Length > 0 ? " " : "") + word;
                SizeF size = g.MeasureString(testLine, font);

                if (size.Width > maxWidth && currentLine.Length > 0)
                {
                    g.DrawString(currentLine, font, brush, leftMargin, yPos);
                    yPos += size.Height;
                    currentLine = word;
                }
                else
                {
                    currentLine = testLine;
                }
            }

            if (currentLine.Length > 0)
            {
                g.DrawString(currentLine, font, brush, leftMargin, yPos);
                SizeF size = g.MeasureString(currentLine, font);
                yPos += size.Height;
            }
        }

        #endregion
    }
}
