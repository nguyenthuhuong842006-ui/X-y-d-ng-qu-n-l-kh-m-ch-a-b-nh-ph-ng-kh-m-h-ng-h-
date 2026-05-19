using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PhongKhamYTe.BLL;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Forms
{
    public partial class frmPhieuKham : Form
    {
        private DataTable dtLichKham;
        private int selectedMaLich = -1;
        private int selectedMaPK = -1;
        private int selectedMaBN = -1;
        private string selectedMaDot = "";
        private DataRow selectedPatientData = null;

        /// <summary>
        /// Default constructor
        /// </summary>
        public frmPhieuKham()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Constructor with appointment ID
        /// Called when navigating from frmTrangChu
        /// </summary>
        /// <param name="maLich">Appointment ID to load</param>
        public frmPhieuKham(int maLich)
        {
            InitializeComponent();
            
            // Store the appointment ID to load after form initialization
            selectedMaLich = maLich;
        }

        private void frmPhieuKham_Load(object sender, EventArgs e)
        {
            // Check if user is a doctor
            if (!SessionManager.IsBacSi)
            {
                MessageBox.Show("Chỉ bác sĩ mới có quyền truy cập phiếu khám.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            ConfigureDataGridView();
            LoadLichKhamHomNay();
            InitializeTab2();
            
            // Configure tab visibility based on doctor type (Requirement 19.2, 19.3, 19.4)
            ConfigureTabVisibilityByRole();
            
            // Block keyboard shortcuts for tab navigation (Requirement 19.4)
            this.KeyPreview = true;
            this.KeyDown += frmPhieuKham_KeyDown;
            
            // Add tab selection event handler to refresh data when switching tabs
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
            
            // Initialize Tab 2B for BS Chuẩn Đoán
            if (SessionManager.IsBacSiChuanDoan)
            {
                InitializeTab2B();
                InitializeTab3();
            }
            
            // If constructor was called with maLich, load that appointment
            if (selectedMaLich > 0)
            {
                LoadAppointmentByID(selectedMaLich);
            }
        }

        /// <summary>
        /// Load specific appointment by ID and navigate to Tab 2
        /// Called when navigating from frmTrangChu
        /// </summary>
        private void LoadAppointmentByID(int maLich)
        {
            try
            {
                // Find the appointment in the loaded list
                if (dtLichKham != null)
                {
                    DataRow[] rows = dtLichKham.Select($"MaLich = {maLich}");
                    
                    if (rows.Length > 0)
                    {
                        // Set selected data
                        selectedPatientData = rows[0];
                        selectedMaLich = maLich;
                        
                        // Safely get MaPK
                        if (selectedPatientData["MaPK"] != null && selectedPatientData["MaPK"] != DBNull.Value)
                        {
                            selectedMaPK = Convert.ToInt32(selectedPatientData["MaPK"]);
                        }
                        
                        // Safely get MaBN
                        if (selectedPatientData["MaBN"] != null && selectedPatientData["MaBN"] != DBNull.Value)
                        {
                            selectedMaBN = Convert.ToInt32(selectedPatientData["MaBN"]);
                        }
                        
                        // Safely get MaDot
                        if (selectedPatientData["MaDot"] != null && selectedPatientData["MaDot"] != DBNull.Value)
                        {
                            selectedMaDot = selectedPatientData["MaDot"].ToString();
                        }
                        
                        // Switch to Tab 2 and fill patient information
                        tabControl.SelectedIndex = 1;
                        
                        // Show appropriate panel based on doctor type
                        ShowAppropriateTab2Panel();
                        
                        // Fill patient info for Tab 2A (BS Chuyên Khoa)
                        if (SessionManager.IsBacSiChuyenKhoa)
                        {
                            FillPatientInfo();
                        }
                        // Fill patient info for Tab 2B (BS Chuẩn Đoán)
                        else if (SessionManager.IsBacSiChuanDoan)
                        {
                            FillPatientInfoTab2B();
                        }
                        
                        // Highlight the row in Tab 1
                        HighlightAppointmentRow(maLich);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy lịch khám trong danh sách hôm nay.", 
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin lịch khám:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Highlight the appointment row in the DataGridView
        /// </summary>
        private void HighlightAppointmentRow(int maLich)
        {
            try
            {
                foreach (DataGridViewRow row in dgvLichKham.Rows)
                {
                    if (row.Cells["MaLich"].Value != null && 
                        Convert.ToInt32(row.Cells["MaLich"].Value) == maLich)
                    {
                        row.Selected = true;
                        dgvLichKham.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
            catch
            {
                // Silently ignore errors in highlighting
            }
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Refresh data when switching to different tabs
            // Only refresh if we have a selected patient to avoid unnecessary calls
            if (tabControl.SelectedIndex == 0)
            {
                // Tab 1: Refresh appointment list
                LoadLichKhamHomNay();
            }
            else if (tabControl.SelectedIndex == 1 && !string.IsNullOrEmpty(selectedMaDot))
            {
                // Tab 2: Refresh based on doctor type (only if patient selected)
                if (SessionManager.IsBacSiChuanDoan)
                {
                    LoadTheoDoiCK(); // Refresh bảng theo dõi chỉ định chuyên khoa
                }
                // Tab 2A for specialist doctors is loaded when patient is selected
            }
            else if (tabControl.SelectedIndex == 2 && SessionManager.IsBacSiChuanDoan && !string.IsNullOrEmpty(selectedMaDot))
            {
                // Tab 3: Refresh tổng hợp data (only if patient selected)
                LoadTab3WhenSelected();
            }
        }

        #region Initialize

        private void ConfigureTabVisibilityByRole()
        {
            // Requirement 19.2, 19.3, 19.4: Configure tab visibility based on doctor type
            // 
            // CURRENT STATE (Sprint 5):
            // - Tab 1: Lịch Hôm Nay (visible to all doctors)
            // - Tab 2: Khám Bệnh (currently serves BOTH Tab 2A and Tab 2B)
            // - Tab 3: NOT YET IMPLEMENTED (will be added in future tasks)
            //
            // FUTURE STATE (when Tab 2B and Tab 3 are implemented):
            // - BS Chuẩn Đoán: Tab 1, Tab 2B (Chỉ Định & Theo Dõi), Tab 3 (Tổng Hợp)
            // - BS Chuyên Khoa: Tab 1, Tab 2A (Khám & Kết Quả)
            //
            // TODO: When Tab 2B and Tab 3 are implemented:
            // 1. Separate Tab 2 into Tab 2A and Tab 2B
            // 2. Add Tab 3 for BS Chuẩn Đoán
            // 3. Use tabControl.TabPages.Remove() to hide restricted tabs
            // 4. Add tabControl_Selecting event to prevent mouse-based tab switching
            
            if (SessionManager.IsBacSiChuanDoan)
            {
                // BS Chuẩn Đoán: Show Tab 1, Tab 2B (Chỉ Định & Theo Dõi), Tab 3 (Tổng Hợp)
                // Hide Tab 2A (Khám & Kết Quả)
                // Currently Tab 2 serves as Tab 2B placeholder
                tabLichHomNay.Text = "📅 Lịch Hôm Nay";
                tabKhamBenh.Text = "📋 Chỉ Định & Theo Dõi"; // Will be Tab 2B
            }
            else if (SessionManager.IsBacSiChuyenKhoa)
            {
                // BS Chuyên Khoa: Show Tab 1, Tab 2A (Khám & Kết Quả)
                // Hide Tab 2B and Tab 3
                // Currently Tab 2 serves as Tab 2A
                tabLichHomNay.Text = "📅 Lịch Hôm Nay";
                tabKhamBenh.Text = "🩺 Khám & Kết Quả"; // Tab 2A
            }
        }

        private void frmPhieuKham_KeyDown(object sender, KeyEventArgs e)
        {
            // Requirement 19.4: Block keyboard shortcuts for tab navigation
            // Prevent Ctrl+Tab, Ctrl+Shift+Tab, Ctrl+PageUp, Ctrl+PageDown
            if (e.Control)
            {
                if (e.KeyCode == Keys.Tab || 
                    e.KeyCode == Keys.PageUp || 
                    e.KeyCode == Keys.PageDown)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
            }
            
            // Block F6 (cycle through panels)
            if (e.KeyCode == Keys.F6)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            
            // Block Alt+PageUp/PageDown (alternative tab navigation)
            if (e.Alt && (e.KeyCode == Keys.PageUp || e.KeyCode == Keys.PageDown))
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            
            // Block Ctrl+1, Ctrl+2, etc. (direct tab index access)
            if (e.Control && e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D9)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
        }

        private void ConfigureDataGridView()
        {
            dgvLichKham.AutoGenerateColumns = false;
            dgvLichKham.AllowUserToAddRows = false;
            dgvLichKham.AllowUserToDeleteRows = false;
            dgvLichKham.ReadOnly = true;
            dgvLichKham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichKham.MultiSelect = false;
            dgvLichKham.RowHeadersVisible = false;
            dgvLichKham.BackgroundColor = Color.White;
            dgvLichKham.BorderStyle = BorderStyle.None;
            dgvLichKham.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLichKham.GridColor = Color.FromArgb(240, 242, 245);
            dgvLichKham.RowTemplate.Height = 44;
            
            // Column header style
            dgvLichKham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvLichKham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLichKham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvLichKham.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvLichKham.ColumnHeadersHeight = 40;
            dgvLichKham.EnableHeadersVisualStyles = false;
            
            // Row style
            dgvLichKham.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvLichKham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvLichKham.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvLichKham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Define columns
            dgvLichKham.Columns.Clear();
            
            // Hidden columns for data binding
            dgvLichKham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaLich",
                DataPropertyName = "MaLich",
                Visible = false
            });
            
            dgvLichKham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaPK",
                DataPropertyName = "MaPK",
                Visible = false
            });
            
            dgvLichKham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaBN",
                DataPropertyName = "MaBN",
                Visible = false
            });
            
            // STT column
            DataGridViewTextBoxColumn colSTT = new DataGridViewTextBoxColumn
            {
                Name = "STT",
                HeaderText = "STT",
                Width = 60
            };
            dgvLichKham.Columns.Add(colSTT);
            
            dgvLichKham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenBN",
                HeaderText = "Tên bệnh nhân",
                DataPropertyName = "TenBN",
                Width = 200
            });
            
            dgvLichKham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaDot",
                HeaderText = "Mã đợt",
                DataPropertyName = "MaDot",
                Width = 150
            });
            
            dgvLichKham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LoaiLich",
                HeaderText = "Loại lịch",
                DataPropertyName = "LoaiLich",
                Width = 150
            });
            
            dgvLichKham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "TrangThai",
                Width = 150
            });
        }

        #endregion

        #region Load Data

        private void LoadLichKhamHomNay()
        {
            try
            {
                lblLoading.Visible = true;
                lblLoading.Text = "Đang tải danh sách lịch khám...";

                // Call stored procedure to get today's appointments
                dtLichKham = LichKhamBLL.LayLichKhamHomNay();

                // Add STT column
                if (dtLichKham != null && dtLichKham.Columns.Contains("STT") == false)
                {
                    dtLichKham.Columns.Add("STT", typeof(int));
                    for (int i = 0; i < dtLichKham.Rows.Count; i++)
                    {
                        dtLichKham.Rows[i]["STT"] = i + 1;
                    }
                }

                dgvLichKham.DataSource = dtLichKham;
                
                // Apply row styling based on status
                ApplyRowStyling();

                // Update statistics
                UpdateStatistics();

                lblLoading.Visible = false;
            }
            catch (Exception ex)
            {
                lblLoading.Visible = false;
                MessageBox.Show($"Lỗi khi tải danh sách lịch khám:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRowStyling()
        {
            foreach (DataGridViewRow row in dgvLichKham.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    
                    // Color coding based on status
                    switch (trangThai)
                    {
                        case "Chờ khám":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 251, 230); // Light yellow
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(245, 158, 11); // Orange
                            row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;
                        
                        case "Đã khám":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244); // Light green
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(34, 197, 94); // Green
                            row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;

                        case "Chuyển phòng":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225); // Light yellow-orange
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(245, 127, 23); // Orange
                            row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;
                        
                        default:
                            row.DefaultCellStyle.ForeColor = Color.Gray;
                            break;
                    }
                }
            }
        }

        private void UpdateStatistics()
        {
            if (dtLichKham == null || dtLichKham.Rows.Count == 0)
            {
                lblThongKe.Text = "Không có lịch khám hôm nay";
                return;
            }

            int tongLich = dtLichKham.Rows.Count;
            int choKham = 0;
            int daKham = 0;

            foreach (DataRow row in dtLichKham.Rows)
            {
                string trangThai = row["TrangThai"].ToString();
                if (trangThai == "Chờ khám")
                    choKham++;
                else if (trangThai == "Đã khám")
                    daKham++;
            }

            lblThongKe.Text = $"Tổng: {tongLich} lịch | Chờ khám: {choKham} | Đã khám: {daKham}";
        }

        #endregion

        #region Events

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLichKhamHomNay();
        }

        private void dgvLichKham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvLichKham.Rows[e.RowIndex];
                
                // Get appointment details from cells directly
                if (row.Cells["MaLich"].Value == null)
                {
                    return;
                }
                
                selectedMaLich = Convert.ToInt32(row.Cells["MaLich"].Value);
                
                // Safely get MaPK
                if (row.Cells["MaPK"].Value != null && row.Cells["MaPK"].Value != DBNull.Value)
                {
                    selectedMaPK = Convert.ToInt32(row.Cells["MaPK"].Value);
                }
                
                // Safely get MaBN
                if (row.Cells["MaBN"].Value != null && row.Cells["MaBN"].Value != DBNull.Value)
                {
                    selectedMaBN = Convert.ToInt32(row.Cells["MaBN"].Value);
                }
                
                // Safely get MaDot - try multiple approaches
                selectedMaDot = null;
                
                // Method 1: Try from DataRowView
                DataRowView drv = row.DataBoundItem as DataRowView;
                if (drv != null)
                {
                    if (drv.Row.Table.Columns.Contains("MaDot"))
                    {
                        selectedPatientData = drv.Row;
                        if (selectedPatientData["MaDot"] != DBNull.Value)
                        {
                            selectedMaDot = selectedPatientData["MaDot"].ToString();
                        }
                    }
                }
                
                // Method 2: Try from DataGridView cells
                if (string.IsNullOrEmpty(selectedMaDot))
                {
                    if (dgvLichKham.Columns.Contains("MaDot"))
                    {
                        if (row.Cells["MaDot"].Value != null && row.Cells["MaDot"].Value != DBNull.Value)
                        {
                            selectedMaDot = row.Cells["MaDot"].Value.ToString();
                        }
                    }
                }
                
                // Validate we have essential data
                if (string.IsNullOrEmpty(selectedMaDot))
                {
                    // Silently return without showing message - just don't navigate
                    return;
                }
                
                // Switch to Tab 2 and fill patient information
                tabControl.SelectedIndex = 1;
                
                // Show appropriate panel based on doctor type
                ShowAppropriateTab2Panel();
                
                // Fill patient info for Tab 2A (BS Chuyên Khoa)
                if (SessionManager.IsBacSiChuyenKhoa)
                {
                    FillPatientInfo();
                }
                // Fill patient info for Tab 2B (BS Chuẩn Đoán)
                else if (SessionManager.IsBacSiChuanDoan)
                {
                    FillPatientInfoTab2B();
                }
            }
            catch (Exception ex)
            {
                // Silently handle errors - don't show message boxes
                System.Diagnostics.Debug.WriteLine($"Error in dgvLichKham_CellDoubleClick: {ex.Message}");
            }
        }

        private void dgvLichKham_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLichKham.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvLichKham.SelectedRows[0];
                
                // Highlight selected row
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            }
        }

        #endregion

        #region Tab 2 - Khám Bệnh

        private void InitializeTab2()
        {
            // Disable all input controls initially
            txtTrieuChung.Enabled = false;
            txtChanDoan.Enabled = false;
            txtGhiChu.Enabled = false;
            btnLuu.Enabled = false;
            btnInPhieuCK.Enabled = false;
            btnKeDon.Enabled = false;
            btnTieuSu.Enabled = false;
            btnChuyenPhong.Enabled = false;
            btnHuyDot.Enabled = false;
        }

        private void FillPatientInfo()
        {
            if (selectedPatientData == null) return;

            try
            {
                // Fill patient information (left panel)
                lblTenBN_Value.Text = selectedPatientData["TenBN"].ToString();
                lblNgaySinh_Value.Text = Convert.ToDateTime(selectedPatientData["NgaySinh"]).ToString("dd/MM/yyyy");
                lblGioiTinh_Value.Text = selectedPatientData["GioiTinh"].ToString();
                lblSoDT_Value.Text = selectedPatientData["SoDienThoai"].ToString();
                lblMaDot_Value.Text = selectedPatientData["MaDot"].ToString();
                lblLoaiDot_Value.Text = selectedPatientData["LoaiDot"].ToString();

                // Fill examination data if exists
                if (selectedPatientData["TrieuChung"] != DBNull.Value)
                    txtTrieuChung.Text = selectedPatientData["TrieuChung"].ToString();
                else
                    txtTrieuChung.Text = "";

                if (selectedPatientData["ChanDoan"] != DBNull.Value)
                    txtChanDoan.Text = selectedPatientData["ChanDoan"].ToString();
                else
                    txtChanDoan.Text = "";

                if (selectedPatientData["GhiChu"] != DBNull.Value)
                    txtGhiChu.Text = selectedPatientData["GhiChu"].ToString();
                else
                    txtGhiChu.Text = "";

                // Enable input controls
                txtTrieuChung.Enabled = true;
                txtChanDoan.Enabled = true;
                txtGhiChu.Enabled = true;
                btnLuu.Enabled = true;
                btnInPhieuCK.Enabled = true;
                btnTieuSu.Enabled = true;
                btnChuyenPhong.Enabled = true;
                btnHuyDot.Enabled = true;
                
                // Show "Kê đơn" button only for QT2 (Requirement 6.6)
                string loaiDot = selectedPatientData["LoaiDot"].ToString();
                btnKeDon.Visible = (loaiDot == "QT2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị thông tin bệnh nhân:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtTrieuChung.Text))
                {
                    MessageBox.Show("Vui lòng nhập triệu chứng.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTrieuChung.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtChanDoan.Text))
                {
                    MessageBox.Show("Vui lòng nhập chẩn đoán.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtChanDoan.Focus();
                    return;
                }

                // Call stored procedure to save examination result
                DataTable dtResult = PhieuKhamBLL.NhapKetQuaKham(selectedMaLich, txtTrieuChung.Text.Trim(), txtChanDoan.Text.Trim(), txtGhiChu.Text.Trim());

                if (dtResult.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                    string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                    if (ketQua == 1)
                    {
                        MessageBox.Show(thongBao, "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh Tab 1
                        LoadLichKhamHomNay();

                        // Stay on current tab (Tab 2) to allow doctor to print the slip
                        // tabControl.SelectedIndex = 0;  // Removed to keep doctor on examination tab

                        // Clear selection
                        ClearSelection();
                    }
                    else
                    {
                        MessageBox.Show(thongBao, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu kết quả khám:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTieuSu_Click(object sender, EventArgs e)
        {
            try
            {
                // Call stored procedure to get patient medical history
                DataTable dtHistory = PhieuKhamBLL.GetLichSuKhamChoBacSi(selectedMaBN, selectedMaDot);

                if (dtHistory.Rows.Count == 0)
                {
                    MessageBox.Show("Bệnh nhân chưa có tiểu sử khám bệnh.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Show history in a dialog
                ShowMedicalHistoryDialog(dtHistory);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem tiểu sử bệnh án:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowMedicalHistoryDialog(DataTable dtHistory)
        {
            Form dlgHistory = new Form
            {
                Text = "Tiểu Sử Bệnh Án",
                Size = new Size(900, 600),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = dtHistory,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dlgHistory.Controls.Add(dgv);
            dlgHistory.ShowDialog();
        }

        private void btnChuyenPhong_Click(object sender, EventArgs e)
        {
            try
            {
                // Get list of available specialist doctors
                DataTable dtBacSi = LichKhamBLL.GetBacSiKhaDung(DateTime.Today, "ChuyenKhoa");

                if (dtBacSi.Rows.Count == 0)
                {
                    MessageBox.Show("Không có bác sĩ chuyên khoa khả dụng.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Show dialog to select receiving doctor and date
                var transferInfo = ShowTransferRoomDialog(dtBacSi);
                if (transferInfo == null)
                    return;

                // Confirm
                DialogResult confirm = MessageBox.Show(
                    $"Xác nhận chuyển bệnh nhân sang bác sĩ {transferInfo.MaBS} vào ngày {transferInfo.NgayKham:dd/MM/yyyy}?\n" +
                    $"Lý do: {transferInfo.LyDo}",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                // Call stored procedure with new parameters
                DataTable dtResult = LichKhamBLL.ChuyenPhong(selectedMaLich, transferInfo.MaBS, transferInfo.NgayKham, transferInfo.LyDo);

                if (dtResult.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                    string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                    if (ketQua == 1)
                    {
                        int maLichMoi = Convert.ToInt32(dtResult.Rows[0]["MaLichMoi"]);
                        
                        // Automatically print transfer slip (Requirement 17.6, 20.3)
                        try
                        {
                            PrintHelper.PrintPhieuChuyenPhong(maLichMoi);
                            
                            MessageBox.Show(thongBao + "\n\nĐã mở cửa sổ in phiếu chuyển phòng.", 
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception exPrint)
                        {
                            MessageBox.Show(thongBao + "\n\nLỗi khi in phiếu: " + exPrint.Message, 
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        // Refresh and go back to Tab 1
                        LoadLichKhamHomNay();
                        tabControl.SelectedIndex = 0;
                        ClearSelection();
                    }
                    else
                    {
                        MessageBox.Show(thongBao, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chuyển phòng:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Transfer room information class
        private class TransferInfo
        {
            public string MaBS { get; set; }
            public DateTime NgayKham { get; set; }
            public string LyDo { get; set; }
        }

        private TransferInfo ShowTransferRoomDialog(DataTable dtBacSi)
        {
            Form dlg = new Form
            {
                Text = "Chuyển Phòng Khám",
                Size = new Size(700, 550),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            // Doctor selection
            Label lblBacSi = new Label
            {
                Text = "Chọn bác sĩ nhận:",
                Location = new Point(10, 10),
                Size = new Size(150, 20)
            };

            DataGridView dgv = new DataGridView
            {
                Location = new Point(10, 35),
                Size = new Size(660, 250),
                DataSource = dtBacSi,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Date selection
            Label lblNgayKham = new Label
            {
                Text = "Ngày khám:",
                Location = new Point(10, 300),
                Size = new Size(100, 20)
            };

            DateTimePicker dtpNgayKham = new DateTimePicker
            {
                Location = new Point(120, 298),
                Size = new Size(200, 25),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today, // Cannot select past dates
                Value = DateTime.Today
            };

            // Reason input
            Label lblLyDo = new Label
            {
                Text = "Lý do chuyển phòng (*bắt buộc):",
                Location = new Point(10, 335),
                Size = new Size(200, 20)
            };

            TextBox txtLyDo = new TextBox
            {
                Location = new Point(10, 360),
                Size = new Size(660, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
                // PlaceholderText = "Nhập lý do chuyển phòng..." // Not available in .NET Framework 4.8
            };

            Button btnOK = new Button
            {
                Text = "Chuyển phòng",
                Location = new Point(500, 460),
                Size = new Size(100, 35),
                DialogResult = DialogResult.OK
            };

            Button btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(610, 460),
                Size = new Size(60, 35),
                DialogResult = DialogResult.Cancel
            };

            dlg.Controls.AddRange(new Control[] { 
                lblBacSi, dgv, 
                lblNgayKham, dtpNgayKham, 
                lblLyDo, txtLyDo, 
                btnOK, btnCancel 
            });
            
            dlg.AcceptButton = btnOK;
            dlg.CancelButton = btnCancel;

            // Validation on OK click
            btnOK.Click += (s, e) => {
                if (dgv.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn bác sĩ nhận.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dlg.DialogResult = DialogResult.None;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtLyDo.Text))
                {
                    MessageBox.Show("Vui lòng nhập lý do chuyển phòng.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtLyDo.Focus();
                    dlg.DialogResult = DialogResult.None;
                    return;
                }
            };

            if (dlg.ShowDialog() == DialogResult.OK && dgv.SelectedRows.Count > 0)
            {
                return new TransferInfo
                {
                    MaBS = dgv.SelectedRows[0].Cells["MaBS"].Value.ToString(),
                    NgayKham = dtpNgayKham.Value.Date,
                    LyDo = txtLyDo.Text.Trim()
                };
            }

            return null;
        }

        private void btnHuyDot_Click(object sender, EventArgs e)
        {
            try
            {
                // Ask for reason (required)
                string lyDo = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nhập lý do hủy đợt khám (bắt buộc):",
                    "Lý Do Hủy Đợt Khám",
                    "",
                    -1, -1);

                if (string.IsNullOrWhiteSpace(lyDo))
                {
                    MessageBox.Show("Vui lòng nhập lý do hủy đợt khám.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirm
                DialogResult confirm = MessageBox.Show(
                    $"Xác nhận hủy toàn bộ đợt khám {selectedMaDot}?\n" +
                    "Tất cả lịch khám trong đợt sẽ bị hủy.",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                // Call stored procedure
                DataTable dtResult = LichKhamBLL.HuyDotKham(selectedMaDot, lyDo);

                if (dtResult.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                    string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                    if (ketQua == 1)
                    {
                        MessageBox.Show(thongBao, "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh and go back to Tab 1
                        LoadLichKhamHomNay();
                        tabControl.SelectedIndex = 0;
                        ClearSelection();
                    }
                    else
                    {
                        MessageBox.Show(thongBao, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hủy đợt khám:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearSelection()
        {
            selectedMaLich = -1;
            selectedMaPK = -1;
            selectedMaBN = -1;
            selectedMaDot = "";
            selectedPatientData = null;

            // Clear and disable Tab 2 controls
            lblTenBN_Value.Text = "-";
            lblNgaySinh_Value.Text = "-";
            lblGioiTinh_Value.Text = "-";
            lblSoDT_Value.Text = "-";
            lblMaDot_Value.Text = "-";
            lblLoaiDot_Value.Text = "-";

            txtTrieuChung.Text = "";
            txtChanDoan.Text = "";
            txtGhiChu.Text = "";

            txtTrieuChung.Enabled = false;
            txtChanDoan.Enabled = false;
            txtGhiChu.Enabled = false;
            btnLuu.Enabled = false;
            btnInPhieuCK.Enabled = false;
            btnKeDon.Enabled = false;
            btnTieuSu.Enabled = false;
            btnChuyenPhong.Enabled = false;
            btnHuyDot.Enabled = false;
        }

        private void btnInPhieuCK_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMaPK <= 0)
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân trước khi in phiếu.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if examination result has been saved
                if (string.IsNullOrWhiteSpace(txtChanDoan.Text))
                {
                    MessageBox.Show("Vui lòng lưu kết quả khám trước khi in phiếu.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Print examination result slip (Requirement 6.5, 20.4)
                PrintHelper.PrintPhieuKetQuaCK(selectedMaLich);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in phiếu kết quả khám:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKeDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMaPK <= 0)
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân trước khi kê đơn.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if examination result has been saved
                string trangThai = selectedPatientData["TrangThai"].ToString();
                if (trangThai != "Đã khám")
                {
                    MessageBox.Show("Vui lòng lưu kết quả khám trước khi kê đơn thuốc.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Open prescription form (Requirement 6.6, 19.4)
                var frmDon = new frmDonThuoc(selectedMaPK);
                frmDon.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form kê đơn:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Tab 2B - Fill Patient Info
        
        // NOTE: InitializeTab2B(), InitializeTab3(), ShowAppropriateTab2Panel(),
        // LoadChuyenKhoaList(), and LoadTheoDoiCK() are implemented in partial class files:
        // - frmPhieuKham_Tab2B.cs
        // - frmPhieuKham_Tab2B_Logic.cs
        // - frmPhieuKham_Tab3.cs
        
        private void FillPatientInfoTab2B()
        {
            if (selectedPatientData == null) return;

            try
            {
                // Fill diagnosis section with existing data if any
                if (selectedPatientData["TrieuChung"] != DBNull.Value)
                    txtTrieuChungCD.Text = selectedPatientData["TrieuChung"].ToString();
                else
                    txtTrieuChungCD.Text = "";

                if (selectedPatientData["GhiChu"] != DBNull.Value)
                    txtGhiChuCD.Text = selectedPatientData["GhiChu"].ToString();
                else
                    txtGhiChuCD.Text = "";

                // Enable diagnosis section
                pnlTab2B_ChuanDoan.Enabled = true;
                
                // Check if diagnosis already saved
                if (!string.IsNullOrWhiteSpace(txtTrieuChungCD.Text))
                {
                    // Enable assignment section
                    pnlTab2B_ChiDinh.Enabled = true;
                    
                    // Load specialty list
                    if (cbChuyenKhoa.Items.Count == 0)
                    {
                        LoadChuyenKhoaList();
                    }
                }
                else
                {
                    pnlTab2B_ChiDinh.Enabled = false;
                }
                
                // Load tracking table
                LoadTheoDoiCK();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị thông tin bệnh nhân:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        #endregion
    }
}
