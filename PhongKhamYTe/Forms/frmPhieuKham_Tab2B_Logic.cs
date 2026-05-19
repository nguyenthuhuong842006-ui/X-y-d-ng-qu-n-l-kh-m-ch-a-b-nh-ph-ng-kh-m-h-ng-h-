// =============================================
// Tab 2B Business Logic - BS Chuẩn Đoán
// Event Handlers and Data Operations
// =============================================

using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Forms
{
    public partial class frmPhieuKham
    {
        #region Tab 2B - Data Loading

        private void LoadChuyenKhoaList()
        {
            try
            {
                DataTable dtCK = DatabaseHelper.ExecuteSP("sp_GetAllChuyenKhoa");
                
                cbChuyenKhoa.DataSource = dtCK;
                cbChuyenKhoa.DisplayMember = "TenCK";
                cbChuyenKhoa.ValueMember = "MaCK";
                cbChuyenKhoa.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách chuyên khoa:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTheoDoiCK()
        {
            if (string.IsNullOrEmpty(selectedMaDot))
            {
                return;
            }

            try
            {
                DataTable dtTheoDoi = DatabaseHelper.ExecuteSP("sp_GetLichCKTrongDot",
                    DatabaseHelper.CreateParameter("@MaDot", selectedMaDot));

                dgvTheoDoiCK.DataSource = null;
                dgvTheoDoiCK.DataSource = dtTheoDoi;
                
                ApplyTheoDoiCKStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải bảng theo dõi:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyTheoDoiCKStyling()
        {
            foreach (DataGridViewRow row in dgvTheoDoiCK.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    
                    switch (trangThai)
                    {
                        case "Chờ khám":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224);
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(230, 81, 0);
                            row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;
                        
                        case "Đã khám":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233);
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(46, 125, 50);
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
                            row.Cells["TrangThai"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            break;
                        
                        case "Dời lịch":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                            row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(117, 117, 117);
                            break;
                    }
                }
            }
        }

        #endregion

        #region Tab 2B - Section 1: Initial Diagnosis

        private void btnLuuChuanDoan_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtTrieuChungCD.Text))
                {
                    MessageBox.Show("Vui lòng nhập triệu chứng.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTrieuChungCD.Focus();
                    return;
                }

                if (selectedMaPK <= 0)
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân từ Tab 1.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Call stored procedure
                DataTable dtResult = DatabaseHelper.ExecuteSP("sp_NhapChuanDoanBanDau",
                    DatabaseHelper.CreateParameter("@MaPK", selectedMaPK),
                    DatabaseHelper.CreateParameter("@TrieuChung", txtTrieuChungCD.Text.Trim()),
                    DatabaseHelper.CreateParameter("@GhiChu", txtGhiChuCD.Text.Trim()));

                if (dtResult.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                    string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                    if (ketQua == 1)
                    {
                        MessageBox.Show(thongBao, "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Enable specialist assignment section
                        pnlTab2B_ChiDinh.Enabled = true;
                        
                        // Load specialty list if not loaded
                        if (cbChuyenKhoa.Items.Count == 0)
                        {
                            LoadChuyenKhoaList();
                        }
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
                MessageBox.Show($"Lỗi khi lưu chuẩn đoán:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Tab 2B - Section 2: Specialist Assignment

        private void cbChuyenKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChuyenKhoa.SelectedIndex < 0)
                return;

            // If manual mode, load doctors for selected specialty
            if (rdoThuCong.Checked)
            {
                LoadBacSiTheoChuyenKhoa();
            }
        }

        private void rdoThuCong_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoThuCong.Checked)
            {
                cbBacSi.Enabled = true;
                lblBacSiDuocChon.Text = "";
                
                if (cbChuyenKhoa.SelectedIndex >= 0)
                {
                    LoadBacSiTheoChuyenKhoa();
                }
            }
        }

        private void rdoTuDong_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTuDong.Checked)
            {
                cbBacSi.Enabled = false;
                cbBacSi.SelectedIndex = -1;
                lblBacSiDuocChon.Text = "Hệ thống sẽ tự động chọn bác sĩ có ít lịch nhất khi bạn click 'Thêm chỉ định'";
            }
        }

        private void LoadBacSiTheoChuyenKhoa()
        {
            try
            {
                if (cbChuyenKhoa.SelectedValue == null)
                    return;

                // Safely extract MaCK value
                int maCK;
                if (cbChuyenKhoa.SelectedValue is DataRowView drv)
                {
                    // If SelectedValue is DataRowView, extract the actual value
                    maCK = Convert.ToInt32(drv["MaCK"]);
                }
                else
                {
                    // Direct conversion
                    maCK = Convert.ToInt32(cbChuyenKhoa.SelectedValue);
                }

                DataTable dtBS = DatabaseHelper.ExecuteSP("sp_GetBacSiKhaDung",
                    DatabaseHelper.CreateParameter("@NgayKham", DateTime.Today),
                    DatabaseHelper.CreateParameter("@LoaiBacSi", "ChuyenKhoa"));

                // Filter by specialty
                DataView dv = dtBS.DefaultView;
                dv.RowFilter = $"MaCK = {maCK}";
                DataTable dtFiltered = dv.ToTable();

                cbBacSi.DataSource = dtFiltered;
                cbBacSi.DisplayMember = "TenBS";
                cbBacSi.ValueMember = "MaBS";
                cbBacSi.SelectedIndex = -1;

                // Disable doctors on leave
                // Note: ComboBox doesn't support disabling individual items in WinForms
                // We'll handle this in validation
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách bác sĩ:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemChiDinh_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate specialty selected
                if (cbChuyenKhoa.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn chuyên khoa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Safely extract MaCK value
                int maCK;
                if (cbChuyenKhoa.SelectedValue is DataRowView drv)
                {
                    maCK = Convert.ToInt32(drv["MaCK"]);
                }
                else
                {
                    maCK = Convert.ToInt32(cbChuyenKhoa.SelectedValue);
                }
                
                string tenCK = cbChuyenKhoa.Text;
                string maBS = "";
                string tenBS = "";

                if (rdoThuCong.Checked)
                {
                    // Manual mode
                    if (cbBacSi.SelectedIndex < 0)
                    {
                        MessageBox.Show("Vui lòng chọn bác sĩ.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Safely extract MaBS value
                    if (cbBacSi.SelectedValue is DataRowView drvBS)
                    {
                        maBS = drvBS["MaBS"].ToString();
                    }
                    else
                    {
                        maBS = cbBacSi.SelectedValue.ToString();
                    }
                    tenBS = cbBacSi.Text;
                }
                else
                {
                    // Automatic mode
                    DataTable dtAuto = DatabaseHelper.ExecuteSP("sp_BacSi_ChiDinhTuDong",
                        DatabaseHelper.CreateParameter("@MaCK", maCK),
                        DatabaseHelper.CreateParameter("@NgayKham", DateTime.Today),
                        DatabaseHelper.CreateParameter("@GioiHanToiDa", 30));

                    if (dtAuto.Rows.Count == 0 || dtAuto.Rows[0]["MaBS"] == DBNull.Value)
                    {
                        string thongBao = dtAuto.Rows.Count > 0 ? 
                            dtAuto.Rows[0]["ThongBao"].ToString() :
                            $"Không có bác sĩ khả dụng trong chuyên khoa {tenCK} ngày {DateTime.Today:dd/MM/yyyy}";
                        
                        MessageBox.Show(thongBao, "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    maBS = dtAuto.Rows[0]["MaBS"].ToString();
                    tenBS = dtAuto.Rows[0]["TenBS"].ToString();
                    int soLich = Convert.ToInt32(dtAuto.Rows[0]["SoLich"]);

                    // Show confirmation
                    DialogResult confirm = MessageBox.Show(
                        $"Hệ thống đã chọn:\n\n" +
                        $"Bác sĩ: {tenBS}\n" +
                        $"Chuyên khoa: {tenCK}\n" +
                        $"Số lịch hiện tại: {soLich}\n\n" +
                        $"Xác nhận chỉ định?",
                        "Xác nhận chỉ định tự động",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes)
                        return;
                }

                // Create appointment
                DataTable dtCreate = DatabaseHelper.ExecuteSP("sp_TaoLichKhamTrongDot",
                    DatabaseHelper.CreateParameter("@MaDot", selectedMaDot),
                    DatabaseHelper.CreateParameter("@MaBS", maBS),
                    DatabaseHelper.CreateParameter("@NgayKham", DateTime.Today),
                    DatabaseHelper.CreateParameter("@LoaiLich", "ChiDinhCK"));

                if (dtCreate.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtCreate.Rows[0]["KetQua"]);
                    string thongBao = dtCreate.Rows[0]["ThongBao"].ToString();

                    if (ketQua == 1)
                    {
                        MessageBox.Show($"Đã thêm chỉ định thành công!\n\n" +
                            $"Bác sĩ: {tenBS}\n" +
                            $"Chuyên khoa: {tenCK}",
                            "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh tracking table
                        LoadTheoDoiCK();

                        // Reset selection
                        cbChuyenKhoa.SelectedIndex = -1;
                        cbBacSi.SelectedIndex = -1;
                        lblBacSiDuocChon.Text = "";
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
                MessageBox.Show($"Lỗi khi thêm chỉ định:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Tab 2B - Section 3: Tracking Actions

        private void dgvTheoDoiCK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvTheoDoiCK.Columns[e.ColumnIndex].Name != "Actions")
                return;

            DataGridViewRow row = dgvTheoDoiCK.Rows[e.RowIndex];
            int maLich = Convert.ToInt32(row.Cells["MaLich"].Value);
            string trangThai = row.Cells["TrangThai"].Value.ToString();
            string tenBS = row.Cells["TenBS"].Value.ToString();
            string tenCK = row.Cells["TenCK"].Value.ToString();

            // Show context menu with actions
            ShowTheoDoiCKActions(maLich, trangThai, tenBS, tenCK);
        }

        private void ShowTheoDoiCKActions(int maLich, string trangThai, string tenBS, string tenCK)
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            // Xem KQ - only if completed
            ToolStripMenuItem itemXemKQ = new ToolStripMenuItem("👁️ Xem kết quả");
            itemXemKQ.Enabled = (trangThai == "Đã khám");
            itemXemKQ.Click += (s, e) => XemKetQuaCK(maLich);
            menu.Items.Add(itemXemKQ);

            menu.Items.Add(new ToolStripSeparator());

            // Dời lịch
            ToolStripMenuItem itemDoi = new ToolStripMenuItem("📅 Dời lịch");
            itemDoi.Click += (s, e) => DoiLichCK(maLich, tenBS, tenCK);
            menu.Items.Add(itemDoi);

            // Đổi bác sĩ
            ToolStripMenuItem itemDoiBS = new ToolStripMenuItem("🔄 Đổi bác sĩ");
            itemDoiBS.Click += (s, e) => DoiBacSiCK(maLich, tenCK);
            menu.Items.Add(itemDoiBS);

            menu.Items.Add(new ToolStripSeparator());

            // Hủy chỉ định
            ToolStripMenuItem itemHuy = new ToolStripMenuItem("❌ Hủy chỉ định");
            itemHuy.Click += (s, e) => HuyChiDinhCK(maLich, tenBS, tenCK);
            menu.Items.Add(itemHuy);

            menu.Items.Add(new ToolStripSeparator());

            // Xem log
            ToolStripMenuItem itemLog = new ToolStripMenuItem("📋 Xem lịch sử");
            itemLog.Click += (s, e) => XemLogTrangThai(maLich);
            menu.Items.Add(itemLog);

            menu.Show(Cursor.Position);
        }

        private void XemKetQuaCK(int maLich)
        {
            try
            {
                // Get PhieuKham details
                DataTable dtPK = DatabaseHelper.ExecuteSP("sp_GetPhieuKhamByMaLich",
                    DatabaseHelper.CreateParameter("@MaLich", maLich));

                if (dtPK.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả khám.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DataRow row = dtPK.Rows[0];
                
                string message = $"KẾT QUẢ KHÁM CHUYÊN KHOA\n\n" +
                    $"Bác sĩ: {row["TenBS"]}\n" +
                    $"Chuyên khoa: {row["TenCK"]}\n" +
                    $"Ngày khám: {Convert.ToDateTime(row["NgayKham"]):dd/MM/yyyy}\n\n" +
                    $"Triệu chứng:\n{row["TrieuChung"]}\n\n" +
                    $"Chẩn đoán:\n{row["ChanDoan"]}\n\n" +
                    $"Ghi chú:\n{row["GhiChu"]}";

                MessageBox.Show(message, "Kết Quả Khám",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem kết quả:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DoiLichCK(int maLich, string tenBS, string tenCK)
        {
            try
            {
                Form dlg = new Form
                {
                    Text = "Dời Lịch Khám",
                    Size = new Size(400, 200),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                Label lbl = new Label
                {
                    Text = $"Chọn ngày khám mới cho:\n{tenBS} - {tenCK}",
                    Location = new Point(20, 20),
                    Size = new Size(340, 40)
                };

                DateTimePicker dtp = new DateTimePicker
                {
                    Location = new Point(20, 70),
                    Size = new Size(340, 25),
                    MinDate = DateTime.Today.AddDays(1),
                    Format = DateTimePickerFormat.Short
                };

                Button btnOK = new Button
                {
                    Text = "Xác nhận",
                    Location = new Point(180, 110),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.OK
                };

                Button btnCancel = new Button
                {
                    Text = "Hủy",
                    Location = new Point(270, 110),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.Cancel
                };

                dlg.Controls.AddRange(new Control[] { lbl, dtp, btnOK, btnCancel });
                dlg.AcceptButton = btnOK;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    DataTable dtResult = DatabaseHelper.ExecuteSP("sp_BacSi_DoiLich",
                        DatabaseHelper.CreateParameter("@MaLich", maLich),
                        DatabaseHelper.CreateParameter("@NgayKhamMoi", dtp.Value.Date));

                    if (dtResult.Rows.Count > 0)
                    {
                        int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                        string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                        MessageBox.Show(thongBao, 
                            ketQua == 1 ? "Thành công" : "Lỗi",
                            MessageBoxButtons.OK,
                            ketQua == 1 ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                        if (ketQua == 1)
                        {
                            LoadTheoDoiCK();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi dời lịch:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DoiBacSiCK(int maLich, string tenCK)
        {
            try
            {
                // Get MaCK from the tracking table row
                int maCK = -1;
                foreach (DataGridViewRow row in dgvTheoDoiCK.Rows)
                {
                    if (row.Cells["MaLich"].Value != null &&
                        Convert.ToInt32(row.Cells["MaLich"].Value) == maLich)
                    {
                        if (row.Cells["MaCK"].Value != null)
                        {
                            // Safely extract MaCK value
                            object maCKValue = row.Cells["MaCK"].Value;
                            if (maCKValue is DataRowView drvMaCK)
                            {
                                maCK = Convert.ToInt32(drvMaCK["MaCK"]);
                            }
                            else
                            {
                                maCK = Convert.ToInt32(maCKValue);
                            }
                        }
                        break;
                    }
                }

                // Load available doctors for this specialty
                DataTable dtBSKhaDung = null;
                if (maCK > 0)
                {
                    DataTable dtAll = DatabaseHelper.ExecuteSP("sp_GetBacSiKhaDung",
                        DatabaseHelper.CreateParameter("@NgayKham", DateTime.Today),
                        DatabaseHelper.CreateParameter("@LoaiBacSi", "ChuyenKhoa"));

                    DataView dv = dtAll.DefaultView;
                    dv.RowFilter = $"MaCK = {maCK}";
                    dtBSKhaDung = dv.ToTable();
                }

                // Build dialog
                Form dlg = new Form
                {
                    Text = "Đổi Bác Sĩ",
                    Size = new Size(460, 280),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                Label lbl = new Label
                {
                    Text = $"Chọn bác sĩ mới cho chuyên khoa: {tenCK}",
                    Location = new Point(20, 20),
                    Size = new Size(410, 25)
                };

                RadioButton rdoManual = new RadioButton
                {
                    Text = "Chọn thủ công",
                    Location = new Point(20, 55),
                    Size = new Size(150, 25),
                    Checked = true
                };

                ComboBox cbBS = new ComboBox
                {
                    Location = new Point(20, 85),
                    Size = new Size(410, 25),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                if (dtBSKhaDung != null && dtBSKhaDung.Rows.Count > 0)
                {
                    cbBS.DataSource = dtBSKhaDung;
                    cbBS.DisplayMember = "TenBS";
                    cbBS.ValueMember = "MaBS";
                    cbBS.SelectedIndex = -1;
                }

                RadioButton rdoAuto = new RadioButton
                {
                    Text = "Chọn tự động (ít lịch nhất, tie-break ngẫu nhiên)",
                    Location = new Point(20, 120),
                    Size = new Size(350, 25)
                };

                // Toggle cbBS enabled state
                rdoManual.CheckedChanged += (s, ev) => cbBS.Enabled = rdoManual.Checked;
                rdoAuto.CheckedChanged += (s, ev) => cbBS.Enabled = rdoManual.Checked;

                Button btnOK = new Button
                {
                    Text = "Xác nhận",
                    Location = new Point(260, 200),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.OK
                };

                Button btnCancel = new Button
                {
                    Text = "Hủy",
                    Location = new Point(360, 200),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.Cancel
                };

                dlg.Controls.AddRange(new Control[] { lbl, rdoManual, cbBS, rdoAuto, btnOK, btnCancel });
                dlg.AcceptButton = btnOK;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                string maBSMoi = "";

                if (rdoManual.Checked)
                {
                    // Manual selection
                    if (cbBS.SelectedValue == null)
                    {
                        MessageBox.Show("Vui lòng chọn bác sĩ.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    // Safely extract MaBS value
                    if (cbBS.SelectedValue is DataRowView drvBS)
                    {
                        maBSMoi = drvBS["MaBS"].ToString();
                    }
                    else
                    {
                        maBSMoi = cbBS.SelectedValue.ToString();
                    }
                }
                else
                {
                    // Automatic selection — call sp_BacSi_ChiDinhTuDong
                    if (maCK <= 0)
                    {
                        MessageBox.Show("Không xác định được chuyên khoa để chỉ định tự động.",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DataTable dtAuto = DatabaseHelper.ExecuteSP("sp_BacSi_ChiDinhTuDong",
                        DatabaseHelper.CreateParameter("@MaCK", maCK),
                        DatabaseHelper.CreateParameter("@NgayKham", DateTime.Today),
                        DatabaseHelper.CreateParameter("@GioiHanToiDa", 30));

                    if (dtAuto.Rows.Count == 0 || dtAuto.Rows[0]["MaBS"] == DBNull.Value)
                    {
                        string msg = dtAuto.Rows.Count > 0
                            ? dtAuto.Rows[0]["ThongBao"].ToString()
                            : $"Không có bác sĩ khả dụng trong chuyên khoa {tenCK}.";
                        MessageBox.Show(msg, "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    maBSMoi = dtAuto.Rows[0]["MaBS"].ToString();
                    string tenBSAuto = dtAuto.Rows[0]["TenBS"].ToString();
                    int soLich = Convert.ToInt32(dtAuto.Rows[0]["SoLich"]);

                    DialogResult confirmAuto = MessageBox.Show(
                        $"Hệ thống đã chọn:\n\nBác sĩ: {tenBSAuto}\nSố lịch hôm nay: {soLich}\n\nXác nhận đổi sang bác sĩ này?",
                        "Xác nhận chỉ định tự động",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirmAuto != DialogResult.Yes)
                        return;
                }

                // Execute the doctor change
                DataTable dtResult = DatabaseHelper.ExecuteSP("sp_BacSi_DoiBS",
                    DatabaseHelper.CreateParameter("@MaLich", maLich),
                    DatabaseHelper.CreateParameter("@MaBSMoi", maBSMoi));

                if (dtResult.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                    string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                    MessageBox.Show(thongBao,
                        ketQua == 1 ? "Thành công" : "Lỗi",
                        MessageBoxButtons.OK,
                        ketQua == 1 ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    if (ketQua == 1)
                        LoadTheoDoiCK();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đổi bác sĩ:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HuyChiDinhCK(int maLich, string tenBS, string tenCK)
        {
            try
            {
                DialogResult confirm = MessageBox.Show(
                    $"Xác nhận hủy chỉ định?\n\n" +
                    $"Bác sĩ: {tenBS}\n" +
                    $"Chuyên khoa: {tenCK}",
                    "Xác nhận hủy",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                DataTable dtResult = DatabaseHelper.ExecuteSP("sp_HuyLichKham",
                    DatabaseHelper.CreateParameter("@MaLich", maLich),
                    DatabaseHelper.CreateParameter("@NguoiThucHien", SessionManager.TenDangNhap),
                    DatabaseHelper.CreateParameter("@LyDo", DBNull.Value));

                if (dtResult.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                    string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                    MessageBox.Show(thongBao,
                        ketQua == 1 ? "Thành công" : "Lỗi",
                        MessageBoxButtons.OK,
                        ketQua == 1 ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    if (ketQua == 1)
                    {
                        LoadTheoDoiCK();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hủy chỉ định:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XemLogTrangThai(int maLich)
        {
            try
            {
                DataTable dtLog = DatabaseHelper.ExecuteSP("sp_GetLichSuTrangThai",
                    DatabaseHelper.CreateParameter("@MaLich", maLich));

                if (dtLog.Rows.Count == 0)
                {
                    MessageBox.Show("Không có lịch sử thay đổi.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Form dlgLog = new Form
                {
                    Text = "Lịch Sử Trạng Thái",
                    Size = new Size(800, 500),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.Sizable
                };

                DataGridView dgv = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    DataSource = dtLog,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };

                dlgLog.Controls.Add(dgv);
                dlgLog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem lịch sử:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTheoDoiCK_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTheoDoiCK.Columns[e.ColumnIndex].Name == "NgayKham" && e.Value != null)
            {
                if (e.Value is DateTime)
                {
                    e.Value = ((DateTime)e.Value).ToString("dd/MM/yyyy");
                    e.FormattingApplied = true;
                }
            }
        }

        #endregion
    }
}
