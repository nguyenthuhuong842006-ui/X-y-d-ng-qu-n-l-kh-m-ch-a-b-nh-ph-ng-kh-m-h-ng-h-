// =============================================
// Tab 2B Implementation - BS Chuẩn Đoán
// Chỉ Định & Theo Dõi Chuyên Khoa
// This is a partial class file for frmPhieuKham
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
        #region Tab 2B - Private Fields

        private Panel pnlTab2B;
        private Panel pnlTab2B_ChuanDoan;
        private Panel pnlTab2B_ChiDinh;
        private Panel pnlTab2B_TheoDoi;
        
        // Section 1: Initial Diagnosis
        private Label lblChuanDoanBanDau;
        private Label lblTrieuChungCD_Label;
        private TextBox txtTrieuChungCD;
        private Label lblGhiChuCD_Label;
        private TextBox txtGhiChuCD;
        private Controls.RoundedButton btnLuuChuanDoan;
        
        // Section 2: Specialist Assignment
        private Label lblChiDinhCK;
        private Label lblChuyenKhoa_Label;
        private ComboBox cbChuyenKhoa;
        private RadioButton rdoThuCong;
        private RadioButton rdoTuDong;
        private Label lblBacSi_Label;
        private ComboBox cbBacSi;
        private Label lblBacSiDuocChon;
        private Controls.RoundedButton btnThemChiDinh;
        
        // Section 3: Tracking Table
        private Label lblTheoDoiTrangThai;
        private DataGridView dgvTheoDoiCK;

        #endregion

        #region Tab 2B - Initialize UI

        private void InitializeTab2B()
        {
            // Create main container for Tab 2B
            pnlTab2B = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20),
                Visible = false // Will be shown only for BS Chuẩn Đoán
            };

            // Add to tabKhamBenh
            tabKhamBenh.Controls.Add(pnlTab2B);
            pnlTab2B.BringToFront();

            // Initialize 3 sections
            InitializeTab2B_Section1_ChuanDoan();
            InitializeTab2B_Section2_ChiDinh();
            InitializeTab2B_Section3_TheoDoi();
        }

        private void InitializeTab2B_Section1_ChuanDoan()
        {
            // Section 1: Initial Diagnosis (Top)
            pnlTab2B_ChuanDoan = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(1146, 180),
                BackColor = Color.FromArgb(249, 250, 251),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblChuanDoanBanDau = new Label
            {
                Text = "CHUẨN ĐOÁN BAN ĐẦU",
                Location = new Point(15, 10),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 156, 219)
            };

            lblTrieuChungCD_Label = new Label
            {
                Text = "Triệu chứng:",
                Location = new Point(15, 45),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            txtTrieuChungCD = new TextBox
            {
                Location = new Point(15, 70),
                Size = new Size(1100, 40),
                Multiline = true,
                Font = new Font("Segoe UI", 10F),
                MaxLength = 500,
                ScrollBars = ScrollBars.Vertical
            };

            lblGhiChuCD_Label = new Label
            {
                Text = "Ghi chú:",
                Location = new Point(15, 115),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            txtGhiChuCD = new TextBox
            {
                Location = new Point(15, 140),
                Size = new Size(900, 30),
                Font = new Font("Segoe UI", 10F),
                MaxLength = 500
            };

            btnLuuChuanDoan = new Controls.RoundedButton
            {
                Text = "💾 Lưu chuẩn đoán",
                Location = new Point(925, 135),
                Size = new Size(190, 36),
                BackColor = Color.FromArgb(45, 156, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                BorderRadius = 6
            };
            btnLuuChuanDoan.Click += btnLuuChuanDoan_Click;

            pnlTab2B_ChuanDoan.Controls.AddRange(new Control[] {
                lblChuanDoanBanDau, lblTrieuChungCD_Label, txtTrieuChungCD,
                lblGhiChuCD_Label, txtGhiChuCD, btnLuuChuanDoan
            });

            pnlTab2B.Controls.Add(pnlTab2B_ChuanDoan);
        }

        private void InitializeTab2B_Section2_ChiDinh()
        {
            // Section 2: Specialist Assignment (Middle)
            pnlTab2B_ChiDinh = new Panel
            {
                Location = new Point(20, 210),
                Size = new Size(1146, 150),
                BackColor = Color.FromArgb(249, 250, 251),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblChiDinhCK = new Label
            {
                Text = "CHỈ ĐỊNH CHUYÊN KHOA",
                Location = new Point(15, 10),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 156, 219)
            };

            lblChuyenKhoa_Label = new Label
            {
                Text = "Chuyên khoa:",
                Location = new Point(15, 45),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            cbChuyenKhoa = new ComboBox
            {
                Location = new Point(140, 43),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbChuyenKhoa.SelectedIndexChanged += cbChuyenKhoa_SelectedIndexChanged;

            rdoThuCong = new RadioButton
            {
                Text = "Thủ công",
                Location = new Point(15, 80),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10F),
                Checked = true
            };
            rdoThuCong.CheckedChanged += rdoThuCong_CheckedChanged;

            lblBacSi_Label = new Label
            {
                Text = "Bác sĩ:",
                Location = new Point(120, 82),
                Size = new Size(60, 20),
                Font = new Font("Segoe UI", 10F)
            };

            cbBacSi = new ComboBox
            {
                Location = new Point(180, 80),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            rdoTuDong = new RadioButton
            {
                Text = "Tự động (chọn BS ít lịch nhất)",
                Location = new Point(500, 80),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10F)
            };
            rdoTuDong.CheckedChanged += rdoTuDong_CheckedChanged;

            lblBacSiDuocChon = new Label
            {
                Text = "",
                Location = new Point(15, 110),
                Size = new Size(700, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = Color.FromArgb(34, 197, 94)
            };

            btnThemChiDinh = new Controls.RoundedButton
            {
                Text = "➕ Thêm chỉ định",
                Location = new Point(925, 75),
                Size = new Size(190, 36),
                BackColor = Color.FromArgb(5, 150, 105), // Emerald 600
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                BorderRadius = 6
            };
            btnThemChiDinh.Click += btnThemChiDinh_Click;

            pnlTab2B_ChiDinh.Controls.AddRange(new Control[] {
                lblChiDinhCK, lblChuyenKhoa_Label, cbChuyenKhoa,
                rdoThuCong, lblBacSi_Label, cbBacSi,
                rdoTuDong, lblBacSiDuocChon, btnThemChiDinh
            });

            pnlTab2B.Controls.Add(pnlTab2B_ChiDinh);

            // Initially disable assignment section
            pnlTab2B_ChiDinh.Enabled = false;
        }

        private void InitializeTab2B_Section3_TheoDoi()
        {
            // Section 3: Tracking Table (Bottom)
            pnlTab2B_TheoDoi = new Panel
            {
                Location = new Point(20, 370),
                Size = new Size(1146, 274),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTheoDoiTrangThai = new Label
            {
                Text = "THEO DÕI TRẠNG THÁI CHUYÊN KHOA",
                Location = new Point(15, 10),
                Size = new Size(400, 25),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 156, 219)
            };

            dgvTheoDoiCK = new DataGridView
            {
                Location = new Point(15, 45),
                Size = new Size(1116, 214),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = true, // CRITICAL FIX: Let DataGridView auto-generate columns from DataSource
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 44 }
            };

            // Configure DataGridView style
            dgvTheoDoiCK.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvTheoDoiCK.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTheoDoiCK.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvTheoDoiCK.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvTheoDoiCK.EnableHeadersVisualStyles = false;

            // NOTE: Columns will be auto-generated from DataSource
            // ConfigureTheoDoiCKColumns(); // REMOVED: Not needed with AutoGenerateColumns = true

            pnlTab2B_TheoDoi.Controls.AddRange(new Control[] {
                lblTheoDoiTrangThai, dgvTheoDoiCK
            });

            pnlTab2B.Controls.Add(pnlTab2B_TheoDoi);
        }

        private void ConfigureTheoDoiCKColumns()
        {
            dgvTheoDoiCK.Columns.Clear();

            // Hidden columns
            dgvTheoDoiCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaLich",
                DataPropertyName = "MaLich",
                Visible = false
            });

            dgvTheoDoiCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaPK",
                DataPropertyName = "MaPK",
                Visible = false
            });

            dgvTheoDoiCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaCK",
                DataPropertyName = "MaCK",
                Visible = false
            });

            // Visible columns
            dgvTheoDoiCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenCK",
                HeaderText = "Chuyên khoa",
                DataPropertyName = "TenCK",
                Width = 150
            });

            dgvTheoDoiCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenBS",
                HeaderText = "Bác sĩ",
                DataPropertyName = "TenBS",
                Width = 150
            });

            dgvTheoDoiCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NgayKham",
                HeaderText = "Ngày khám",
                DataPropertyName = "NgayKham",
                Width = 100
            });

            dgvTheoDoiCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Trạng thái",
                DataPropertyName = "TrangThai",
                Width = 120
            });

            dgvTheoDoiCK.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CapNhatLuc",
                HeaderText = "Cập nhật lúc",
                DataPropertyName = "CapNhatLuc",
                Width = 140
            });

            // Action buttons column
            DataGridViewButtonColumn colActions = new DataGridViewButtonColumn
            {
                Name = "Actions",
                HeaderText = "Hành động",
                Text = "...",
                UseColumnTextForButtonValue = false,
                Width = 200
            };
            dgvTheoDoiCK.Columns.Add(colActions);

            dgvTheoDoiCK.CellClick += dgvTheoDoiCK_CellClick;
            dgvTheoDoiCK.CellFormatting += dgvTheoDoiCK_CellFormatting;
        }

        #endregion

        #region Tab 2B - Show/Hide Logic

        private void ShowAppropriateTab2Panel()
        {
            if (SessionManager.IsBacSiChuyenKhoa)
            {
                // Show Tab 2A for Specialist Doctor
                pnlKhamBenh.Visible = true;
                if (pnlTab2B != null)
                    pnlTab2B.Visible = false;
                
                // Only specialist doctors can transfer patients (Requirement 17.1)
                btnChuyenPhong.Visible = true;
            }
            else if (SessionManager.IsBacSiChuanDoan)
            {
                // Show Tab 2B for Diagnostic Doctor
                pnlKhamBenh.Visible = false;
                if (pnlTab2B != null)
                    pnlTab2B.Visible = true;
                
                // Diagnostic doctors cannot transfer patients (Requirement 17.1)
                btnChuyenPhong.Visible = false;
            }
        }

        #endregion

        // Event handlers and business logic will be in the next part...
    }
}
