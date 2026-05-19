// =============================================
// Tab 3 Implementation - BS Chuẩn Đoán
// Tổng Hợp Kết Quả (Summary Tab)
// This is a partial class file for frmPhieuKham
// Requirements: 7.1, 7.2, 7.3, 7.8, 7.9
// =============================================

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Forms
{
    public partial class frmPhieuKham
    {
        #region Tab 3 - Private Fields

        private System.Windows.Forms.TabPage tabTongHop;
        private Panel pnlTab3;

        // Status label
        private Label lblTrangThaiTongHop;

        // CK results grid
        private DataGridView dgvKetQuaCK;

        // Conclusion inputs
        private Label lblKetLuan_Label;
        private TextBox txtKetLuan;
        private Label lblLoiDan_Label;
        private TextBox txtLoiDan;

        // Action buttons
        private Controls.RoundedButton btnLapPhieuTongHop;
        private Controls.RoundedButton btnKeDonTongHop;
        private Controls.RoundedButton btnInTongHop;

        // Track original data for change detection
        private string originalKetLuan = "";
        private string originalLoiDan = "";
        private bool isDataChanged = false;

        #endregion

        #region Tab 3 - Initialize UI

        /// <summary>
        /// Creates Tab 3 (Tổng Hợp) programmatically and adds it to tabControl.
        /// Only called for BS ChuanDoan.
        /// Requirements: 7.1, 7.2, 7.3, 7.9
        /// </summary>
        private void InitializeTab3()
        {
            // Create the TabPage
            tabTongHop = new System.Windows.Forms.TabPage
            {
                Text = "📊 Tổng Hợp",
                Name = "tabTongHop",
                BackColor = Color.FromArgb(240, 242, 245),
                Padding = new Padding(3)
            };

            // Add to tabControl
            tabControl.TabPages.Add(tabTongHop);

            // Main container panel
            pnlTab3 = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            tabTongHop.Controls.Add(pnlTab3);

            // Build sections
            InitializeTab3_StatusLabel();
            InitializeTab3_KetQuaCKGrid();
            InitializeTab3_ConclusionInputs();
            InitializeTab3_ActionButtons();

            // Note: Tab selection event is handled in main frmPhieuKham.cs
            // No need to wire separate event here to avoid conflicts
        }

        private void InitializeTab3_StatusLabel()
        {
            // Status panel at top
            Panel pnlStatus = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(1146, 50),
                BackColor = Color.FromArgb(249, 250, 251),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTrangThaiTongHop = new Label
            {
                Text = "⏳ Đang chờ kết quả chuyên khoa...",
                Location = new Point(15, 12),
                Size = new Size(1100, 25),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(245, 158, 11)
            };

            pnlStatus.Controls.Add(lblTrangThaiTongHop);
            pnlTab3.Controls.Add(pnlStatus);
        }

        private void InitializeTab3_KetQuaCKGrid()
        {
            // Section header
            Label lblKetQuaCK = new Label
            {
                Text = "KẾT QUẢ CHUYÊN KHOA",
                Location = new Point(20, 85),
                Size = new Size(400, 25),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 156, 219)
            };
            pnlTab3.Controls.Add(lblKetQuaCK);

            // DataGridView for CK results
            dgvKetQuaCK = new DataGridView
            {
                Location = new Point(20, 115),
                Size = new Size(1146, 200),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 44 }
            };

            // Style
            dgvKetQuaCK.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvKetQuaCK.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKetQuaCK.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvKetQuaCK.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvKetQuaCK.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvKetQuaCK.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvKetQuaCK.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvKetQuaCK.EnableHeadersVisualStyles = false;

            // Define columns
            ConfigureKetQuaCKColumns();

            pnlTab3.Controls.Add(dgvKetQuaCK);
        }

        private void ConfigureKetQuaCKColumns()
        {
            dgvKetQuaCK.Columns.Clear();

            dgvKetQuaCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenCK",
                HeaderText = "Chuyên khoa",
                DataPropertyName = "TenCK",
                FillWeight = 15
            });

            dgvKetQuaCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenBS",
                HeaderText = "Bác sĩ",
                DataPropertyName = "TenBS",
                FillWeight = 15
            });

            dgvKetQuaCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ChanDoan",
                HeaderText = "Chẩn đoán",
                DataPropertyName = "ChanDoan",
                FillWeight = 30
            });

            dgvKetQuaCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GhiChu",
                HeaderText = "Ghi chú",
                DataPropertyName = "GhiChu",
                FillWeight = 25
            });

            dgvKetQuaCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "TrangThai",
                FillWeight = 15
            });

            dgvKetQuaCK.CellFormatting += dgvKetQuaCK_CellFormatting;
        }

        private void InitializeTab3_ConclusionInputs()
        {
            // Kết luận cuối
            lblKetLuan_Label = new Label
            {
                Text = "Kết luận cuối:",
                Location = new Point(20, 330),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            pnlTab3.Controls.Add(lblKetLuan_Label);

            txtKetLuan = new TextBox
            {
                Location = new Point(20, 355),
                Size = new Size(1146, 100),
                Multiline = true,
                Font = new Font("Segoe UI", 10F),
                MaxLength = 1000,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White
            };
            txtKetLuan.TextChanged += TxtKetLuan_TextChanged;
            pnlTab3.Controls.Add(txtKetLuan);

            // Lời dặn
            lblLoiDan_Label = new Label
            {
                Text = "Lời dặn:",
                Location = new Point(20, 465),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            pnlTab3.Controls.Add(lblLoiDan_Label);

            txtLoiDan = new TextBox
            {
                Location = new Point(20, 490),
                Size = new Size(1146, 60),
                Multiline = true,
                Font = new Font("Segoe UI", 10F),
                MaxLength = 500,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White
            };
            txtLoiDan.TextChanged += TxtLoiDan_TextChanged;
            pnlTab3.Controls.Add(txtLoiDan);
        }

        private void InitializeTab3_ActionButtons()
        {
            // Button panel
            Panel pnlButtons3 = new Panel
            {
                Location = new Point(20, 565),
                Size = new Size(1146, 50),
                BackColor = Color.White
            };

            // Lập phiếu tổng hợp (disabled until all CK done)
            btnLapPhieuTongHop = new Controls.RoundedButton
            {
                Text = "📋 Lập phiếu tổng hợp",
                Location = new Point(0, 7),
                Size = new Size(220, 36),
                BackColor = Color.FromArgb(45, 156, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                BorderRadius = 6,
                Enabled = false  // Disabled until all CK done (Requirement 7.1)
            };
            btnLapPhieuTongHop.Click += btnLapPhieuTongHop_Click;
            pnlButtons3.Controls.Add(btnLapPhieuTongHop);

            // Kê đơn thuốc
            btnKeDonTongHop = new Controls.RoundedButton
            {
                Text = "💊 Kê đơn thuốc",
                Location = new Point(230, 7),
                Size = new Size(180, 36),
                BackColor = Color.FromArgb(5, 150, 105), // Emerald 600
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                BorderRadius = 6
            };
            btnKeDonTongHop.Click += btnKeDonTongHop_Click;
            pnlButtons3.Controls.Add(btnKeDonTongHop);

            // In phiếu tổng hợp
            btnInTongHop = new Controls.RoundedButton
            {
                Text = "🖨️ In phiếu tổng hợp",
                Location = new Point(420, 7),
                Size = new Size(200, 36),
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                BorderRadius = 6
            };
            btnInTongHop.Click += btnInTongHop_Click;
            pnlButtons3.Controls.Add(btnInTongHop);

            pnlTab3.Controls.Add(pnlButtons3);
        }

        #endregion

        #region Tab 3 - Data Loading

        /// <summary>
        /// Loads Tab 3 data: checks condition, updates status label, loads CK results grid.
        /// Requirements: 7.1, 7.2
        /// </summary>
        private void LoadTab3()
        {
            if (string.IsNullOrEmpty(selectedMaDot))
            {
                lblTrangThaiTongHop.Text = "⚠️ Chưa chọn bệnh nhân. Vui lòng chọn từ Tab 1.";
                lblTrangThaiTongHop.ForeColor = Color.FromArgb(107, 114, 128);
                btnLapPhieuTongHop.Enabled = false;
                dgvKetQuaCK.DataSource = null;
                return;
            }

            try
            {
                // Check condition via sp_KiemTraDieuKienTongHop
                DataTable dtCheck = DatabaseHelper.ExecuteSP("sp_KiemTraDieuKienTongHop",
                    DatabaseHelper.CreateParameter("@MaDot", selectedMaDot));

                if (dtCheck != null && dtCheck.Rows.Count > 0)
                {
                    int tongCK = Convert.ToInt32(dtCheck.Rows[0]["TongCK"]);
                    int daKham = Convert.ToInt32(dtCheck.Rows[0]["DaKham"]);
                    int sanSang = Convert.ToInt32(dtCheck.Rows[0]["SanSangTongHop"]);

                    if (sanSang == 1)
                    {
                        // All CK done — check if summary already created and locked
                        bool isLocked = CheckAndApplyLock24h();
                        
                        if (!isLocked)
                        {
                            // Ready to summarize or update
                            lblTrangThaiTongHop.Text = $"✅ Sẵn sàng tổng hợp ({daKham}/{tongCK} CK đã hoàn thành)";
                            lblTrangThaiTongHop.ForeColor = Color.FromArgb(34, 197, 94);
                            btnLapPhieuTongHop.Enabled = true;
                            btnLapPhieuTongHop.Text = "Lập phiếu tổng hợp"; // Reset button text
                        }
                    }
                    else
                    {
                        // Still waiting
                        int conLai = tongCK - daKham;
                        lblTrangThaiTongHop.Text = $"⏳ Đang chờ {conLai}/{tongCK} CK ({daKham} đã khám)";
                        lblTrangThaiTongHop.ForeColor = Color.FromArgb(245, 158, 11);
                        btnLapPhieuTongHop.Enabled = false;
                    }
                }
                else
                {
                    lblTrangThaiTongHop.Text = "⚠️ Không có lịch chuyên khoa nào trong đợt này.";
                    lblTrangThaiTongHop.ForeColor = Color.FromArgb(107, 114, 128);
                    btnLapPhieuTongHop.Enabled = false;
                }

                // Load CK results grid via sp_GetKetQuaCKTrongDot
                DataTable dtKetQua = DatabaseHelper.ExecuteSP("sp_GetKetQuaCKTrongDot",
                    DatabaseHelper.CreateParameter("@MaDot", selectedMaDot));

                dgvKetQuaCK.DataSource = dtKetQua;
                ApplyKetQuaCKStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải Tab Tổng Hợp:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Check if summary report is locked (created more than 24h ago)
        /// Returns true if locked, false if editable
        /// </summary>
        private bool CheckAndApplyLock24h()
        {
            try
            {
                // Get NgayTao of summary report (KhamChuanDoan phiếu khám)
                DataTable dtPhieu = DatabaseHelper.ExecuteSP("sp_GetPhieuKhamTongHop",
                    DatabaseHelper.CreateParameter("@MaDot", selectedMaDot));

                if (dtPhieu != null && dtPhieu.Rows.Count > 0)
                {
                    object ngayTaoObj = dtPhieu.Rows[0]["NgayTao"];
                    object ketLuanObj = dtPhieu.Rows[0]["KetLuan"];
                    object loiDanObj = dtPhieu.Rows[0]["LoiDan"];
                    
                    // Load data into inputs
                    txtKetLuan.Text = ketLuanObj != DBNull.Value ? ketLuanObj.ToString() : "";
                    txtLoiDan.Text = loiDanObj != DBNull.Value ? loiDanObj.ToString() : "";
                    
                    // Save original data for change detection
                    originalKetLuan = txtKetLuan.Text;
                    originalLoiDan = txtLoiDan.Text;
                    isDataChanged = false;
                    
                    if (ngayTaoObj != null && ngayTaoObj != DBNull.Value)
                    {
                        DateTime ngayTao = Convert.ToDateTime(ngayTaoObj);
                        TimeSpan timeDiff = DateTime.Now - ngayTao;
                        
                        if (timeDiff.TotalHours >= 24)
                        {
                            // Locked - disable editing
                            txtKetLuan.ReadOnly = true;
                            txtLoiDan.ReadOnly = true;
                            btnLapPhieuTongHop.Enabled = false;
                            
                            lblTrangThaiTongHop.Text = "🔒 Không thể sửa vì đã khoá thông tin (quá 24 giờ)";
                            lblTrangThaiTongHop.ForeColor = Color.FromArgb(220, 38, 38);
                            
                            return true;
                        }
                        else
                        {
                            // Still editable within 24h
                            txtKetLuan.ReadOnly = false;
                            txtLoiDan.ReadOnly = false;
                            btnLapPhieuTongHop.Enabled = false; // Disable until data changes
                            btnLapPhieuTongHop.Text = "Lập phiếu tổng hợp"; // Reset button text
                            
                            double hoursLeft = 24 - timeDiff.TotalHours;
                            lblTrangThaiTongHop.Text = $"✅ Đã lập phiếu tổng hợp. Có thể sửa trong {hoursLeft:F1} giờ nữa.";
                            lblTrangThaiTongHop.ForeColor = Color.FromArgb(34, 197, 94);
                            
                            return false;
                        }
                    }
                }
                else
                {
                    // No summary report yet - clear original data
                    originalKetLuan = "";
                    originalLoiDan = "";
                    isDataChanged = false;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking 24h lock: {ex.Message}");
                return false;
            }
        }

        private void ApplyKetQuaCKStyling()
        {
            foreach (DataGridViewRow row in dgvKetQuaCK.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    switch (trangThai)
                    {
                        case "Đã khám":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233);
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(46, 125, 50);
                            row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;
                        case "Chờ khám":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224);
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(230, 81, 0);
                            row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;
                        case "Chuyển phòng":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225);
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(245, 127, 23);
                            row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;
                        case "Hủy":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238);
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(198, 40, 40);
                            break;
                    }
                }
            }
        }

        private void dgvKetQuaCK_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvKetQuaCK.Columns[e.ColumnIndex].Name == "NgayKham" && e.Value != null)
            {
                if (e.Value is DateTime)
                {
                    e.Value = ((DateTime)e.Value).ToString("dd/MM/yyyy");
                    e.FormattingApplied = true;
                }
            }
        }

        #endregion

        #region Tab 3 - Tab Selection Event

        /// <summary>
        /// Called when Tab 3 is selected. Refreshes data.
        /// This method is called from the main TabControl_SelectedIndexChanged event in frmPhieuKham.cs
        /// </summary>
        private void LoadTab3WhenSelected()
        {
            // Check if data has changed before loading new data
            if (isDataChanged)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có thay đổi chưa lưu. Thoát ra sẽ mất dữ liệu. Bạn có chắc không?",
                    "Cảnh báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return; // Stay on current tab
            }

            LoadTab3();
        }

        /// <summary>
        /// Check if data has changed compared to original data
        /// </summary>
        private void CheckDataChanged()
        {
            string currentKetLuan = txtKetLuan.Text;
            string currentLoiDan = txtLoiDan.Text;

            bool hasChanged = (currentKetLuan != originalKetLuan) || (currentLoiDan != originalLoiDan);

            if (hasChanged && !isDataChanged)
            {
                // Data changed - enable button and change text
                isDataChanged = true;
                btnLapPhieuTongHop.Enabled = true;
                btnLapPhieuTongHop.Text = "Cập nhật phiếu tổng hợp";
            }
            else if (!hasChanged && isDataChanged)
            {
                // Data reverted to original - disable button
                isDataChanged = false;
                btnLapPhieuTongHop.Enabled = false;
                btnLapPhieuTongHop.Text = "Lập phiếu tổng hợp";
            }
        }

        private void TxtKetLuan_TextChanged(object sender, EventArgs e)
        {
            CheckDataChanged();
        }

        private void TxtLoiDan_TextChanged(object sender, EventArgs e)
        {
            CheckDataChanged();
        }

        #endregion

        #region Tab 3 - Button Event Handlers

        /// <summary>
        /// Validates txtKetLuan not empty, calls sp_LapPhieuTongHop, shows success, refreshes Tab 1.
        /// Requirements: 7.1, 7.3, 7.8
        /// </summary>
        private void btnLapPhieuTongHop_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate kết luận is not empty (Requirement 7.3)
                if (string.IsNullOrWhiteSpace(txtKetLuan.Text))
                {
                    MessageBox.Show("Vui lòng nhập kết luận cuối trước khi lập phiếu tổng hợp.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtKetLuan.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(selectedMaDot))
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân từ Tab 1.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirm action
                DialogResult confirm = MessageBox.Show(
                    $"Xác nhận lập phiếu tổng hợp cho đợt khám {selectedMaDot}?\n\n" +
                    "Sau khi lập phiếu, đợt khám sẽ được đánh dấu là 'Hoàn tất'.",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                // Call sp_LapPhieuTongHop (Requirement 7.8)
                DataTable dtResult = DatabaseHelper.ExecuteSP("sp_LapPhieuTongHop",
                    DatabaseHelper.CreateParameter("@MaDot", selectedMaDot),
                    DatabaseHelper.CreateParameter("@KetLuan", txtKetLuan.Text.Trim()),
                    DatabaseHelper.CreateParameter("@LoiDan", txtLoiDan.Text.Trim()),
                    DatabaseHelper.CreateParameter("@NguoiThucHien", SessionManager.TenDangNhap));

                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                    string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                    if (ketQua == 1)
                    {
                        MessageBox.Show(thongBao, "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Update original data after successful save
                        originalKetLuan = txtKetLuan.Text;
                        originalLoiDan = txtLoiDan.Text;
                        isDataChanged = false;

                        // Disable button after success
                        btnLapPhieuTongHop.Enabled = false;
                        btnLapPhieuTongHop.Text = "Lập phiếu tổng hợp";

                        // Update status label - show 24h edit window
                        lblTrangThaiTongHop.Text = "✅ Đã lập phiếu tổng hợp. Có thể sửa trong 24 giờ.";
                        lblTrangThaiTongHop.ForeColor = Color.FromArgb(34, 197, 94);

                        // Keep inputs editable for 24h (will be locked by CheckAndApplyLock24h)
                        txtKetLuan.ReadOnly = false;
                        txtLoiDan.ReadOnly = false;
                        
                        // Refresh Tab 1 to show updated status
                        LoadLichKhamHomNay();
                        
                        // Keep selectedMaDot for printing and prescription
                        // DO NOT clear selectedMaDot here - needed for "Kê đơn thuốc" and "In phiếu tổng hợp"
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
                MessageBox.Show($"Lỗi khi lập phiếu tổng hợp:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Opens frmDonThuoc for the diagnostic doctor's summary prescription (QT1).
        /// Gets MaPK of the KhamChuanDoan lịch for this dot.
        /// Requirements: 7.4
        /// </summary>
        private void btnKeDonTongHop_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedMaDot))
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân từ Tab 1.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get MaPK of the KhamChuanDoan lịch for this dot
                DataTable dtPK = DatabaseHelper.ExecuteSP("sp_GetMaPKChuanDoan",
                    DatabaseHelper.CreateParameter("@MaDot", selectedMaDot));

                if (dtPK != null && dtPK.Rows.Count > 0)
                {
                    int maPKCD = Convert.ToInt32(dtPK.Rows[0]["MaPK"]);
                    var frmDon = new frmDonThuoc(maPKCD);
                    frmDon.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy phiếu khám chuẩn đoán.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form kê đơn:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Calls PrintHelper.PrintPhieuTongHop for the selected visit.
        /// Requirements: 7.9, 20.6
        /// </summary>
        private void btnInTongHop_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedMaDot))
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân từ Tab 1.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PrintHelper.PrintPhieuTongHop(selectedMaDot);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in phiếu tổng hợp:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmPhieuKham
            // 
            this.ClientSize = new System.Drawing.Size(380, 223);
            this.Name = "frmPhieuKham";
            this.ResumeLayout(false);

        }
    }
}
