using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using PhongKhamYTe.BLL;

using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Forms
{
    /// <summary>
    /// Report form - Báo cáo và thống kê
    /// Provides search functionality for medical records and doctor performance statistics
    /// Requirements: 10.4, 10.5, 10.7
    /// 
    /// Features:
    /// - Search medical records by patient name, appointment code, or date range
    /// - Display doctor performance statistics (total appointments, completed, cancelled/absent, completion rate)
    /// - Print report functionality
    /// </summary>
    public partial class frmBaoCao : Form
    {
        #region Constructor

        public frmBaoCao()
        {
            InitializeComponent();
            ConfigureDataGridViews();
        }

        #endregion

        #region Form Events

        /// <summary>
        /// Form load event - Initialize data
        /// </summary>
        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            try
            {
                // Set default date range (last 30 days)
                dtpDenNgay.Value = DateTime.Today;
                dtpTuNgay.Value = DateTime.Today.AddDays(-30);

                // Load initial data
                LoadPhieuKhamData();
                LoadHieuSuatBacSi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi tải dữ liệu báo cáo:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Search button click event
        /// Requirements: 10.4
        /// </summary>
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate date range
                if (dtpTuNgay.Value > dtpDenNgay.Value)
                {
                    MessageBox.Show(
                        "Ngày bắt đầu không thể lớn hơn ngày kết thúc!",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Load data with search criteria
                LoadPhieuKhamData();
                LoadHieuSuatBacSi();

                MessageBox.Show(
                    "Đã tìm kiếm thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi tìm kiếm:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Print report button click event
        /// Requirements: 10.7
        /// </summary>
        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if there is data to print
                if (dgvPhieuKham.Rows.Count == 0 && dgvHieuSuatBacSi.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không có dữ liệu để in!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Create print document
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += PrintDoc_PrintPage;

                // Show print preview dialog
                PrintPreviewDialog previewDialog = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 800,
                    Height = 600
                };

                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi in báo cáo:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Private Methods - Data Loading

        /// <summary>
        /// Load medical records data from sp_TimPhieuKham
        /// Requirements: 10.4
        /// </summary>
        private void LoadPhieuKhamData()
        {
            try
            {
                string timKiem = string.IsNullOrWhiteSpace(txtTimPhieuKham.Text) ? null : txtTimPhieuKham.Text.Trim();
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date;

                DataTable dt = PhieuKhamBLL.TimPhieuKham(timKiem, tuNgay, denNgay);

                if (dt != null)
                {
                    // Add STT column
                    dt.Columns.Add("STT", typeof(int));
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        dt.Rows[i]["STT"] = i + 1;
                    }

                    dgvPhieuKham.DataSource = dt;
                    FormatPhieuKhamDataGridView();
                }
                else
                {
                    dgvPhieuKham.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tải danh sách phiếu khám: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Load doctor performance statistics
        /// Requirements: 10.5
        /// </summary>
        private void LoadHieuSuatBacSi()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date;

                // Get all doctors and calculate their performance for the date range
                DataTable dtBacSi = BaoCaoBLL.GetAllBacSiForFilter();

                if (dtBacSi == null || dtBacSi.Rows.Count == 0)
                {
                    dgvHieuSuatBacSi.DataSource = null;
                    return;
                }

                // Create result table
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("STT", typeof(int));
                dtResult.Columns.Add("MaBS", typeof(string));
                dtResult.Columns.Add("TenBS", typeof(string));
                dtResult.Columns.Add("TenCK", typeof(string));
                dtResult.Columns.Add("TongLich", typeof(int));
                dtResult.Columns.Add("DaKham", typeof(int));
                dtResult.Columns.Add("HuyVang", typeof(int));
                dtResult.Columns.Add("TyLeHoanThanh", typeof(string));

                int stt = 1;

                // Calculate performance for each doctor across the date range
                foreach (DataRow drBS in dtBacSi.Rows)
                {
                    string maBS = drBS["MaBS"].ToString();
                    string tenBS = drBS["TenBS"].ToString();
                    string tenCK = drBS["ChuyenKhoa"].ToString();

                    // Get aggregated statistics for the date range
                    DataTable dtStats = GetDoctorStatsForDateRange(maBS, tuNgay, denNgay);

                    if (dtStats != null && dtStats.Rows.Count > 0)
                    {
                        DataRow drStats = dtStats.Rows[0];
                        int tongLich = Convert.ToInt32(drStats["TongLich"]);

                        // Only include doctors with appointments in the date range
                        if (tongLich > 0)
                        {
                            DataRow newRow = dtResult.NewRow();
                            newRow["STT"] = stt++;
                            newRow["MaBS"] = maBS;
                            newRow["TenBS"] = tenBS;
                            newRow["TenCK"] = tenCK;
                            newRow["TongLich"] = tongLich;
                            newRow["DaKham"] = drStats["DaKham"];
                            newRow["HuyVang"] = drStats["HuyVang"];

                            decimal tyLe = Convert.ToDecimal(drStats["TyLeHoanThanh"]);
                            newRow["TyLeHoanThanh"] = $"{tyLe:F1}%";

                            dtResult.Rows.Add(newRow);
                        }
                    }
                }

                dgvHieuSuatBacSi.DataSource = dtResult;
                FormatHieuSuatDataGridView();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tải thống kê hiệu suất: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get doctor statistics for a date range
        /// Calculates aggregated statistics by iterating through months in the range
        /// </summary>
        private DataTable GetDoctorStatsForDateRange(string maBS, DateTime tuNgay, DateTime denNgay)
        {
            int tongLich = 0;
            int daKham = 0;
            int huyVang = 0;

            // Iterate through each month in the date range
            DateTime currentDate = new DateTime(tuNgay.Year, tuNgay.Month, 1);
            DateTime endDate = new DateTime(denNgay.Year, denNgay.Month, 1);

            while (currentDate <= endDate)
            {
                DataTable dtMonth = BaoCaoBLL.HieuSuatBacSi(maBS, currentDate.Month, currentDate.Year);

                if (dtMonth != null && dtMonth.Rows.Count > 0)
                {
                    DataRow row = dtMonth.Rows[0];
                    tongLich += Convert.ToInt32(row["TongLich"]);
                    daKham += Convert.ToInt32(row["DaKham"]);
                    huyVang += Convert.ToInt32(row["HuyVang"]);
                }

                currentDate = currentDate.AddMonths(1);
            }

            // Calculate completion rate
            decimal tyLeHoanThanh = tongLich > 0 ? (decimal)daKham / tongLich * 100 : 0;

            // Create result table
            DataTable dtResult = new DataTable();
            dtResult.Columns.Add("TongLich", typeof(int));
            dtResult.Columns.Add("DaKham", typeof(int));
            dtResult.Columns.Add("HuyVang", typeof(int));
            dtResult.Columns.Add("TyLeHoanThanh", typeof(decimal));

            DataRow resultRow = dtResult.NewRow();
            resultRow["TongLich"] = tongLich;
            resultRow["DaKham"] = daKham;
            resultRow["HuyVang"] = huyVang;
            resultRow["TyLeHoanThanh"] = tyLeHoanThanh;
            dtResult.Rows.Add(resultRow);

            return dtResult;
        }

        #endregion

        #region Private Methods - DataGridView Configuration

        /// <summary>
        /// Configure DataGridView initial settings
        /// </summary>
        private void ConfigureDataGridViews()
        {
            // Configure dgvPhieuKham
            ConfigureDataGridView(dgvPhieuKham);

            // Configure dgvHieuSuatBacSi
            ConfigureDataGridView(dgvHieuSuatBacSi);
        }

        /// <summary>
        /// Configure a single DataGridView with standard styling
        /// </summary>
        private void ConfigureDataGridView(DataGridView dgv)
        {
            // Header style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            // Row style
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(5, 5, 5);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(5, 5, 5);
            dgv.DefaultCellStyle.Padding = new Padding(5);

            // Alternating row style
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Row height
            dgv.RowTemplate.Height = 44;
        }

        /// <summary>
        /// Format PhieuKham DataGridView columns after data binding
        /// </summary>
        private void FormatPhieuKhamDataGridView()
        {
            if (dgvPhieuKham.Columns.Count == 0)
                return;

            // Hide unnecessary columns
            HideColumn(dgvPhieuKham, "MaPK");
            HideColumn(dgvPhieuKham, "MaLich");
            HideColumn(dgvPhieuKham, "CCCD");
            HideColumn(dgvPhieuKham, "NgaySinh");
            HideColumn(dgvPhieuKham, "GioiTinh");
            HideColumn(dgvPhieuKham, "TrangThaiDot");
            HideColumn(dgvPhieuKham, "LoaiDot");
            HideColumn(dgvPhieuKham, "TrieuChung");
            HideColumn(dgvPhieuKham, "ChanDoan");
            HideColumn(dgvPhieuKham, "GhiChu");
            HideColumn(dgvPhieuKham, "KetLuan");
            HideColumn(dgvPhieuKham, "LoiDan");

            // Configure visible columns
            ConfigureColumn(dgvPhieuKham, "STT", "STT", 60, DataGridViewContentAlignment.MiddleCenter, 0);
            ConfigureColumn(dgvPhieuKham, "MaDot", "Mã đợt", 100, DataGridViewContentAlignment.MiddleCenter, 1);
            ConfigureColumn(dgvPhieuKham, "TenBN", "Tên bệnh nhân", 200, DataGridViewContentAlignment.MiddleLeft, 2);
            ConfigureColumn(dgvPhieuKham, "TenBS", "Bác sĩ", 180, DataGridViewContentAlignment.MiddleLeft, 3);
            ConfigureColumn(dgvPhieuKham, "TenCK", "Chuyên khoa", 150, DataGridViewContentAlignment.MiddleLeft, 4);
            ConfigureColumn(dgvPhieuKham, "SoPhong", "Phòng", 80, DataGridViewContentAlignment.MiddleCenter, 5);
            ConfigureColumn(dgvPhieuKham, "NgayKham", "Ngày khám", 120, DataGridViewContentAlignment.MiddleCenter, 6);
            ConfigureColumn(dgvPhieuKham, "TrangThaiLich", "Trạng thái", 120, DataGridViewContentAlignment.MiddleCenter, 7);

            // Format NgayKham column
            if (dgvPhieuKham.Columns.Contains("NgayKham"))
            {
                dgvPhieuKham.Columns["NgayKham"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            // Apply status colors
            ApplyStatusColors(dgvPhieuKham, "TrangThaiLich");
        }

        /// <summary>
        /// Format HieuSuat DataGridView columns after data binding
        /// </summary>
        private void FormatHieuSuatDataGridView()
        {
            if (dgvHieuSuatBacSi.Columns.Count == 0)
                return;

            // Hide MaBS column
            HideColumn(dgvHieuSuatBacSi, "MaBS");

            // Configure visible columns
            ConfigureColumn(dgvHieuSuatBacSi, "STT", "STT", 60, DataGridViewContentAlignment.MiddleCenter, 0);
            ConfigureColumn(dgvHieuSuatBacSi, "TenBS", "Tên bác sĩ", 250, DataGridViewContentAlignment.MiddleLeft, 1);
            ConfigureColumn(dgvHieuSuatBacSi, "TenCK", "Chuyên khoa", 200, DataGridViewContentAlignment.MiddleLeft, 2);
            ConfigureColumn(dgvHieuSuatBacSi, "TongLich", "Tổng lịch", 120, DataGridViewContentAlignment.MiddleCenter, 3);
            ConfigureColumn(dgvHieuSuatBacSi, "DaKham", "Đã khám", 120, DataGridViewContentAlignment.MiddleCenter, 4);
            ConfigureColumn(dgvHieuSuatBacSi, "HuyVang", "Hủy/Vắng", 120, DataGridViewContentAlignment.MiddleCenter, 5);
            ConfigureColumn(dgvHieuSuatBacSi, "TyLeHoanThanh", "Tỷ lệ hoàn thành", 150, DataGridViewContentAlignment.MiddleCenter, 6);
        }

        /// <summary>
        /// Helper method to hide a column if it exists
        /// </summary>
        private void HideColumn(DataGridView dgv, string columnName)
        {
            if (dgv.Columns.Contains(columnName))
                dgv.Columns[columnName].Visible = false;
        }

        /// <summary>
        /// Helper method to configure a column
        /// </summary>
        private void ConfigureColumn(DataGridView dgv, string columnName, string headerText, int width, 
            DataGridViewContentAlignment alignment, int displayIndex)
        {
            if (dgv.Columns.Contains(columnName))
            {
                dgv.Columns[columnName].HeaderText = headerText;
                dgv.Columns[columnName].Width = width;
                dgv.Columns[columnName].DefaultCellStyle.Alignment = alignment;
                dgv.Columns[columnName].DisplayIndex = displayIndex;
            }
        }

        /// <summary>
        /// Apply color coding to status column based on appointment status
        /// </summary>
        private void ApplyStatusColors(DataGridView dgv, string statusColumnName)
        {
            if (!dgv.Columns.Contains(statusColumnName))
                return;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[statusColumnName].Value != null)
                {
                    string trangThai = row.Cells[statusColumnName].Value.ToString();
                    DataGridViewCell cell = row.Cells[statusColumnName];

                    switch (trangThai)
                    {
                        case "Chờ khám":
                            cell.Style.BackColor = Color.FromArgb(255, 243, 224); // Light orange
                            cell.Style.ForeColor = Color.FromArgb(230, 81, 0);    // Dark orange
                            cell.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;

                        case "Đã khám":
                            cell.Style.BackColor = Color.FromArgb(232, 245, 233); // Light green
                            cell.Style.ForeColor = Color.FromArgb(46, 125, 50);   // Dark green
                            cell.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;

                        case "Chuyển phòng":
                            cell.Style.BackColor = Color.FromArgb(255, 248, 225); // Light yellow-orange
                            cell.Style.ForeColor = Color.FromArgb(245, 127, 23);  // Orange
                            cell.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;

                        case "Hủy":
                        case "Không đến":
                            cell.Style.BackColor = Color.FromArgb(255, 235, 238); // Light red
                            cell.Style.ForeColor = Color.FromArgb(198, 40, 40);   // Dark red
                            cell.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;

                        default:
                            cell.Style.BackColor = Color.White;
                            cell.Style.ForeColor = Color.FromArgb(5, 5, 5);
                            break;
                    }
                }
            }
        }

        #endregion

        #region Private Methods - Printing

        /// <summary>
        /// Print page event handler
        /// Requirements: 10.7
        /// </summary>
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 12, FontStyle.Bold);
            Font normalFont = new Font("Segoe UI", 10);
            Font smallFont = new Font("Segoe UI", 9);

            float yPos = 50;
            float leftMargin = 50;
            float rightMargin = e.PageBounds.Width - 50;

            // Title
            string title = "PHÒNG KHÁM HƯNG HÀ";
            SizeF titleSize = g.MeasureString(title, titleFont);
            g.DrawString(title, titleFont, Brushes.Black, (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += titleSize.Height + 5;

            // Subtitle
            string subtitle = "BÁO CÁO THỐNG KÊ";
            SizeF subtitleSize = g.MeasureString(subtitle, headerFont);
            g.DrawString(subtitle, headerFont, Brushes.Black, (e.PageBounds.Width - subtitleSize.Width) / 2, yPos);
            yPos += subtitleSize.Height + 20;

            // Date range
            string dateRange = $"Từ ngày: {dtpTuNgay.Value:dd/MM/yyyy} - Đến ngày: {dtpDenNgay.Value:dd/MM/yyyy}";
            g.DrawString(dateRange, normalFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            // Print date
            string printDate = $"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}";
            g.DrawString(printDate, smallFont, Brushes.Gray, leftMargin, yPos);
            yPos += 40;

            // Section 1: Medical Records Summary
            if (dgvPhieuKham.Rows.Count > 0)
            {
                g.DrawString("THỐNG KÊ PHIẾU KHÁM", headerFont, Brushes.Black, leftMargin, yPos);
                yPos += 30;

                g.DrawString($"Tổng số phiếu khám: {dgvPhieuKham.Rows.Count}", normalFont, Brushes.Black, leftMargin + 20, yPos);
                yPos += 30;
            }

            // Section 2: Doctor Performance
            if (dgvHieuSuatBacSi.Rows.Count > 0)
            {
                g.DrawString("HIỆU SUẤT BÁC SĨ", headerFont, Brushes.Black, leftMargin, yPos);
                yPos += 30;

                // Table header
                float col1 = leftMargin + 20;
                float col2 = col1 + 200;
                float col3 = col2 + 100;
                float col4 = col3 + 100;
                float col5 = col4 + 100;

                g.DrawString("Tên bác sĩ", smallFont, Brushes.Black, col1, yPos);
                g.DrawString("Tổng lịch", smallFont, Brushes.Black, col2, yPos);
                g.DrawString("Đã khám", smallFont, Brushes.Black, col3, yPos);
                g.DrawString("Hủy/Vắng", smallFont, Brushes.Black, col4, yPos);
                g.DrawString("Tỷ lệ", smallFont, Brushes.Black, col5, yPos);
                yPos += 25;

                // Draw line
                g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 10;

                // Table rows (limit to first 15 rows to fit on one page)
                int maxRows = Math.Min(15, dgvHieuSuatBacSi.Rows.Count);
                for (int i = 0; i < maxRows; i++)
                {
                    DataGridViewRow row = dgvHieuSuatBacSi.Rows[i];
                    g.DrawString(row.Cells["TenBS"].Value?.ToString() ?? "", smallFont, Brushes.Black, col1, yPos);
                    g.DrawString(row.Cells["TongLich"].Value?.ToString() ?? "", smallFont, Brushes.Black, col2, yPos);
                    g.DrawString(row.Cells["DaKham"].Value?.ToString() ?? "", smallFont, Brushes.Black, col3, yPos);
                    g.DrawString(row.Cells["HuyVang"].Value?.ToString() ?? "", smallFont, Brushes.Black, col4, yPos);
                    g.DrawString(row.Cells["TyLeHoanThanh"].Value?.ToString() ?? "", smallFont, Brushes.Black, col5, yPos);
                    yPos += 20;
                }

                if (dgvHieuSuatBacSi.Rows.Count > maxRows)
                {
                    yPos += 10;
                    g.DrawString($"(Còn {dgvHieuSuatBacSi.Rows.Count - maxRows} bác sĩ khác...)", smallFont, Brushes.Gray, col1, yPos);
                }
            }

            // Footer
            yPos = e.PageBounds.Height - 80;
            g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
            yPos += 10;
            g.DrawString("Phòng Khám Y Tế Hưng Hà", smallFont, Brushes.Gray, leftMargin, yPos);
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Public method to refresh report data
        /// Can be called from Mainform or other forms
        /// </summary>
        public void RefreshData()
        {
            LoadPhieuKhamData();
            LoadHieuSuatBacSi();
        }

        #endregion
    }
}
