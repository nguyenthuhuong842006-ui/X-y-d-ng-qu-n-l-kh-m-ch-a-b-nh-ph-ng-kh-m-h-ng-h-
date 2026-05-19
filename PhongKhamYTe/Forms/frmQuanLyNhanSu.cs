using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PhongKhamYTe.BLL;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Forms
{
    public partial class frmQuanLyNhanSu : Form
    {
        private DataTable dtBenhNhan;
        private bool isFilteringEnabled = false;

        public frmQuanLyNhanSu()
        {
            InitializeComponent();
            ConfigureTabsForRole();
        }

        private void frmQuanLyNhanSu_Load(object sender, EventArgs e)
        {
            InitializeFilters();
            ConfigureDataGridView();
            LoadBenhNhan();
            
            // Initialize Bác sĩ tab if visible
            if (tabControl.TabPages.Contains(tabBacSi))
            {
                InitializeBacSiTab();
            }
            
            // Initialize Lễ tân tab if visible
            if (tabControl.TabPages.Contains(tabLeTan))
            {
                InitializeLeTanTab();
            }
            
            // Initialize Quản lý tab if visible
            if (tabControl.TabPages.Contains(tabQuanLy))
            {
                InitializeQuanLyTab();
            }
        }

        #region Role Configuration

        private void ConfigureTabsForRole()
        {
            string vaiTro = SessionManager.VaiTro;

            // Lễ tân: chỉ hiện tab Bệnh nhân
            if (vaiTro == "LeTan")
            {
                // Remove other tabs, keep only Bệnh nhân
                if (tabControl.TabPages.Contains(tabBacSi))
                    tabControl.TabPages.Remove(tabBacSi);
                if (tabControl.TabPages.Contains(tabLeTan))
                    tabControl.TabPages.Remove(tabLeTan);
                if (tabControl.TabPages.Contains(tabQuanLy))
                    tabControl.TabPages.Remove(tabQuanLy);
            }
            // Bác sĩ: không cho phép truy cập form (đã ẩn menu ở Mainform)
            else if (vaiTro == "BacSi")
            {
                MessageBox.Show("Bác sĩ không có quyền truy cập quản lý nhân sự.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
            // Quản lý: hiện tất cả tabs (default behavior)
        }

        #endregion

        #region Initialize

        private void InitializeFilters()
        {
            // Set default values for filters
            cbGioiTinh.SelectedIndex = 0; // Tất cả
            cbTrangThai.SelectedIndex = 0; // Tất cả
            
            // Set date range to last 100 years
            dtpNgaySinhTu.Value = DateTime.Now.AddYears(-100);
            dtpNgaySinhDen.Value = DateTime.Now;
            
            isFilteringEnabled = true;
        }

        private void ConfigureDataGridView()
        {
            dgvBenhNhan.AutoGenerateColumns = false;
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.AllowUserToDeleteRows = false;
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.RowHeadersVisible = false;
            dgvBenhNhan.BackgroundColor = Color.White;
            dgvBenhNhan.BorderStyle = BorderStyle.None;
            dgvBenhNhan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBenhNhan.GridColor = Color.FromArgb(240, 242, 245);
            dgvBenhNhan.RowTemplate.Height = 44;
            
            // Column header style
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvBenhNhan.ColumnHeadersHeight = 40;
            dgvBenhNhan.EnableHeadersVisualStyles = false;
            
            // Row style
            dgvBenhNhan.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvBenhNhan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvBenhNhan.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvBenhNhan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Define columns
            dgvBenhNhan.Columns.Clear();
            
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaBN",
                HeaderText = "Mã BN",
                DataPropertyName = "MaBN",
                Width = 80
            });
            
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenBN",
                HeaderText = "Họ tên",
                DataPropertyName = "TenBN",
                Width = 200
            });
            
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CCCD",
                HeaderText = "CCCD",
                DataPropertyName = "CCCD",
                Width = 120
            });
            
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NgaySinh",
                HeaderText = "Ngày sinh",
                DataPropertyName = "NgaySinh",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GioiTinh",
                HeaderText = "Giới tính",
                DataPropertyName = "GioiTinh",
                Width = 80
            });
            
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoDienThoai",
                HeaderText = "SĐT",
                DataPropertyName = "SoDienThoai",
                Width = 120
            });
            
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "TrangThai",
                Width = 120
            });
            
            // Time remaining column for Lễ tân
            if (SessionManager.VaiTro == "LeTan")
            {
                dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "ThoiGianConLai",
                    HeaderText = "Thời gian sửa",
                    Width = 120
                });
            }
            
            // Action buttons column
            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn
            {
                Name = "Actions",
                HeaderText = "Hành động",
                Text = "...",
                UseColumnTextForButtonValue = false,
                Width = 150
            };
            dgvBenhNhan.Columns.Add(btnColumn);
        }

        #endregion

        #region Load Data

        private void LoadBenhNhan()
        {
            try
            {
                // Get filter values
                string gioiTinh = cbGioiTinh.SelectedIndex == 0 ? null : cbGioiTinh.Text;
                string trangThai = cbTrangThai.SelectedIndex == 0 ? null : cbTrangThai.Text;
                DateTime? ngaySinhTu = dtpNgaySinhTu.Value.Date;
                DateTime? ngaySinhDen = dtpNgaySinhDen.Value.Date;

                // Call stored procedure
                dtBenhNhan = BenhNhanBLL.GetAll(gioiTinh, trangThai, ngaySinhTu, ngaySinhDen);

                // Add time remaining column for Lễ tân
                if (SessionManager.VaiTro == "LeTan" && dtBenhNhan != null)
                {
                    dtBenhNhan.Columns.Add("ThoiGianConLai", typeof(string));
                    
                    foreach (DataRow row in dtBenhNhan.Rows)
                    {
                        DateTime ngayTao = Convert.ToDateTime(row["NgayTao"]);
                        int phutDaTao = (int)(DateTime.Now - ngayTao).TotalMinutes;
                        int phutConLai = 60 - phutDaTao;
                        
                        if (phutConLai > 0)
                        {
                            row["ThoiGianConLai"] = $"⏱️ Còn {phutConLai} phút";
                        }
                        else
                        {
                            row["ThoiGianConLai"] = "🔒 Đã khóa";
                        }
                    }
                }

                dgvBenhNhan.DataSource = dtBenhNhan;
                
                // Apply row styling based on status
                ApplyRowStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách bệnh nhân:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRowStyling()
        {
            foreach (DataGridViewRow row in dgvBenhNhan.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    
                    if (trangThai == "Ngừng hoạt động")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                        row.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                    }
                }
            }
        }

        #endregion

        #region Filter Events

        private void ApplyFilter(object sender, EventArgs e)
        {
            if (isFilteringEnabled)
            {
                LoadBenhNhan();
            }
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            isFilteringEnabled = false;
            
            cbGioiTinh.SelectedIndex = 0;
            cbTrangThai.SelectedIndex = 0;
            dtpNgaySinhTu.Value = DateTime.Now.AddYears(-100);
            dtpNgaySinhDen.Value = DateTime.Now;
            
            isFilteringEnabled = true;
            LoadBenhNhan();
        }

        #endregion

        #region Search

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "🔍 Tìm theo tên, CCCD hoặc SĐT...")
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                txtTimKiem.Text = "🔍 Tìm theo tên, CCCD hoặc SĐT...";
                txtTimKiem.ForeColor = Color.Gray;
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "🔍 Tìm theo tên, CCCD hoặc SĐT..." || string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                if (dtBenhNhan != null)
                {
                    (dgvBenhNhan.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                return;
            }

            try
            {
                string searchText = txtTimKiem.Text.Trim();
                if (dtBenhNhan != null)
                {
                    string filter = $"TenBN LIKE '%{searchText}%' OR CCCD LIKE '%{searchText}%' OR SoDienThoai LIKE '%{searchText}%'";
                    (dgvBenhNhan.DataSource as DataTable).DefaultView.RowFilter = filter;
                }
            }
            catch (Exception)
            {
                // Ignore filter errors
            }
        }

        #endregion

        #region Action Buttons

        private void btnThemBenhNhan_Click(object sender, EventArgs e)
        {
            using (Dialogs.dlgBenhNhan dialog = new Dialogs.dlgBenhNhan())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadBenhNhan();
                }
            }
        }

        private void dgvBenhNhan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Check if clicked on Actions column
            if (dgvBenhNhan.Columns[e.ColumnIndex].Name == "Actions")
            {
                DataGridViewRow row = dgvBenhNhan.Rows[e.RowIndex];
                int maBN = Convert.ToInt32(row.Cells["MaBN"].Value);
                string trangThai = row.Cells["TrangThai"].Value.ToString();
                
                // Show context menu with actions
                ShowActionMenu(maBN, trangThai, dgvBenhNhan.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false));
            }
        }

        private void ShowActionMenu(int maBN, string trangThai, Rectangle cellRect)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            
            // View action
            ToolStripMenuItem itemView = new ToolStripMenuItem("👁 Xem");
            itemView.Click += (s, e) => ViewBenhNhan(maBN);
            menu.Items.Add(itemView);
            
            if (trangThai == "Hoạt động")
            {
                // Edit action - check permission
                ToolStripMenuItem itemEdit = new ToolStripMenuItem("✏️ Sửa");
                itemEdit.Click += (s, e) => EditBenhNhan(maBN);
                menu.Items.Add(itemEdit);
                
                // Delete action - only for Quản lý
                if (SessionManager.VaiTro == "QuanLy")
                {
                    ToolStripMenuItem itemDelete = new ToolStripMenuItem("🗑️ Xóa");
                    itemDelete.Click += (s, e) => DeleteBenhNhan(maBN);
                    menu.Items.Add(itemDelete);
                }
            }
            else
            {
                // Restore action - only for Quản lý
                if (SessionManager.VaiTro == "QuanLy")
                {
                    ToolStripMenuItem itemRestore = new ToolStripMenuItem("↩️ Khôi phục");
                    itemRestore.Click += (s, e) => RestoreBenhNhan(maBN);
                    menu.Items.Add(itemRestore);
                }
            }
            
            menu.Show(dgvBenhNhan, cellRect.Location);
        }

        private void ViewBenhNhan(int maBN)
        {
            try
            {
                // Get patient details
                DataRow row = GetBenhNhanRow(maBN);
                if (row == null) return;

                string message = $"Thông tin bệnh nhân:\n\n" +
                    $"Mã BN: {row["MaBN"]}\n" +
                    $"Họ tên: {row["TenBN"]}\n" +
                    $"CCCD: {row["CCCD"]}\n" +
                    $"Ngày sinh: {Convert.ToDateTime(row["NgaySinh"]):dd/MM/yyyy}\n" +
                    $"Giới tính: {row["GioiTinh"]}\n" +
                    $"SĐT: {row["SoDienThoai"]}\n" +
                    $"Địa chỉ: {row["DiaChi"]}\n" +
                    $"Trạng thái: {row["TrangThai"]}\n" +
                    $"Ngày tạo: {Convert.ToDateTime(row["NgayTao"]):dd/MM/yyyy HH:mm}";

                MessageBox.Show(message, "Thông Tin Bệnh Nhân",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem thông tin bệnh nhân:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataRow GetBenhNhanRow(int maBN)
        {
            foreach (DataGridViewRow row in dgvBenhNhan.Rows)
            {
                if (Convert.ToInt32(row.Cells["MaBN"].Value) == maBN)
                {
                    DataRowView drv = row.DataBoundItem as DataRowView;
                    return drv?.Row;
                }
            }
            return null;
        }

        private void EditBenhNhan(int maBN)
        {
            try
            {
                // Check edit permission
                DataTable dtPermission = BenhNhanBLL.KiemTraQuyenSua(maBN);

                if (dtPermission.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtPermission.Rows[0]["KetQua"]);
                    
                    if (ketQua == 1)
                    {
                        // Get patient data
                        DataRow row = GetBenhNhanRow(maBN);
                        if (row == null)
                        {
                            MessageBox.Show("Không tìm thấy thông tin bệnh nhân", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Open edit dialog
                        using (Dialogs.dlgBenhNhan dialog = new Dialogs.dlgBenhNhan(
                            maBN,
                            row["TenBN"].ToString(),
                            row["CCCD"].ToString(),
                            Convert.ToDateTime(row["NgaySinh"]),
                            row["GioiTinh"].ToString(),
                            row["SoDienThoai"].ToString(),
                            row["DiaChi"].ToString()
                        ))
                        {
                            if (dialog.ShowDialog() == DialogResult.OK)
                            {
                                LoadBenhNhan();
                            }
                        }
                    }
                    else
                    {
                        string thongBao = dtPermission.Rows[0]["ThongBao"].ToString();
                        MessageBox.Show(thongBao, "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kiểm tra quyền sửa:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteBenhNhan(int maBN)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa bệnh nhân này?\nThao tác này sẽ đánh dấu bệnh nhân là 'Ngừng hoạt động'.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DataTable dtResult = BenhNhanBLL.XoaMem(maBN);

                    if (dtResult.Rows.Count > 0)
                    {
                        int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                        string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                        if (ketQua == 1)
                        {
                            MessageBox.Show(thongBao, "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadBenhNhan();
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
                    MessageBox.Show($"Lỗi khi xóa bệnh nhân:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RestoreBenhNhan(int maBN)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn khôi phục bệnh nhân này?",
                "Xác nhận khôi phục",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DataTable dtResult = BenhNhanBLL.KhoiPhuc(maBN);

                    if (dtResult.Rows.Count > 0)
                    {
                        int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                        string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                        if (ketQua == 1)
                        {
                            MessageBox.Show(thongBao, "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadBenhNhan();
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
                    MessageBox.Show($"Lỗi khi khôi phục bệnh nhân:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Tab Bác Sĩ

        private DataTable dtBacSi;
        private bool isBacSiFilteringEnabled = false;

        private void InitializeBacSiTab()
        {
            // Initialize filters
            cbFilterChuyenKhoa.Items.Clear();
            cbFilterChuyenKhoa.Items.Add("Tất cả");
            
            // Load ChuyenKhoa list
            try
            {
                DataTable dtChuyenKhoa = NhanVienBLL.GetAllChuyenKhoa();
                foreach (DataRow row in dtChuyenKhoa.Rows)
                {
                    cbFilterChuyenKhoa.Items.Add(row["TenCK"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách chuyên khoa:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            cbFilterChuyenKhoa.SelectedIndex = 0;
            cbFilterLoaiBacSi.SelectedIndex = 0;
            cbFilterGioiTinhBacSi.SelectedIndex = 0;
            cbFilterTrangThaiBacSi.SelectedIndex = 0;
            
            isBacSiFilteringEnabled = true;
            
            // Configure DataGridView
            ConfigureBacSiDataGridView();
            
            // Wire up events
            btnThemBacSi.Click += btnThemBacSi_Click;
            txtTimBacSi.Enter += txtTimBacSi_Enter;
            txtTimBacSi.Leave += txtTimBacSi_Leave;
            txtTimBacSi.TextChanged += txtTimBacSi_TextChanged;
            cbFilterChuyenKhoa.SelectedIndexChanged += ApplyBacSiFilter;
            cbFilterLoaiBacSi.SelectedIndexChanged += ApplyBacSiFilter;
            cbFilterGioiTinhBacSi.SelectedIndexChanged += ApplyBacSiFilter;
            cbFilterTrangThaiBacSi.SelectedIndexChanged += ApplyBacSiFilter;
            btnResetFilterBacSi.Click += btnResetFilterBacSi_Click;
            dgvBacSi.CellContentClick += dgvBacSi_CellContentClick;
            
            // Load data
            LoadBacSi();
        }

        private void ConfigureBacSiDataGridView()
        {
            dgvBacSi.AutoGenerateColumns = false;
            dgvBacSi.AllowUserToAddRows = false;
            dgvBacSi.AllowUserToDeleteRows = false;
            dgvBacSi.ReadOnly = true;
            dgvBacSi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBacSi.MultiSelect = false;
            dgvBacSi.RowHeadersVisible = false;
            dgvBacSi.BackgroundColor = Color.White;
            dgvBacSi.BorderStyle = BorderStyle.None;
            dgvBacSi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBacSi.GridColor = Color.FromArgb(240, 242, 245);
            dgvBacSi.RowTemplate.Height = 44;
            
            // Column header style
            dgvBacSi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvBacSi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBacSi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvBacSi.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvBacSi.ColumnHeadersHeight = 40;
            dgvBacSi.EnableHeadersVisualStyles = false;
            
            // Row style
            dgvBacSi.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvBacSi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvBacSi.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvBacSi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Define columns
            dgvBacSi.Columns.Clear();
            
            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaBS",
                HeaderText = "Mã BS",
                DataPropertyName = "MaBS",
                Width = 80
            });
            
            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenBS",
                HeaderText = "Họ tên",
                DataPropertyName = "TenBS",
                Width = 180
            });
            
            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ChuyenKhoa",
                HeaderText = "Chuyên khoa",
                DataPropertyName = "ChuyenKhoa",
                Width = 150
            });
            
            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LoaiBacSi",
                HeaderText = "Loại BS",
                DataPropertyName = "LoaiBacSi",
                Width = 120
            });
            
            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoPhong",
                HeaderText = "Phòng",
                DataPropertyName = "SoPhong",
                Width = 80
            });
            
            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GioiTinh",
                HeaderText = "Giới tính",
                DataPropertyName = "GioiTinh",
                Width = 80
            });
            
            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoDienThoai",
                HeaderText = "SĐT",
                DataPropertyName = "SoDienThoai",
                Width = 120
            });
            
            dgvBacSi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "TrangThai",
                Width = 120
            });
            
            // Action buttons column
            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn
            {
                Name = "Actions",
                HeaderText = "Hành động",
                Text = "...",
                UseColumnTextForButtonValue = false,
                Width = 120
            };
            dgvBacSi.Columns.Add(btnColumn);
        }

        private void LoadBacSi()
        {
            try
            {
                // Get filter values
                int? maCK = null;
                if (cbFilterChuyenKhoa.SelectedIndex > 0)
                {
                    // Get MaCK from ChuyenKhoa name
                    DataTable dtCK = NhanVienBLL.GetAllChuyenKhoa();
                    string selectedCK = cbFilterChuyenKhoa.SelectedItem.ToString();
                    foreach (DataRow row in dtCK.Rows)
                    {
                        if (row["TenCK"].ToString() == selectedCK)
                        {
                            maCK = Convert.ToInt32(row["MaCK"]);
                            break;
                        }
                    }
                }
                
                string loaiBacSi = cbFilterLoaiBacSi.SelectedIndex == 0 ? null : cbFilterLoaiBacSi.Text;
                string gioiTinh = cbFilterGioiTinhBacSi.SelectedIndex == 0 ? null : cbFilterGioiTinhBacSi.Text;
                string trangThai = cbFilterTrangThaiBacSi.SelectedIndex == 0 ? null : cbFilterTrangThaiBacSi.Text;

                // Call stored procedure
                dtBacSi = NhanVienBLL.GetAllBacSi(maCK, loaiBacSi, gioiTinh, trangThai);

                dgvBacSi.DataSource = dtBacSi;
                
                // Apply row styling based on status
                ApplyBacSiRowStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách bác sĩ:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyBacSiRowStyling()
        {
            foreach (DataGridViewRow row in dgvBacSi.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    
                    if (trangThai == "Ngừng hoạt động")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                        row.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                    }
                }
            }
        }

        private void ApplyBacSiFilter(object sender, EventArgs e)
        {
            if (isBacSiFilteringEnabled)
            {
                LoadBacSi();
            }
        }

        private void btnResetFilterBacSi_Click(object sender, EventArgs e)
        {
            isBacSiFilteringEnabled = false;
            
            cbFilterChuyenKhoa.SelectedIndex = 0;
            cbFilterLoaiBacSi.SelectedIndex = 0;
            cbFilterGioiTinhBacSi.SelectedIndex = 0;
            cbFilterTrangThaiBacSi.SelectedIndex = 0;
            
            isBacSiFilteringEnabled = true;
            LoadBacSi();
        }

        private void txtTimBacSi_Enter(object sender, EventArgs e)
        {
            if (txtTimBacSi.Text == "🔍 Tìm theo tên, SĐT...")
            {
                txtTimBacSi.Text = "";
                txtTimBacSi.ForeColor = Color.Black;
            }
        }

        private void txtTimBacSi_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimBacSi.Text))
            {
                txtTimBacSi.Text = "🔍 Tìm theo tên, SĐT...";
                txtTimBacSi.ForeColor = Color.Gray;
            }
        }

        private void txtTimBacSi_TextChanged(object sender, EventArgs e)
        {
            if (txtTimBacSi.Text == "🔍 Tìm theo tên, SĐT..." || string.IsNullOrWhiteSpace(txtTimBacSi.Text))
            {
                if (dtBacSi != null)
                {
                    (dgvBacSi.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                return;
            }

            try
            {
                string searchText = txtTimBacSi.Text.Trim();
                if (dtBacSi != null)
                {
                    string filter = $"TenBS LIKE '%{searchText}%' OR SoDienThoai LIKE '%{searchText}%'";
                    (dgvBacSi.DataSource as DataTable).DefaultView.RowFilter = filter;
                }
            }
            catch (Exception)
            {
                // Ignore filter errors
            }
        }

        private void btnThemBacSi_Click(object sender, EventArgs e)
        {
            using (Dialogs.dlgBacSi dialog = new Dialogs.dlgBacSi())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadBacSi();
                }
            }
        }

        private void dgvBacSi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Check if clicked on Actions column
            if (dgvBacSi.Columns[e.ColumnIndex].Name == "Actions")
            {
                DataGridViewRow row = dgvBacSi.Rows[e.RowIndex];
                string maBS = row.Cells["MaBS"].Value.ToString();
                string trangThai = row.Cells["TrangThai"].Value.ToString();
                
                // Show context menu with actions
                ShowBacSiActionMenu(maBS, trangThai, dgvBacSi.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false));
            }
        }

        private void ShowBacSiActionMenu(string maBS, string trangThai, Rectangle cellRect)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            
            // View action
            ToolStripMenuItem itemView = new ToolStripMenuItem("👁 Xem");
            itemView.Click += (s, e) => ViewBacSi(maBS);
            menu.Items.Add(itemView);
            
            if (trangThai == "Hoạt động")
            {
                // Edit action
                ToolStripMenuItem itemEdit = new ToolStripMenuItem("✏️ Sửa");
                itemEdit.Click += (s, e) => EditBacSi(maBS);
                menu.Items.Add(itemEdit);
                
                // Delete action - only for Quản lý
                if (SessionManager.VaiTro == "QuanLy")
                {
                    ToolStripMenuItem itemDelete = new ToolStripMenuItem("🗑️ Xóa");
                    itemDelete.Click += (s, e) => DeleteBacSi(maBS);
                    menu.Items.Add(itemDelete);
                }
            }
            else
            {
                // Restore action - only for Quản lý
                if (SessionManager.VaiTro == "QuanLy")
                {
                    ToolStripMenuItem itemRestore = new ToolStripMenuItem("↩️ Khôi phục");
                    itemRestore.Click += (s, e) => RestoreBacSi(maBS);
                    menu.Items.Add(itemRestore);
                }
            }
            
            menu.Show(dgvBacSi, cellRect.Location);
        }

        private void ViewBacSi(string maBS)
        {
            try
            {
                // Get doctor details
                DataRow row = GetBacSiRow(maBS);
                if (row == null) return;

                string message = $"Thông tin bác sĩ:\n\n" +
                    $"Mã BS: {row["MaBS"]}\n" +
                    $"Họ tên: {row["TenBS"]}\n" +
                    $"Chuyên khoa: {row["ChuyenKhoa"]}\n" +
                    $"Loại bác sĩ: {row["LoaiBacSi"]}\n" +
                    $"Phòng: {row["SoPhong"]}\n" +
                    $"Giới tính: {row["GioiTinh"]}\n" +
                    $"SĐT: {row["SoDienThoai"]}\n" +
                    $"Trạng thái: {row["TrangThai"]}\n" +
                    $"Tên đăng nhập: {row["TenDangNhap"]}";

                MessageBox.Show(message, "Thông Tin Bác Sĩ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem thông tin bác sĩ:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataRow GetBacSiRow(string maBS)
        {
            foreach (DataGridViewRow row in dgvBacSi.Rows)
            {
                if (row.Cells["MaBS"].Value.ToString() == maBS)
                {
                    DataRowView drv = row.DataBoundItem as DataRowView;
                    return drv?.Row;
                }
            }
            return null;
        }

        private void EditBacSi(string maBS)
        {
            try
            {
                using (Dialogs.dlgBacSi dialog = new Dialogs.dlgBacSi(maBS))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        LoadBacSi();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa thông tin bác sĩ:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteBacSi(string maBS)
        {
            DataRow row = GetBacSiRow(maBS);
            if (row == null) return;
            
            string tenBS = row["TenBS"].ToString();
            
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa bác sĩ {tenBS}?\nTài khoản sẽ bị vô hiệu hóa.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DataTable dtResult = NhanVienBLL.XoaMemBacSi(maBS);

                    if (dtResult.Rows.Count > 0)
                    {
                        int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                        string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                        if (ketQua == 1)
                        {
                            MessageBox.Show(thongBao, "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadBacSi();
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
                    MessageBox.Show($"Lỗi khi xóa bác sĩ:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RestoreBacSi(string maBS)
        {
            DataRow row = GetBacSiRow(maBS);
            if (row == null) return;
            
            string tenBS = row["TenBS"].ToString();
            
            DialogResult result = MessageBox.Show(
                $"Bạn có muốn khôi phục bác sĩ {tenBS}?",
                "Xác nhận khôi phục",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DataTable dtResult = NhanVienBLL.KhoiPhucBacSi(maBS);

                    if (dtResult.Rows.Count > 0)
                    {
                        int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                        string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                        if (ketQua == 1)
                        {
                            MessageBox.Show(thongBao, "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadBacSi();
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
                    MessageBox.Show($"Lỗi khi khôi phục bác sĩ:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Tab Lễ Tân

        private DataTable dtLeTan;
        private bool isLeTanFilteringEnabled = false;

        private void InitializeLeTanTab()
        {
            // Initialize filters
            cbFilterTrangThaiLeTan.SelectedIndex = 0;
            
            isLeTanFilteringEnabled = true;
            
            // Configure DataGridView
            ConfigureLeTanDataGridView();
            
            // Wire up events
            btnThemLeTan.Click += btnThemLeTan_Click;
            txtTimLeTan.Enter += txtTimLeTan_Enter;
            txtTimLeTan.Leave += txtTimLeTan_Leave;
            txtTimLeTan.TextChanged += txtTimLeTan_TextChanged;
            cbFilterTrangThaiLeTan.SelectedIndexChanged += ApplyLeTanFilter;
            btnResetFilterLeTan.Click += btnResetFilterLeTan_Click;
            dgvLeTan.CellContentClick += dgvLeTan_CellContentClick;
            
            // Load data
            LoadLeTan();
        }

        private void ConfigureLeTanDataGridView()
        {
            dgvLeTan.AutoGenerateColumns = false;
            dgvLeTan.AllowUserToAddRows = false;
            dgvLeTan.AllowUserToDeleteRows = false;
            dgvLeTan.ReadOnly = true;
            dgvLeTan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeTan.MultiSelect = false;
            dgvLeTan.RowHeadersVisible = false;
            dgvLeTan.BackgroundColor = Color.White;
            dgvLeTan.BorderStyle = BorderStyle.None;
            dgvLeTan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLeTan.GridColor = Color.FromArgb(240, 242, 245);
            dgvLeTan.RowTemplate.Height = 44;
            
            // Column header style
            dgvLeTan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvLeTan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLeTan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvLeTan.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvLeTan.ColumnHeadersHeight = 40;
            dgvLeTan.EnableHeadersVisualStyles = false;
            
            // Row style
            dgvLeTan.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvLeTan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvLeTan.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvLeTan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Define columns
            dgvLeTan.Columns.Clear();
            
            dgvLeTan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaLT",
                HeaderText = "Mã LT",
                DataPropertyName = "MaLT",
                Width = 80
            });
            
            dgvLeTan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenLT",
                HeaderText = "Họ tên",
                DataPropertyName = "TenLT",
                Width = 250
            });
            
            dgvLeTan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoDienThoai",
                HeaderText = "SĐT",
                DataPropertyName = "SoDienThoai",
                Width = 150
            });
            
            dgvLeTan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "TrangThai",
                Width = 120
            });
            
            // Action buttons column
            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn
            {
                Name = "Actions",
                HeaderText = "Hành động",
                Text = "...",
                UseColumnTextForButtonValue = false,
                Width = 120
            };
            dgvLeTan.Columns.Add(btnColumn);
        }

        private void LoadLeTan()
        {
            try
            {
                // Get filter values
                string trangThai = cbFilterTrangThaiLeTan.SelectedIndex == 0 ? null : cbFilterTrangThaiLeTan.Text;

                // Call stored procedure
                dtLeTan = NhanVienBLL.GetAllLeTan(trangThai);

                dgvLeTan.DataSource = dtLeTan;
                
                // Apply row styling based on status
                ApplyLeTanRowStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách lễ tân:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyLeTanRowStyling()
        {
            foreach (DataGridViewRow row in dgvLeTan.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    
                    if (trangThai == "Ngừng hoạt động")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                        row.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                    }
                }
            }
        }

        private void ApplyLeTanFilter(object sender, EventArgs e)
        {
            if (isLeTanFilteringEnabled)
            {
                LoadLeTan();
            }
        }

        private void btnResetFilterLeTan_Click(object sender, EventArgs e)
        {
            isLeTanFilteringEnabled = false;
            
            cbFilterTrangThaiLeTan.SelectedIndex = 0;
            
            isLeTanFilteringEnabled = true;
            LoadLeTan();
        }

        private void txtTimLeTan_Enter(object sender, EventArgs e)
        {
            if (txtTimLeTan.Text == "🔍 Tìm theo tên, SĐT...")
            {
                txtTimLeTan.Text = "";
                txtTimLeTan.ForeColor = Color.Black;
            }
        }

        private void txtTimLeTan_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimLeTan.Text))
            {
                txtTimLeTan.Text = "🔍 Tìm theo tên, SĐT...";
                txtTimLeTan.ForeColor = Color.Gray;
            }
        }

        private void txtTimLeTan_TextChanged(object sender, EventArgs e)
        {
            if (txtTimLeTan.Text == "🔍 Tìm theo tên, SĐT..." || string.IsNullOrWhiteSpace(txtTimLeTan.Text))
            {
                if (dtLeTan != null)
                {
                    (dgvLeTan.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                return;
            }

            try
            {
                string searchText = txtTimLeTan.Text.Trim();
                if (dtLeTan != null)
                {
                    string filter = $"TenLT LIKE '%{searchText}%' OR SoDienThoai LIKE '%{searchText}%'";
                    (dgvLeTan.DataSource as DataTable).DefaultView.RowFilter = filter;
                }
            }
            catch (Exception)
            {
                // Ignore filter errors
            }
        }

        private void btnThemLeTan_Click(object sender, EventArgs e)
        {
            using (Dialogs.dlgLeTan dialog = new Dialogs.dlgLeTan())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadLeTan();
                }
            }
        }

        private void dgvLeTan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Check if clicked on Actions column
            if (dgvLeTan.Columns[e.ColumnIndex].Name == "Actions")
            {
                DataGridViewRow row = dgvLeTan.Rows[e.RowIndex];
                string maLT = row.Cells["MaLT"].Value.ToString();
                string trangThai = row.Cells["TrangThai"].Value.ToString();
                
                // Show context menu with actions
                ShowLeTanActionMenu(maLT, trangThai, dgvLeTan.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false));
            }
        }

        private void ShowLeTanActionMenu(string maLT, string trangThai, Rectangle cellRect)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            
            // View action
            ToolStripMenuItem itemView = new ToolStripMenuItem("👁 Xem");
            itemView.Click += (s, e) => ViewLeTan(maLT);
            menu.Items.Add(itemView);
            
            if (trangThai == "Hoạt động")
            {
                // Edit action
                ToolStripMenuItem itemEdit = new ToolStripMenuItem("✏️ Sửa");
                itemEdit.Click += (s, e) => EditLeTan(maLT);
                menu.Items.Add(itemEdit);
                
                // Delete action - only for Quản lý
                if (SessionManager.VaiTro == "QuanLy")
                {
                    ToolStripMenuItem itemDelete = new ToolStripMenuItem("🗑️ Xóa");
                    itemDelete.Click += (s, e) => DeleteLeTan(maLT);
                    menu.Items.Add(itemDelete);
                }
            }
            else
            {
                // Restore action - only for Quản lý
                if (SessionManager.VaiTro == "QuanLy")
                {
                    ToolStripMenuItem itemRestore = new ToolStripMenuItem("↩️ Khôi phục");
                    itemRestore.Click += (s, e) => RestoreLeTan(maLT);
                    menu.Items.Add(itemRestore);
                }
            }
            
            menu.Show(dgvLeTan, cellRect.Location);
        }

        private void ViewLeTan(string maLT)
        {
            try
            {
                // Get receptionist details
                DataRow row = GetLeTanRow(maLT);
                if (row == null) return;

                string message = $"Thông tin lễ tân:\n\n" +
                    $"Mã LT: {row["MaLT"]}\n" +
                    $"Họ tên: {row["TenLT"]}\n" +
                    $"SĐT: {row["SoDienThoai"]}\n" +
                    $"Trạng thái: {row["TrangThai"]}\n" +
                    $"Tên đăng nhập: {row["TenDangNhap"]}";

                MessageBox.Show(message, "Thông Tin Lễ Tân",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem thông tin lễ tân:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataRow GetLeTanRow(string maLT)
        {
            foreach (DataGridViewRow row in dgvLeTan.Rows)
            {
                if (row.Cells["MaLT"].Value.ToString() == maLT)
                {
                    DataRowView drv = row.DataBoundItem as DataRowView;
                    return drv?.Row;
                }
            }
            return null;
        }

        private void EditLeTan(string maLT)
        {
            try
            {
                using (Dialogs.dlgLeTan dialog = new Dialogs.dlgLeTan(maLT))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        LoadLeTan();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa thông tin lễ tân:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteLeTan(string maLT)
        {
            DataRow row = GetLeTanRow(maLT);
            if (row == null) return;
            
            string tenLT = row["TenLT"].ToString();
            
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa lễ tân {tenLT}?\nTài khoản sẽ bị vô hiệu hóa.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DataTable dtResult = NhanVienBLL.XoaMemLeTan(maLT);

                    if (dtResult.Rows.Count > 0)
                    {
                        int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                        string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                        if (ketQua == 1)
                        {
                            MessageBox.Show(thongBao, "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadLeTan();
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
                    MessageBox.Show($"Lỗi khi xóa lễ tân:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RestoreLeTan(string maLT)
        {
            DataRow row = GetLeTanRow(maLT);
            if (row == null) return;
            
            string tenLT = row["TenLT"].ToString();
            
            DialogResult result = MessageBox.Show(
                $"Bạn có muốn khôi phục lễ tân {tenLT}?",
                "Xác nhận khôi phục",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DataTable dtResult = NhanVienBLL.KhoiPhucLeTan(maLT);

                    if (dtResult.Rows.Count > 0)
                    {
                        int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                        string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                        if (ketQua == 1)
                        {
                            MessageBox.Show(thongBao, "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadLeTan();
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
                    MessageBox.Show($"Lỗi khi khôi phục lễ tân:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Tab Quản Lý

        private DataTable dtQuanLy;
        private bool isQuanLyFilteringEnabled = false;

        private void InitializeQuanLyTab()
        {
            // Initialize filters
            cbFilterTrangThaiQuanLy.SelectedIndex = 0;
            
            isQuanLyFilteringEnabled = true;
            
            // Configure DataGridView
            ConfigureQuanLyDataGridView();
            
            // Wire up events
            btnThemQuanLy.Click += btnThemQuanLy_Click;
            txtTimQuanLy.Enter += txtTimQuanLy_Enter;
            txtTimQuanLy.Leave += txtTimQuanLy_Leave;
            txtTimQuanLy.TextChanged += txtTimQuanLy_TextChanged;
            cbFilterTrangThaiQuanLy.SelectedIndexChanged += ApplyQuanLyFilter;
            btnResetFilterQuanLy.Click += btnResetFilterQuanLy_Click;
            dgvQuanLy.CellContentClick += dgvQuanLy_CellContentClick;
            
            // Load data
            LoadQuanLy();
        }

        private void ConfigureQuanLyDataGridView()
        {
            dgvQuanLy.AutoGenerateColumns = false;
            dgvQuanLy.AllowUserToAddRows = false;
            dgvQuanLy.AllowUserToDeleteRows = false;
            dgvQuanLy.ReadOnly = true;
            dgvQuanLy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQuanLy.MultiSelect = false;
            dgvQuanLy.RowHeadersVisible = false;
            dgvQuanLy.BackgroundColor = Color.White;
            dgvQuanLy.BorderStyle = BorderStyle.None;
            dgvQuanLy.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvQuanLy.GridColor = Color.FromArgb(240, 242, 245);
            dgvQuanLy.RowTemplate.Height = 44;
            
            // Column header style
            dgvQuanLy.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvQuanLy.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvQuanLy.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvQuanLy.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvQuanLy.ColumnHeadersHeight = 40;
            dgvQuanLy.EnableHeadersVisualStyles = false;
            
            // Row style
            dgvQuanLy.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvQuanLy.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvQuanLy.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvQuanLy.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Define columns
            dgvQuanLy.Columns.Clear();
            
            dgvQuanLy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaQL",
                HeaderText = "Mã QL",
                DataPropertyName = "MaQL",
                Width = 80
            });
            
            dgvQuanLy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenQL",
                HeaderText = "Họ tên",
                DataPropertyName = "TenQL",
                Width = 250
            });
            
            dgvQuanLy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoDienThoai",
                HeaderText = "SĐT",
                DataPropertyName = "SoDienThoai",
                Width = 150
            });
            
            dgvQuanLy.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "TrangThai",
                Width = 120
            });
            
            // Action buttons column
            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn
            {
                Name = "Actions",
                HeaderText = "Hành động",
                Text = "...",
                UseColumnTextForButtonValue = false,
                Width = 120
            };
            dgvQuanLy.Columns.Add(btnColumn);
        }

        private void LoadQuanLy()
        {
            try
            {
                // Get filter values
                string trangThai = cbFilterTrangThaiQuanLy.SelectedIndex == 0 ? null : cbFilterTrangThaiQuanLy.Text;

                // Call stored procedure
                dtQuanLy = NhanVienBLL.GetAllQuanLy(trangThai);

                dgvQuanLy.DataSource = dtQuanLy;
                
                // Apply row styling based on status
                ApplyQuanLyRowStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách quản lý:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyQuanLyRowStyling()
        {
            foreach (DataGridViewRow row in dgvQuanLy.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    
                    if (trangThai == "Bị khóa")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                        row.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                    }
                }
            }
        }

        private void ApplyQuanLyFilter(object sender, EventArgs e)
        {
            if (isQuanLyFilteringEnabled)
            {
                LoadQuanLy();
            }
        }

        private void btnResetFilterQuanLy_Click(object sender, EventArgs e)
        {
            isQuanLyFilteringEnabled = false;
            
            cbFilterTrangThaiQuanLy.SelectedIndex = 0;
            
            isQuanLyFilteringEnabled = true;
            LoadQuanLy();
        }

        private void txtTimQuanLy_Enter(object sender, EventArgs e)
        {
            if (txtTimQuanLy.Text == "🔍 Tìm theo tên, SĐT...")
            {
                txtTimQuanLy.Text = "";
                txtTimQuanLy.ForeColor = Color.Black;
            }
        }

        private void txtTimQuanLy_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimQuanLy.Text))
            {
                txtTimQuanLy.Text = "🔍 Tìm theo tên, SĐT...";
                txtTimQuanLy.ForeColor = Color.Gray;
            }
        }

        private void txtTimQuanLy_TextChanged(object sender, EventArgs e)
        {
            if (txtTimQuanLy.Text == "🔍 Tìm theo tên, SĐT..." || string.IsNullOrWhiteSpace(txtTimQuanLy.Text))
            {
                if (dtQuanLy != null)
                {
                    (dgvQuanLy.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                return;
            }

            try
            {
                string searchText = txtTimQuanLy.Text.Trim();
                if (dtQuanLy != null)
                {
                    string filter = $"TenQL LIKE '%{searchText}%' OR SoDienThoai LIKE '%{searchText}%'";
                    (dgvQuanLy.DataSource as DataTable).DefaultView.RowFilter = filter;
                }
            }
            catch (Exception)
            {
                // Ignore filter errors
            }
        }

        private void btnThemQuanLy_Click(object sender, EventArgs e)
        {
            using (Dialogs.dlgQuanLy dialog = new Dialogs.dlgQuanLy())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadQuanLy();
                }
            }
        }

        private void dgvQuanLy_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Check if clicked on Actions column
            if (dgvQuanLy.Columns[e.ColumnIndex].Name == "Actions")
            {
                DataGridViewRow row = dgvQuanLy.Rows[e.RowIndex];
                string maQL = row.Cells["MaQL"].Value.ToString();
                string trangThai = row.Cells["TrangThai"].Value.ToString();
                
                // Show context menu with actions
                ShowQuanLyActionMenu(maQL, trangThai, dgvQuanLy.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false));
            }
        }

        private void ShowQuanLyActionMenu(string maQL, string trangThai, Rectangle cellRect)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            
            // View action
            ToolStripMenuItem itemView = new ToolStripMenuItem("👁 Xem");
            itemView.Click += (s, e) => ViewQuanLy(maQL);
            menu.Items.Add(itemView);
            
            // Check if this is the current logged-in manager
            bool isCurrentUser = IsCurrentQuanLy(maQL);
            
            if (trangThai == "Bị khóa")
            {
                // Unlock action - only for other managers
                if (!isCurrentUser)
                {
                    ToolStripMenuItem itemUnlock = new ToolStripMenuItem("🔓 Mở khóa");
                    itemUnlock.Click += (s, e) => UnlockQuanLy(maQL);
                    menu.Items.Add(itemUnlock);
                }
            }
            
            menu.Show(dgvQuanLy, cellRect.Location);
        }

        private bool IsCurrentQuanLy(string maQL)
        {
            try
            {
                // Get current user's MaQL from TaiKhoan
                DataTable dtProfile = AuthBLL.GetProfile(SessionManager.MaTK);
                
                if (dtProfile.Rows.Count > 0 && dtProfile.Rows[0]["VaiTro"].ToString() == "QuanLy")
                {
                    string currentMaQL = dtProfile.Rows[0]["MaNV"].ToString();
                    return currentMaQL == maQL;
                }
            }
            catch
            {
                // If error, assume not current user for safety
            }
            
            return false;
        }

        private void ViewQuanLy(string maQL)
        {
            try
            {
                // Get manager details
                DataRow row = GetQuanLyRow(maQL);
                if (row == null) return;

                string message = $"Thông tin quản lý:\n\n" +
                    $"Mã QL: {row["MaQL"]}\n" +
                    $"Họ tên: {row["TenQL"]}\n" +
                    $"SĐT: {row["SoDienThoai"]}\n" +
                    $"Trạng thái: {row["TrangThai"]}\n" +
                    $"Tên đăng nhập: {row["TenDangNhap"]}";

                MessageBox.Show(message, "Thông Tin Quản Lý",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem thông tin quản lý:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataRow GetQuanLyRow(string maQL)
        {
            foreach (DataGridViewRow row in dgvQuanLy.Rows)
            {
                if (row.Cells["MaQL"].Value.ToString() == maQL)
                {
                    DataRowView drv = row.DataBoundItem as DataRowView;
                    return drv?.Row;
                }
            }
            return null;
        }

        private void UnlockQuanLy(string maQL)
        {
            DataRow row = GetQuanLyRow(maQL);
            if (row == null) return;
            
            string tenQL = row["TenQL"].ToString();
            
            // Get MaTK from the row
            int maTK = Convert.ToInt32(row["MaTK"]);
            
            DialogResult result = MessageBox.Show(
                $"Bạn có muốn mở khóa tài khoản quản lý {tenQL}?",
                "Xác nhận mở khóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DataTable dtResult = AuthBLL.MoKhoaTaiKhoan(maTK);

                    if (dtResult.Rows.Count > 0)
                    {
                        int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                        string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                        if (ketQua == 1)
                        {
                            MessageBox.Show(thongBao, "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadQuanLy();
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
                    MessageBox.Show($"Lỗi khi mở khóa tài khoản:\n{ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion
    }
}
