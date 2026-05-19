using System;

using System.Collections.Generic;

using System.Data;

using System.Drawing;

using System.Linq;

using System.Windows.Forms;

using PhongKhamYTe.BLL;

using PhongKhamYTe.Helpers;



namespace PhongKhamYTe.Forms

{

    public partial class frmDatLichKham : Form

    {

        // Private fields

        private int? _currentMaBN = null;

        private string _currentMaDot = null;

        private DataTable _dtBacSi = null;

        private DataTable _dtBacSiFiltered = null;

        private const string PLACEHOLDER_TEXT = "Tìm kiếm CCCD hoặc SĐT...";

        private bool _isPlaceholderShown = false;



        /// <summary>

        /// Default constructor - for new appointment booking

        /// </summary>

        public frmDatLichKham()

        {

            InitializeComponent();

            InitializeForm();

        }



        /// <summary>

        /// Constructor with patient data - for editing existing appointment

        /// Called when user clicks on a patient row in frmTrangChu

        /// </summary>

        /// <param name="maBN">Patient ID</param>

        /// <param name="maDot">Appointment episode code</param>

        /// <param name="maLich">Appointment ID</param>

        public frmDatLichKham(int maBN, string maDot, int maLich)

        {

            InitializeComponent();

            InitializeForm();

            

            // Load patient data from appointment

            LoadPatientFromAppointment(maBN, maDot, maLich);

        }



        private void InitializeForm()

        {

            // Create search textbox with responsive sizing

            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            txtTimKiem.BackColor = ColorTranslator.FromHtml("#F0F2F5");

            txtTimKiem.BorderStyle = BorderStyle.None;

            txtTimKiem.Font = new Font("Segoe UI", 11F);

            txtTimKiem.ForeColor = ColorTranslator.FromHtml("#050505");

            txtTimKiem.Padding = new Padding(12, 8, 40, 8);

            txtTimKiem.Height = 40;

            

            // Set form properties for responsive layout

            this.Text = "Đặt Lịch Khám (v2)";

            this.BackColor = ColorTranslator.FromHtml("#F0F2F5"); // Design spec: Background Surface

            this.StartPosition = FormStartPosition.CenterScreen;

            this.WindowState = FormWindowState.Maximized;

            this.MinimumSize = new Size(1200, 700);

            

            // Configure responsive layout

            ConfigureResponsiveLayout();

            

            // Wire up all events

            WireUpEvents();

            

            // Setup DataGridView

            SetupDoctorGrid();

            

            // Initialize default values

            dtpNgayKham.Value = DateTime.Today;

            dtpNgayKham.MinDate = DateTime.Today;

            

            // Set placeholder for search box

            ShowPlaceholder();

            

            // Hide panels initially

            pnlBenhNhanCard.Visible = false;

            pnlCanhBaoDotCu.Visible = false;

            pnlChonQuyTrinh.Enabled = false;

            pnlNgayKham.Enabled = false;

            pnlDanhSachBacSi.Enabled = false;

            btnLuuLichKham.Enabled = false;

        }



        /// <summary>

        /// Handle form shown event to fix layout after form is fully rendered

        /// </summary>

        private void frmDatLichKham_Shown(object sender, EventArgs e)

        {

            // Force layout recalculation

            this.PerformLayout();

            

            // Get SplitContainer

            SplitContainer splitContainer = this.Controls.Find("splitContainer", true).FirstOrDefault() as SplitContainer;

            

            if (splitContainer != null)

            {

                // Calculate optimal splitter distance (40% of available width)

                int availableWidth = splitContainer.Width - splitContainer.SplitterWidth;

                int optimalDistance = (int)(availableWidth * 0.4);

                

                // Ensure within min/max bounds

                optimalDistance = Math.Max(splitContainer.Panel1MinSize, optimalDistance);

                optimalDistance = Math.Min(availableWidth - splitContainer.Panel2MinSize, optimalDistance);

                

                // Set splitter distance

                splitContainer.SplitterDistance = optimalDistance;

                

                // Force layout recalculation

                splitContainer.PerformLayout();

            }

        }



        /// <summary>

        /// Configure responsive layout for form panels

        /// Ensures proper resizing and scrolling behavior

        /// </summary>

        private void ConfigureResponsiveLayout()

        {

            // SplitContainer is already configured in Designer

            // Just ensure proper behavior

            SplitContainer splitContainer = this.Controls.Find("splitContainer", true).FirstOrDefault() as SplitContainer;

            if (splitContainer != null)

            {

                // Set default splitter distance to 40% of total width

                splitContainer.SplitterDistance = (int)(this.ClientSize.Width * 0.4);

            }

            

            // Left panel: Patient info and workflow steps

            Panel pnlLeft = this.Controls.Find("pnlLeft", true).FirstOrDefault() as Panel;

            if (pnlLeft != null)

            {

                pnlLeft.AutoScroll = true;

            }

            

            // Right panel: Doctor list

            Panel pnlRight = this.Controls.Find("pnlRight", true).FirstOrDefault() as Panel;

            if (pnlRight != null)

            {

                pnlRight.AutoScroll = false; // DataGridView handles its own scrolling

            }

            

            // Action bar: Always visible at bottom

            Panel pnlActionBar = this.Controls.Find("pnlActionBar", true).FirstOrDefault() as Panel;

            if (pnlActionBar != null)

            {

                pnlActionBar.Height = 70;

            }

        }



        private void WireUpEvents()

        {

            // Form events

            this.Shown += frmDatLichKham_Shown;

            

            // Step 1 events - Tìm bệnh nhân

            txtTimKiem.KeyDown += TxtTimKiem_KeyDown;

            txtTimKiem.Paint += TxtTimKiem_Paint;

            txtTimKiem.GotFocus += TxtTimKiem_GotFocus;

            txtTimKiem.LostFocus += TxtTimKiem_LostFocus;

            btnSuaBN.Click += BtnSuaBN_Click;

            btnThemBNMoi.Click += BtnThemBNMoi_Click;

            btnThemVaoDotCu.Click += BtnThemVaoDotCu_Click;

            btnTaoDotMoi.Click += BtnTaoDotMoi_Click;

            

            // Step 2 events - Chọn quy trình

            rdoQT1.CheckedChanged += RdoQuyTrinh_CheckedChanged;

            rdoQT2.CheckedChanged += RdoQuyTrinh_CheckedChanged;

            

            // Step 3 events - Ngày khám

            dtpNgayKham.ValueChanged += DtpNgayKham_ValueChanged;

            

            // Step 4 events - Danh sách bác sĩ

            txtFilterTen.TextChanged += FilterDoctor_Changed;

            cbFilterChuyenKhoa.SelectedIndexChanged += FilterDoctor_Changed;

            cbFilterTrangThai.SelectedIndexChanged += FilterDoctor_Changed;

            dgvBacSi.CellContentClick += DgvBacSi_CellContentClick;

            dgvBacSi.CellFormatting += DgvBacSi_CellFormatting;

            dgvBacSi.SelectionChanged += DgvBacSi_SelectionChanged;

            

            // Action bar events

            btnLamMoi.Click += BtnLamMoi_Click;

            btnInPhieuHen.Click += BtnInPhieuHen_Click;

            btnLuuLichKham.Click += BtnLuuLichKham_Click;

        }



        private void SetupDoctorGrid()

        {

            dgvBacSi.AutoGenerateColumns = false;

            dgvBacSi.AllowUserToAddRows = false;

            dgvBacSi.AllowUserToDeleteRows = false;

            dgvBacSi.ReadOnly = false;

            dgvBacSi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvBacSi.MultiSelect = false;

            dgvBacSi.RowHeadersVisible = false;

            dgvBacSi.BackgroundColor = Color.White;

            dgvBacSi.BorderStyle = BorderStyle.None;

            dgvBacSi.RowTemplate.Height = 44; // Design spec: 44px for spacious layout

            dgvBacSi.ColumnHeadersHeight = 40;

            dgvBacSi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            

            // Set font - Design spec: Segoe UI

            dgvBacSi.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            dgvBacSi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            

            // Design spec colors

            dgvBacSi.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F0F2F5"); // Background Surface

            dgvBacSi.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#65676B"); // Text Secondary

            

            // Selection colors - Design spec: Hover Blue

            dgvBacSi.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#E7F3FF");

            dgvBacSi.DefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#050505");

            

            // Alternating rows - Design spec

            dgvBacSi.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F7F8FA");

            

            // Clear existing columns

            dgvBacSi.Columns.Clear();

            

            // Add checkbox column (will be visible only for QT2)

            var colCheck = new DataGridViewCheckBoxColumn

            {

                Name = "colCheck",

                HeaderText = "",

                Width = 40,

                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,

                ReadOnly = false,

                Visible = false

            };

            dgvBacSi.Columns.Add(colCheck);

            

            // Add data columns with FillWeight for responsive sizing

            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn

            {

                Name = "colMaBS",

                HeaderText = "Mã BS",

                DataPropertyName = "MaBS",

                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,

                FillWeight = 10,

                ReadOnly = true

            });

            

            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn

            {

                Name = "colTenBS",

                HeaderText = "Tên Bác Sĩ",

                DataPropertyName = "TenBS",

                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,

                FillWeight = 25,

                ReadOnly = true

            });

            

            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn

            {

                Name = "colChuyenKhoa",

                HeaderText = "Chuyên Khoa",

                DataPropertyName = "TenCK",

                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,

                FillWeight = 20,

                ReadOnly = true

            });

            

            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn

            {

                Name = "colPhong",

                HeaderText = "Phòng",

                DataPropertyName = "SoPhong",

                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,

                FillWeight = 10,

                ReadOnly = true

            });

            

            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn

            {

                Name = "colTrangThai",

                HeaderText = "Trạng Thái",

                DataPropertyName = "TrangThai",

                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,

                FillWeight = 20,

                ReadOnly = true

            });

            

            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn

            {

                Name = "colSoLich",

                HeaderText = "Số Lịch",

                DataPropertyName = "SoLich",

                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,

                FillWeight = 15,

                ReadOnly = true

            });

        }



        #region Load Patient From Appointment



        /// <summary>

        /// Load patient data from existing appointment

        /// Called when navigating from frmTrangChu

        /// </summary>

        private void LoadPatientFromAppointment(int maBN, string maDot, int maLich)

        {

            try

            {

                // Get patient information

                DataTable dtPatient = BenhNhanBLL.GetById(maBN);

                

                if (dtPatient == null || dtPatient.Rows.Count == 0)

                {

                    MessageBox.Show("Không tìm thấy thông tin bệnh nhân.", "Lỗi",

                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;

                }

                

                // Display patient card

                DisplayPatientCard(dtPatient.Rows[0]);

                

                // Set current dot

                _currentMaDot = maDot;

                

                // Get appointment details to determine QT

                DataTable dtAppointment = LichKhamBLL.GetLichKhamById(maLich);

                

                if (dtAppointment != null && dtAppointment.Rows.Count > 0)

                {

                    DataRow rowAppt = dtAppointment.Rows[0];

                    

                    // Get LoaiLich to determine QT

                    string loaiLich = rowAppt["LoaiLich"]?.ToString();

                    DateTime ngayKham = Convert.ToDateTime(rowAppt["NgayKham"]);

                    

                    // Set QT based on LoaiLich

                    if (loaiLich == "KhamChuanDoan")

                    {

                        rdoQT1.Checked = true;

                    }

                    else if (loaiLich == "KhamChuyenKhoa")

                    {

                        rdoQT2.Checked = true;

                    }

                    

                    // Set date

                    dtpNgayKham.Value = ngayKham;

                    

                    // Show info message

                    MessageBox.Show(

                        $"Đã tải thông tin bệnh nhân: {lblBNTen.Text}\n" +

                        $"Mã đợt: {maDot}\n" +

                        $"Ngày khám: {ngayKham:dd/MM/yyyy}\n\n" +

                        "Bạn có thể thêm lịch khám mới cho bệnh nhân này.",

                        "Thông tin lịch khám",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Information);

                    

                    // Enable panels

                    pnlChonQuyTrinh.Enabled = true;

                    pnlNgayKham.Enabled = true;

                    pnlDanhSachBacSi.Enabled = true;

                    

                    // Load doctors

                    LoadDoctors();

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi tải thông tin lịch khám:\n{ex.Message}", "Lỗi",

                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        #endregion



        #region Step 1 - Tìm/Thêm Bệnh Nhân



        private void TxtTimKiem_KeyDown(object sender, KeyEventArgs e)

        {

            if (e.KeyCode == Keys.Return)

            {

                e.SuppressKeyPress = true;

                BtnTim_Click(sender, e);

            }

        }



        private void ShowPlaceholder()

        {

            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))

            {

                txtTimKiem.Text = PLACEHOLDER_TEXT;

                txtTimKiem.ForeColor = Color.FromArgb(188, 192, 196);

                _isPlaceholderShown = true;

            }

        }



        private void TxtTimKiem_GotFocus(object sender, EventArgs e)

        {

            if (_isPlaceholderShown && txtTimKiem.Text == PLACEHOLDER_TEXT)

            {

                txtTimKiem.Text = "";

                txtTimKiem.ForeColor = Color.FromArgb(5, 5, 5);

                _isPlaceholderShown = false;

            }

        }



        private void TxtTimKiem_LostFocus(object sender, EventArgs e)

        {

            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))

            {

                ShowPlaceholder();

            }

        }



        private void TxtTimKiem_Paint(object sender, PaintEventArgs e)

        {

            // Draw search icon 🔍 on the right side

            string icon = "🔍";

            Font iconFont = new Font("Segoe UI", 14F);

            SizeF iconSize = e.Graphics.MeasureString(icon, iconFont);

            float iconX = txtTimKiem.Width - iconSize.Width - 12;

            float iconY = (txtTimKiem.Height - iconSize.Height) / 2;

            

            e.Graphics.DrawString(icon, iconFont, new SolidBrush(Color.FromArgb(101, 103, 107)), iconX, iconY);

        }



        private void BtnTim_Click(object sender, EventArgs e)

        {

            string timKiem = txtTimKiem.Text.Trim();

            

            if (string.IsNullOrEmpty(timKiem))

            {

                MessageBox.Show("Vui lòng nhập CCCD hoặc số điện thoại để tìm kiếm.", 

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtTimKiem.Focus();

                return;

            }

            

            try

            {

                // Call sp_TimBenhNhan

                DataTable dt = BenhNhanBLL.TimBenhNhan(timKiem);

                

                if (dt != null && dt.Rows.Count > 0)

                {

                    // Patient found - display card

                    DisplayPatientCard(dt.Rows[0]);

                    

                    // Check for open appointment

                    CheckForOpenAppointment();

                }

                else

                {

                    // Patient not found

                    pnlBenhNhanCard.Visible = false;

                    pnlCanhBaoDotCu.Visible = false;

                    

                    MessageBox.Show("Không tìm thấy bệnh nhân. Vui lòng nhấn 'Thêm BN' để thêm mới.", 

                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi tìm kiếm bệnh nhân: {ex.Message}", 

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void DisplayPatientCard(DataRow row)

        {

            _currentMaBN = Convert.ToInt32(row["MaBN"]);

            

            lblBNTen.Text = row["TenBN"].ToString();

            lblBNNgaySinh.Text = "NS: " + Convert.ToDateTime(row["NgaySinh"]).ToString("dd/MM/yyyy");

            lblBNGioiTinh.Text = "GT: " + row["GioiTinh"].ToString();

            lblBNSDT.Text = "SĐT: " + row["SoDienThoai"].ToString();

            lblBNCCCD.Text = "CCCD: " + row["CCCD"].ToString();

            lblBNDiaChi.Text = "Địa chỉ: " + row["DiaChi"].ToString();

            

            pnlBenhNhanCard.Visible = true;

            

            // Enable next steps

            pnlChonQuyTrinh.Enabled = true;

        }



        private void CheckForOpenAppointment()

        {

            if (!_currentMaBN.HasValue) return;

            

            try

            {

                // Call sp_KiemTraDotDangMo

                DataTable dt = LichKhamBLL.KiemTraDotDangMo(_currentMaBN.Value);

                

                if (dt != null && dt.Rows.Count > 0)

                {

                    // CÓ đợt đang mở - hiển thị cảnh báo

                    DataRow row = dt.Rows[0];

                    _currentMaDot = row["MaDot"].ToString();

                    string ngayTao = Convert.ToDateTime(row["NgayTao"]).ToString("dd/MM/yyyy HH:mm");

                    string loaiDot = row["LoaiDot"].ToString();

                    

                    lblCanhBao.Text = $"⚠ Bệnh nhân đang có đợt khám {_currentMaDot} ({loaiDot}) chưa hoàn tất (tạo lúc {ngayTao})";

                    pnlCanhBaoDotCu.Visible = true;

                    

                    // Disable chọn quy trình khi có đợt cũ

                    pnlChonQuyTrinh.Enabled = false;

                }

                else

                {

                    // KHÔNG có đợt đang mở

                    _currentMaDot = null;

                    pnlCanhBaoDotCu.Visible = false;

                    

                    // Enable chọn quy trình

                    pnlChonQuyTrinh.Enabled = true;

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi kiểm tra đợt khám: {ex.Message}", 

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void BtnSuaBN_Click(object sender, EventArgs e)

        {

            if (!_currentMaBN.HasValue) return;

            

            try

            {

                // Get current patient data

                DataTable dt = BenhNhanBLL.TimBenhNhan(lblBNCCCD.Text.Replace("CCCD: ", ""));

                

                if (dt != null && dt.Rows.Count > 0)

                {

                    DataRow row = dt.Rows[0];

                    

                    // Open edit dialog

                    using (var dlg = new Dialogs.dlgBenhNhan(

                        _currentMaBN.Value,

                        row["TenBN"].ToString(),

                        row["CCCD"].ToString(),

                        Convert.ToDateTime(row["NgaySinh"]),

                        row["GioiTinh"].ToString(),

                        row["SoDienThoai"].ToString(),

                        row["DiaChi"].ToString()))

                    {

                        if (dlg.ShowDialog() == DialogResult.OK)

                        {

                            // Refresh patient card

                            txtTimKiem.Text = row["CCCD"].ToString();

                            BtnTim_Click(sender, e);

                        }

                    }

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi sửa thông tin bệnh nhân: {ex.Message}", 

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void BtnThemBNMoi_Click(object sender, EventArgs e)

        {

            try

            {

                // Open add new patient dialog

                using (var dlg = new Dialogs.dlgBenhNhan())

                {

                    if (dlg.ShowDialog() == DialogResult.OK)

                    {

                        // Get the newly added patient's CCCD and search

                        if (dlg.Tag != null && dlg.Tag is string cccd)

                        {

                            txtTimKiem.Text = cccd;

                            BtnTim_Click(sender, e);

                        }

                    }

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi thêm bệnh nhân mới: {ex.Message}", 

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void BtnThemVaoDotCu_Click(object sender, EventArgs e)

        {

            if (string.IsNullOrEmpty(_currentMaDot))

            {

                MessageBox.Show("Không tìm thấy thông tin đợt khám cũ.", 

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;

            }

            

            try

            {

                // Get existing dot info from sp_KiemTraDotDangMo result

                DataTable dtDot = LichKhamBLL.KiemTraDotDangMo(_currentMaBN.Value);

                

                if (dtDot != null && dtDot.Rows.Count > 0)

                {

                    string loaiDot = dtDot.Rows[0]["LoaiDot"].ToString();

                    

                    // Set QT based on existing dot

                    if (loaiDot == "QT1")

                    {

                        rdoQT1.Checked = true;

                    }

                    else

                    {

                        rdoQT2.Checked = true;

                    }

                    

                    // Enable next steps

                    pnlChonQuyTrinh.Enabled = true;

                    pnlNgayKham.Enabled = true;

                    pnlDanhSachBacSi.Enabled = true;

                    

                    // Hide warning

                    pnlCanhBaoDotCu.Visible = false;

                    

                    MessageBox.Show("Đã chọn đợt khám cũ. Vui lòng chọn bác sĩ và ngày khám.", 

                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi thêm vào đợt cũ: {ex.Message}", 

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void BtnTaoDotMoi_Click(object sender, EventArgs e)

        {

            // Reset current dot

            _currentMaDot = null;

            

            // Hide warning

            pnlCanhBaoDotCu.Visible = false;

            

            // Enable chọn quy trình

            pnlChonQuyTrinh.Enabled = true;

            

            // Reset QT selection

            rdoQT1.Checked = false;

            rdoQT2.Checked = false;

            

            MessageBox.Show("Đã chọn tạo đợt mới. Vui lòng chọn quy trình khám.", 

                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }



        #endregion

        #region Step 2 - Chọn Quy Trình



        private void RdoQuyTrinh_CheckedChanged(object sender, EventArgs e)

        {

            RadioButton rdo = sender as RadioButton;

            if (rdo == null || !rdo.Checked) return;

            

            // Update visual state of cards

            UpdateQuyTrinhCardStyle();

            

            // Check if doctors are already selected

            if (_dtBacSi != null && GetSelectedDoctors().Count > 0)

            {

                var result = MessageBox.Show(

                    "Thay đổi quy trình sẽ xóa danh sách bác sĩ đã chọn. Bạn có muốn tiếp tục?",

                    "Xác nhận",

                    MessageBoxButtons.YesNo,

                    MessageBoxIcon.Question);

                

                if (result == DialogResult.No)

                {

                    // Revert to previous selection

                    if (rdo == rdoQT1)

                        rdoQT2.Checked = true;

                    else

                        rdoQT1.Checked = true;

                    return;

                }

            }

            

            // Configure DataGridView based on QT

            if (rdoQT1.Checked)

            {

                // QT1: Single selection, hide checkbox

                dgvBacSi.MultiSelect = false;

                dgvBacSi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgvBacSi.Columns["colCheck"].Visible = false;

            }

            else

            {

                // QT2: Multi selection, show checkbox

                dgvBacSi.MultiSelect = true;

                dgvBacSi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgvBacSi.Columns["colCheck"].Visible = true;

            }

            

            // Enable next steps

            pnlNgayKham.Enabled = true;

            pnlDanhSachBacSi.Enabled = true;

            

            // Load doctors if date is selected

            if (dtpNgayKham.Value.Date >= DateTime.Today)

            {

                LoadDoctors();

            }

        }



        private void UpdateQuyTrinhCardStyle()

        {

            // QT1 Card styling

            if (rdoQT1.Checked)

            {

                pnlQT1Card.BackColor = ColorTranslator.FromHtml("#E7F3FF");

                pnlQT1Card.BorderStyle = BorderStyle.FixedSingle;

                lblQT1Title.ForeColor = ColorTranslator.FromHtml("#2D9CDB");

                lblQT1Desc.ForeColor = ColorTranslator.FromHtml("#2D9CDB");

            }

            else

            {

                pnlQT1Card.BackColor = Color.White;

                pnlQT1Card.BorderStyle = BorderStyle.FixedSingle;

                lblQT1Title.ForeColor = ColorTranslator.FromHtml("#050505");

                lblQT1Desc.ForeColor = ColorTranslator.FromHtml("#65676B");

            }

            

            // QT2 Card styling

            if (rdoQT2.Checked)

            {

                pnlQT2Card.BackColor = ColorTranslator.FromHtml("#E7F3FF");

                pnlQT2Card.BorderStyle = BorderStyle.FixedSingle;

                lblQT2Title.ForeColor = ColorTranslator.FromHtml("#2D9CDB");

                lblQT2Desc.ForeColor = ColorTranslator.FromHtml("#2D9CDB");

            }

            else

            {

                pnlQT2Card.BackColor = Color.White;

                pnlQT2Card.BorderStyle = BorderStyle.FixedSingle;

                lblQT2Title.ForeColor = ColorTranslator.FromHtml("#050505");

                lblQT2Desc.ForeColor = ColorTranslator.FromHtml("#65676B");

            }

        }



        #endregion



        #region Step 3 - Ngày Khám



        private void DtpNgayKham_ValueChanged(object sender, EventArgs e)

        {

            // Validate date

            if (dtpNgayKham.Value.Date < DateTime.Today)

            {

                MessageBox.Show("Ngày khám không được trong quá khứ.", 

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                dtpNgayKham.Value = DateTime.Today;

                return;

            }

            

            // Reload doctors if QT is selected

            if (rdoQT1.Checked || rdoQT2.Checked)

            {

                LoadDoctors();

            }

        }



        #endregion

        #region Step 4 - Danh Sách Bác Sĩ



        private void LoadDoctors()

        {

            try

            {

                DateTime ngayKham = dtpNgayKham.Value.Date;

                string loaiBacSi = rdoQT1.Checked ? "ChuanDoan" : "ChuyenKhoa";

                

                // Call sp_GetBacSiKhaDung

                _dtBacSi = LichKhamBLL.GetBacSiKhaDung(ngayKham, loaiBacSi);

                

                // Store original data for filtering

                if (_dtBacSi != null)

                {

                    _dtBacSiFiltered = _dtBacSi.Copy();

                }

                else

                {

                    _dtBacSiFiltered = new DataTable();

                }

                

                // Bind to DataGridView

                dgvBacSi.DataSource = _dtBacSiFiltered;

                

                // Load filter ComboBoxes

                LoadFilterComboBoxes();

                

                // Clear all checkboxes

                foreach (DataGridViewRow row in dgvBacSi.Rows)

                {

                    row.Cells["colCheck"].Value = false;

                }

                

                // Update selected count

                UpdateSelectedCount();

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi tải danh sách bác sĩ: {ex.Message}",

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void LoadFilterComboBoxes()

        {

            if (_dtBacSi == null) return;

            

            // Load ChuyenKhoa filter

            cbFilterChuyenKhoa.Items.Clear();

            cbFilterChuyenKhoa.Items.Add("-- Tất cả chuyên khoa --");

            var chuyenKhoas = _dtBacSi.AsEnumerable()

                .Select(r => r.Field<string>("TenCK"))

                .Where(s => !string.IsNullOrEmpty(s))

                .Distinct()

                .OrderBy(s => s);

            foreach (var ck in chuyenKhoas)

                cbFilterChuyenKhoa.Items.Add(ck);

            cbFilterChuyenKhoa.SelectedIndex = 0;

            

            // Load TrangThai filter

            cbFilterTrangThai.Items.Clear();

            cbFilterTrangThai.Items.Add("-- Tất cả trạng thái --");

            cbFilterTrangThai.Items.Add("Sẵn sàng");

            cbFilterTrangThai.Items.Add("Bận");

            cbFilterTrangThai.Items.Add("Nghỉ");

            cbFilterTrangThai.SelectedIndex = 0;

        }



        private void FilterDoctor_Changed(object sender, EventArgs e)

        {

            if (_dtBacSi == null) return;

            

            ApplyDoctorFilters();

        }



        private void ApplyDoctorFilters()

        {

            if (_dtBacSi == null) return;

            

            var filtered = _dtBacSi.AsEnumerable();

            

            // Filter by name

            string tenFilter = txtFilterTen.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(tenFilter))

            {

                filtered = filtered.Where(r => 

                    r.Field<string>("TenBS").ToLower().Contains(tenFilter));

            }

            

            // Filter by ChuyenKhoa

            if (cbFilterChuyenKhoa.SelectedIndex > 0)

            {

                string ckFilter = cbFilterChuyenKhoa.SelectedItem.ToString();

                filtered = filtered.Where(r => 

                    r.Field<string>("TenCK") == ckFilter);

            }

            

            // Filter by TrangThai

            if (cbFilterTrangThai.SelectedIndex > 0)

            {

                string ttFilter = cbFilterTrangThai.SelectedItem.ToString();

                filtered = filtered.Where(r => 

                    r.Field<string>("TrangThai") == ttFilter);

            }

            

            // Create filtered DataTable

            if (filtered.Any())

            {

                _dtBacSiFiltered = filtered.CopyToDataTable();

            }

            else

            {

                _dtBacSiFiltered = _dtBacSi.Clone();

            }

            

            dgvBacSi.DataSource = _dtBacSiFiltered;

            UpdateSelectedCount();

        }



        private void DgvBacSi_CellContentClick(object sender, DataGridViewCellEventArgs e)

        {

            if (e.RowIndex < 0) return;

            

            // Handle checkbox click for QT2

            if (e.ColumnIndex == dgvBacSi.Columns["colCheck"].Index && rdoQT2.Checked)

            {

                DataGridViewCheckBoxCell checkCell = 

                    dgvBacSi.Rows[e.RowIndex].Cells["colCheck"] as DataGridViewCheckBoxCell;

                

                if (checkCell != null)

                {

                    // Check if doctor is available

                    string trangThai = dgvBacSi.Rows[e.RowIndex].Cells["colTrangThai"].Value?.ToString();

                    

                    if (trangThai == "Nghỉ")

                    {

                        MessageBox.Show("Không thể chọn bác sĩ đang nghỉ.", 

                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return;

                    }

                    

                    bool currentValue = checkCell.Value != null && (bool)checkCell.Value;

                    checkCell.Value = !currentValue;

                    

                    UpdateSelectedCount();

                    UpdateSaveButtonState();

                }

            }

        }



        private void DgvBacSi_SelectionChanged(object sender, EventArgs e)

        {

            // For QT1, update selected count when selection changes

            if (rdoQT1.Checked)

            {

                UpdateSelectedCount();

                UpdateSaveButtonState();

            }

        }



        private void DgvBacSi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)

        {

            if (e.RowIndex < 0) return;

            

            // Get TrangThai value

            var trangThaiCell = dgvBacSi.Rows[e.RowIndex].Cells["colTrangThai"];

            if (trangThaiCell.Value == null) return;

            

            string trangThai = trangThaiCell.Value.ToString();

            

            // Apply color based on status

            switch (trangThai)

            {

                case "Sẵn sàng":

                    if (e.ColumnIndex == dgvBacSi.Columns["colTrangThai"].Index)

                    {

                        e.CellStyle.BackColor = ColorTranslator.FromHtml("#D4EDDA");

                        e.CellStyle.ForeColor = ColorTranslator.FromHtml("#155724");

                        e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                    }

                    dgvBacSi.Rows[e.RowIndex].ReadOnly = false;

                    break;

                    

                case "Bận":

                    if (e.ColumnIndex == dgvBacSi.Columns["colTrangThai"].Index)

                    {

                        e.CellStyle.BackColor = ColorTranslator.FromHtml("#FFF3CD");

                        e.CellStyle.ForeColor = ColorTranslator.FromHtml("#856404");

                        e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                    }

                    dgvBacSi.Rows[e.RowIndex].ReadOnly = false;

                    break;

                    

                case "Nghỉ":

                    if (e.ColumnIndex == dgvBacSi.Columns["colTrangThai"].Index)

                    {

                        e.CellStyle.BackColor = ColorTranslator.FromHtml("#F8D7DA");

                        e.CellStyle.ForeColor = ColorTranslator.FromHtml("#721C24");

                        e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                    }

                    dgvBacSi.Rows[e.RowIndex].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFE5E5");

                    dgvBacSi.Rows[e.RowIndex].ReadOnly = true;

                    // Disable checkbox for "Nghỉ" status

                    dgvBacSi.Rows[e.RowIndex].Cells["colCheck"].ReadOnly = true;

                    dgvBacSi.Rows[e.RowIndex].Cells["colCheck"].Value = false;

                    break;

            }

        }



        private void UpdateSelectedCount()

        {

            int count = GetSelectedDoctors().Count;

            lblSelectedCount.Text = $"Đã chọn: {count} bác sĩ";

        }



        private List<string> GetSelectedDoctors()

        {

            var selectedDoctors = new List<string>();

            

            if (rdoQT1.Checked)

            {

                // QT1: Get selected row

                if (dgvBacSi.SelectedRows.Count > 0)

                {

                    var row = dgvBacSi.SelectedRows[0];

                    string trangThai = row.Cells["colTrangThai"].Value?.ToString();

                    

                    if (trangThai != "Nghỉ")

                    {

                        selectedDoctors.Add(row.Cells["colMaBS"].Value.ToString());

                    }

                }

            }

            else if (rdoQT2.Checked)

            {

                // QT2: Get checked rows

                foreach (DataGridViewRow row in dgvBacSi.Rows)

                {

                    var checkCell = row.Cells["colCheck"];

                    bool isChecked = checkCell.Value != null && (bool)checkCell.Value;

                    

                    if (isChecked)

                    {

                        string trangThai = row.Cells["colTrangThai"].Value?.ToString();

                        if (trangThai != "Nghỉ")

                        {

                            selectedDoctors.Add(row.Cells["colMaBS"].Value.ToString());

                        }

                    }

                }

            }

            

            return selectedDoctors;

        }



        #endregion

        #region Action Bar - Lưu, In, Làm mới



        private void BtnLuuLichKham_Click(object sender, EventArgs e)

        {

            // Validate

            if (!ValidateAppointmentData())

                return;

            

            try

            {

                // Get selected doctors

                var selectedDoctors = GetSelectedDoctors();

                

                // Determine LoaiDot and LoaiLich

                string loaiDot = rdoQT1.Checked ? "QT1" : "QT2";

                string loaiLich = rdoQT1.Checked ? "KhamChuanDoan" : "KhamChuyenKhoa";

                

                // Create appointment transaction

                string maDot = CreateAppointmentTransaction(

                    _currentMaBN.Value,

                    loaiDot,

                    loaiLich,

                    selectedDoctors,

                    dtpNgayKham.Value.Date);

                

                if (!string.IsNullOrEmpty(maDot))

                {

                    _currentMaDot = maDot;

                    

                    // Show success message

                    MessageBox.Show(

                        $"Đặt lịch khám thành công!\n\nMã đợt: {maDot}\nBệnh nhân: {lblBNTen.Text}\nSố bác sĩ: {selectedDoctors.Count}\nNgày khám: {dtpNgayKham.Value.ToString("dd/MM/yyyy")}",

                        "Thành công",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Information);

                    

                    // Enable print button

                    btnInPhieuHen.Enabled = true;

                    

                    // Ask if want to create new appointment

                    var result = MessageBox.Show(

                        "Bạn có muốn đặt lịch khám mới không?",

                        "Xác nhận",

                        MessageBoxButtons.YesNo,

                        MessageBoxIcon.Question);

                    

                    if (result == DialogResult.Yes)

                    {

                        ResetForm();

                    }

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi tạo đợt khám: {ex.Message}",

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private bool ValidateAppointmentData()

        {

            // Check permission

            bool canCreateAppointment = SessionManager.IsLeTan || SessionManager.IsQuanLy;

            if (!canCreateAppointment)

            {

                MessageBox.Show("Chỉ có Lễ tân hoặc Quản lý mới được phép tạo lịch khám.",

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;

            }

            

            // Check patient selected

            if (!_currentMaBN.HasValue)

            {

                MessageBox.Show("Vui lòng chọn bệnh nhân trước.",

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtTimKiem.Focus();

                return false;

            }

            

            // Check QT selected

            if (!rdoQT1.Checked && !rdoQT2.Checked)

            {

                MessageBox.Show("Vui lòng chọn quy trình khám (QT1 hoặc QT2).",

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;

            }

            

            // Check doctors selected

            var selectedDoctors = GetSelectedDoctors();

            

            if (selectedDoctors.Count == 0)

            {

                MessageBox.Show("Vui lòng chọn ít nhất một bác sĩ.",

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;

            }

            

            // QT1: Must select exactly 1 doctor

            if (rdoQT1.Checked && selectedDoctors.Count != 1)

            {

                MessageBox.Show("Quy trình QT1 chỉ được chọn đúng 1 bác sĩ chuẩn đoán.",

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;

            }

            

            // Check date

            if (dtpNgayKham.Value.Date < DateTime.Today)

            {

                MessageBox.Show("Ngày khám không được trong quá khứ.",

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                dtpNgayKham.Focus();

                return false;

            }

            

            return true;

        }



        private string CreateAppointmentTransaction(

            int maBN, 

            string loaiDot, 

            string loaiLich, 

            List<string> selectedDoctors, 

            DateTime ngayKham)

        {

            string maDot = _currentMaDot; // Use existing dot if adding to old dot

            

            try

            {

                // Get current user

                if (string.IsNullOrEmpty(SessionManager.MaNhanVien))

                {

                    throw new Exception("Không tìm thấy thông tin người dùng. Vui lòng đăng nhập lại.");

                }

                

                string maLT = SessionManager.MaNhanVien;

                

                // Step 1: Create DotKham if not adding to existing dot

                if (string.IsNullOrEmpty(maDot))

                {

                    DataTable dtDot = LichKhamBLL.TaoDotKham(maBN, loaiDot, maLT);

                    

                    if (dtDot == null || dtDot.Rows.Count == 0)

                    {

                        throw new Exception("Không thể tạo đợt khám.");

                    }

                    

                    int ketQua = Convert.ToInt32(dtDot.Rows[0]["KetQua"]);

                    

                    if (ketQua != 1)

                    {

                        string thongBao = dtDot.Rows[0]["ThongBao"].ToString();

                        throw new Exception(thongBao);

                    }

                    

                    maDot = dtDot.Rows[0]["MaDot"].ToString();

                }

                

                // Step 2: Create LichKham for each selected doctor

                foreach (string maBS in selectedDoctors)

                {

                    DataTable dtLich = LichKhamBLL.TaoLichKhamTrongDot(maDot, maBS, ngayKham, loaiLich);

                    

                    if (dtLich == null || dtLich.Rows.Count == 0)

                    {

                        throw new Exception($"Không thể tạo lịch khám cho bác sĩ {maBS}.");

                    }

                    

                    int ketQuaLich = Convert.ToInt32(dtLich.Rows[0]["KetQua"]);

                    

                    if (ketQuaLich != 1)

                    {

                        string thongBaoLich = dtLich.Rows[0]["ThongBao"].ToString();

                        throw new Exception(thongBaoLich);

                    }

                }

                

                return maDot;

            }

            catch (Exception ex)

            {

                throw new Exception($"Lỗi trong quá trình tạo đợt khám: {ex.Message}");

            }

        }



        private void BtnInPhieuHen_Click(object sender, EventArgs e)

        {

            if (string.IsNullOrEmpty(_currentMaDot))

            {

                MessageBox.Show("Không có đợt khám để in phiếu hẹn.",

                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;

            }

            

            try

            {

                // Call PrintHelper to print

                PrintHelper.PrintPhieuHen(_currentMaDot);

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi in phiếu hẹn: {ex.Message}",

                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void BtnLamMoi_Click(object sender, EventArgs e)

        {

            var result = MessageBox.Show(

                "Bạn có chắc chắn muốn làm mới form? Tất cả dữ liệu chưa lưu sẽ bị mất.",

                "Xác nhận",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Question);

            

            if (result == DialogResult.Yes)

            {

                ResetForm();

            }

        }



        #endregion



        #region Helper Methods



        private void UpdateSaveButtonState()

        {

            // Enable save button if all conditions are met

            bool canSave = _currentMaBN.HasValue &&

                          (rdoQT1.Checked || rdoQT2.Checked) &&

                          GetSelectedDoctors().Count > 0 &&

                          dtpNgayKham.Value.Date >= DateTime.Today;

            

            btnLuuLichKham.Enabled = canSave;

        }



        private void ResetForm()

        {

            // Reset fields

            _currentMaBN = null;

            _currentMaDot = null;

            _dtBacSi = null;

            _dtBacSiFiltered = null;

            

            // Clear controls

            txtTimKiem.Clear();

            

            // Clear filters

            txtFilterTen.Clear();

            if (cbFilterChuyenKhoa.Items.Count > 0)

                cbFilterChuyenKhoa.SelectedIndex = 0;

            if (cbFilterTrangThai.Items.Count > 0)

                cbFilterTrangThai.SelectedIndex = 0;

            

            // Reset radio buttons

            rdoQT1.Checked = false;

            rdoQT2.Checked = false;

            

            // Reset date

            dtpNgayKham.Value = DateTime.Today;

            

            // Clear DataGridView

            dgvBacSi.DataSource = null;

            

            // Hide panels

            pnlBenhNhanCard.Visible = false;

            pnlCanhBaoDotCu.Visible = false;

            

            // Disable panels

            pnlChonQuyTrinh.Enabled = false;

            pnlNgayKham.Enabled = false;

            pnlDanhSachBacSi.Enabled = false;

            

            // Reset buttons

            btnLuuLichKham.Enabled = false;

            btnInPhieuHen.Enabled = false;

            

            // Update UI

            UpdateSelectedCount();

            UpdateQuyTrinhCardStyle();

            

            // Focus on search

            txtTimKiem.Focus();

        }



        #endregion



    }

}

