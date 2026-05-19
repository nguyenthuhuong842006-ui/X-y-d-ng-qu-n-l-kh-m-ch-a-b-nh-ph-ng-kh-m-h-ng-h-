using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using PhongKhamYTe.BLL;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Forms
{
    /// <summary>
    /// Dashboard form - Trang chủ
    /// Displays statistics and list of appointments for today
    /// Requirements: 10.1, 10.2, 10.3, 10.5, 10.6, 10.8
    /// 
    /// Role-based views:
    /// - Doctors (10.8): View personal appointment statistics for the day
    /// - Managers (10.5): View clinic-wide statistics and performance metrics
    /// - Receptionists: View general clinic statistics
    /// </summary>
    public partial class frmTrangChu : Form
    {
        #region Events

        /// <summary>
        /// Event raised when a patient row is double-clicked
        /// Used for role-based navigation to appropriate forms
        /// </summary>
        public event EventHandler<PatientRowClickEventArgs> OnPatientRowClick;

        #endregion

        #region Constructor

        public frmTrangChu()
        {
            InitializeComponent();
            ConfigureDataGridView();
        }

        #endregion

        #region Form Events

        /// <summary>
        /// Form load event - Initialize data
        /// </summary>
        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            try
            {
                // Display current date in Vietnamese format
                DisplayCurrentDate();

                // Customize UI based on user role
                CustomizeUIForRole();

                // Load statistics and appointment list
                LoadDashboardData();
            }
            catch (Exception ex)
{
                MessageBox.Show(
                    $"Lỗi khi tải dữ liệu trang chủ:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Refresh button click event
        /// </summary>
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                LoadDashboardData();
                MessageBox.Show(
                    "Đã làm mới dữ liệu thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi làm mới dữ liệu:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Customize UI based on user role
        /// Requirements: 10.5, 10.8
        /// </summary>
        private void CustomizeUIForRole()
        {
            // Add null checks for safety
            if (lblTitle == null || lblDanhSachTitle == null)
                return;
                
            if (SessionManager.IsBacSi)
            {
                // Doctor view - show personal statistics
                lblTitle.Text = $"🏠 Trang chủ - {SessionManager.TenNhanVien}";
                lblDanhSachTitle.Text = "DANH SÁCH LỊCH KHÁM CỦA TÔI HÔM NAY";
            }
            else if (SessionManager.IsQuanLy)
            {
                // Manager view - show clinic-wide statistics
                lblTitle.Text = "🏠 Trang chủ - Tổng quan phòng khám";
                lblDanhSachTitle.Text = "DANH SÁCH LỊCH KHÁM HÔM NAY";
            }
            else
            {
                // Receptionist and other roles - show general view
                lblTitle.Text = "🏠 Trang chủ";
                lblDanhSachTitle.Text = "DANH SÁCH LỊCH KHÁM HÔM NAY";
            }
        }

        /// <summary>
        /// Display current date in Vietnamese format
        /// </summary>
        private void DisplayCurrentDate()
        {
            // Add null check
            if (lblNgayHomNay == null)
                return;
                
            DateTime today = DateTime.Now;
            CultureInfo viCulture = new CultureInfo("vi-VN");

            // Format: "Thứ Hai, 28 tháng 4 năm 2026"
            string dayOfWeek = viCulture.DateTimeFormat.GetDayName(today.DayOfWeek);
            dayOfWeek = char.ToUpper(dayOfWeek[0]) + dayOfWeek.Substring(1);

            lblNgayHomNay.Text = $"{dayOfWeek}, {today.Day} tháng {today.Month} năm {today.Year}";
        }

        /// <summary>
        /// Load dashboard data (statistics + appointment list)
        /// Calls sp_ThongKeLichKhamHomNay and sp_LayDanhSachLichKhamTheoNgay
        /// Requirements: 10.5, 10.8
        /// </summary>
        private void LoadDashboardData()
        {
            // Get current date
            DateTime today = DateTime.Today;

            // BLL tự xử lý filter theo role (BS chỉ thấy lịch của mình)
            LoadStatistics(today, null);
            LoadAppointmentList(today, null);
        }

        /// <summary>
        /// Load statistics from sp_ThongKeLichKhamHomNay
        /// Requirements: 10.1, 10.2, 10.8
        /// </summary>
        private void LoadStatistics(DateTime ngayKham, string _maBS)
        {
            try
            {
                DataTable dt = LichKhamBLL.GetDashboardStats(ngayKham);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // Update statistics cards with DBNull checks
                    if (lblTongLichValue != null)
                        lblTongLichValue.Text = row["TongLich"] == DBNull.Value ? "0" : row["TongLich"].ToString();
                    if (lblChoKhamValue != null)
                        lblChoKhamValue.Text = row["ChoKham"] == DBNull.Value ? "0" : row["ChoKham"].ToString();
                    if (lblDaKhamValue != null)
                        lblDaKhamValue.Text = row["DaKham"] == DBNull.Value ? "0" : row["DaKham"].ToString();

                    // Combine Huy and VangMat with DBNull checks
                    if (lblHuyVangValue != null)
                    {
                        int huy = row["Huy"] == DBNull.Value ? 0 : Convert.ToInt32(row["Huy"]);
                        int vangMat = row["VangMat"] == DBNull.Value ? 0 : Convert.ToInt32(row["VangMat"]);
                        lblHuyVangValue.Text = (huy + vangMat).ToString();
                    }
                }
                else
                {
                    // No data - reset to 0
                    if (lblTongLichValue != null) lblTongLichValue.Text = "0";
                    if (lblChoKhamValue != null) lblChoKhamValue.Text = "0";
                    if (lblDaKhamValue != null) lblDaKhamValue.Text = "0";
                    if (lblHuyVangValue != null) lblHuyVangValue.Text = "0";
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tải thống kê: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Load appointment list from sp_LayDanhSachLichKhamTheoNgay
        /// Requirements: 10.3, 10.8
        /// </summary>
        private void LoadAppointmentList(DateTime ngayKham, string _maBS)
        {
            try
            {
                // Add null check for dgvLichKham
                if (dgvLichKham == null)
                    return;
                    
                DataTable dt = LichKhamBLL.GetDanhSachLichKhamHomNay(ngayKham);

                if (dt != null)
                {
                    // Add STT column
                    dt.Columns.Add("STT", typeof(int));
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        dt.Rows[i]["STT"] = i + 1;
                    }

                    dgvLichKham.DataSource = dt;
                    FormatDataGridView();
                }
                else
                {
                    dgvLichKham.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tải danh sách lịch khám: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Configure DataGridView initial settings
        /// </summary>
        private void ConfigureDataGridView()
        {
            // Header style
            dgvLichKham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvLichKham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLichKham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvLichKham.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLichKham.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            // Row style
            dgvLichKham.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvLichKham.DefaultCellStyle.ForeColor = Color.FromArgb(5, 5, 5);
            dgvLichKham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvLichKham.DefaultCellStyle.SelectionForeColor = Color.FromArgb(5, 5, 5);
            dgvLichKham.DefaultCellStyle.Padding = new Padding(5);

            // Alternating row style
            dgvLichKham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Row height
            dgvLichKham.RowTemplate.Height = 44;
            
            // Add double-click event for role-based navigation
            dgvLichKham.CellDoubleClick += DgvLichKham_CellDoubleClick;
        }

        /// <summary>
        /// Format DataGridView columns after data binding
        /// </summary>
        private void FormatDataGridView()
        {
            if (dgvLichKham.Columns.Count == 0)
                return;

            // Hide unnecessary columns
            if (dgvLichKham.Columns.Contains("MaLich"))
                dgvLichKham.Columns["MaLich"].Visible = false;
            if (dgvLichKham.Columns.Contains("NgaySinh"))
                dgvLichKham.Columns["NgaySinh"].Visible = false;
            if (dgvLichKham.Columns.Contains("GioiTinh"))
                dgvLichKham.Columns["GioiTinh"].Visible = false;
            if (dgvLichKham.Columns.Contains("LoaiLich"))
                dgvLichKham.Columns["LoaiLich"].Visible = false;
            if (dgvLichKham.Columns.Contains("NgayKham"))
                dgvLichKham.Columns["NgayKham"].Visible = false;
            if (dgvLichKham.Columns.Contains("LoaiDot"))
                dgvLichKham.Columns["LoaiDot"].Visible = false;
            if (dgvLichKham.Columns.Contains("TrangThaiDot"))
                dgvLichKham.Columns["TrangThaiDot"].Visible = false;

            // Configure visible columns
            // STT
            if (dgvLichKham.Columns.Contains("STT"))
            {
                dgvLichKham.Columns["STT"].HeaderText = "STT";
                dgvLichKham.Columns["STT"].Width = 60;
                dgvLichKham.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvLichKham.Columns["STT"].DisplayIndex = 0;
            }

            // Mã đợt
            if (dgvLichKham.Columns.Contains("MaDot"))
            {
                dgvLichKham.Columns["MaDot"].HeaderText = "Mã đợt";
                dgvLichKham.Columns["MaDot"].Width = 100;
                dgvLichKham.Columns["MaDot"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvLichKham.Columns["MaDot"].DisplayIndex = 1;
            }

            // Tên bệnh nhân
            if (dgvLichKham.Columns.Contains("TenBN"))
            {
                dgvLichKham.Columns["TenBN"].HeaderText = "Tên bệnh nhân";
                dgvLichKham.Columns["TenBN"].Width = 200;
                dgvLichKham.Columns["TenBN"].DisplayIndex = 2;
            }

            // Bác sĩ
            if (dgvLichKham.Columns.Contains("TenBS"))
            {
                dgvLichKham.Columns["TenBS"].HeaderText = "Bác sĩ";
                dgvLichKham.Columns["TenBS"].Width = 180;
                dgvLichKham.Columns["TenBS"].DisplayIndex = 3;
            }

            // Chuyên khoa
            if (dgvLichKham.Columns.Contains("TenCK"))
            {
                dgvLichKham.Columns["TenCK"].HeaderText = "Chuyên khoa";
                dgvLichKham.Columns["TenCK"].Width = 150;
                dgvLichKham.Columns["TenCK"].DisplayIndex = 4;
            }

            // Phòng
            if (dgvLichKham.Columns.Contains("SoPhong"))
            {
                dgvLichKham.Columns["SoPhong"].HeaderText = "Phòng";
                dgvLichKham.Columns["SoPhong"].Width = 80;
                dgvLichKham.Columns["SoPhong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvLichKham.Columns["SoPhong"].DisplayIndex = 5;
            }

            // Trạng thái
            if (dgvLichKham.Columns.Contains("TrangThai"))
            {
                dgvLichKham.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgvLichKham.Columns["TrangThai"].Width = 120;
                dgvLichKham.Columns["TrangThai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvLichKham.Columns["TrangThai"].DisplayIndex = 6;
            }

            // Apply status colors
            ApplyStatusColors();
        }

        /// <summary>
        /// Handle double-click on appointment list for role-based navigation
        /// Raises OnPatientRowClick event for Mainform to handle navigation
        /// </summary>
        private void DgvLichKham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header clicks

            try
            {
                DataGridViewRow row = dgvLichKham.Rows[e.RowIndex];
                
                // Get appointment information
                string maDot = row.Cells["MaDot"]?.Value?.ToString();
                object maLichObj = row.Cells["MaLich"]?.Value;
                object maBNObj = row.Cells["MaBN"]?.Value;
                string tenBN = row.Cells["TenBN"]?.Value?.ToString();
                
                // Validate required data
                if (string.IsNullOrEmpty(maDot) || maLichObj == null || maLichObj == DBNull.Value)
                {
                    MessageBox.Show("Không thể lấy thông tin lịch khám.", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maLich = Convert.ToInt32(maLichObj);
                int maBN = maBNObj != null && maBNObj != DBNull.Value ? Convert.ToInt32(maBNObj) : 0;

                // Raise event for Mainform to handle navigation
                OnPatientRowClick?.Invoke(this, new PatientRowClickEventArgs(maBN, maDot, maLich, tenBN));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở thông tin lịch khám:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Apply color coding to status column based on appointment status
        /// </summary>
        private void ApplyStatusColors()
        {
            if (!dgvLichKham.Columns.Contains("TrangThai"))
                return;

            foreach (DataGridViewRow row in dgvLichKham.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    DataGridViewCell cell = row.Cells["TrangThai"];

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

        #region Public Methods

        /// <summary>
        /// Public method to refresh dashboard data
        /// Can be called from Mainform or other forms
        /// </summary>
        public void RefreshData()
        {
            LoadDashboardData();
        }

        #endregion
    }
}
