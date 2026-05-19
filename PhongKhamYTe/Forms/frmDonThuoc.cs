// =============================================
// frmDonThuoc — Form Kê Đơn Thuốc
// Receives MaPK (int) as constructor parameter.
// Requirements: 7.4, 7.5, 7.6, 7.7, 7.8
// Business Rules: BR-32, BR-33, BR-34, BR-35
// =============================================

using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PhongKhamYTe.BLL;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Forms
{
    public partial class frmDonThuoc : Form
    {
        // =============================================
        // Private fields
        // =============================================
        private readonly int _maPK;
        private int _maDon = -1; // Store MaDon after saving

        /// <summary>
        /// In-memory DataTable backing dgvDonThuoc.
        /// Columns: MaThuoc (int), TenThuoc, DonVi, SoLuong (int), LieuDung
        /// </summary>
        private DataTable _donThuocTable;

        /// <summary>
        /// Full catalogue loaded from sp_GetAllThuoc — used for real-time filtering.
        /// </summary>
        private DataTable _danhMucThuocFull;

        // =============================================
        // Constructor
        // =============================================

        /// <summary>
        /// Creates the prescription form for the given examination record.
        /// </summary>
        /// <param name="maPK">MaPK — primary key of PhieuKham</param>
        public frmDonThuoc(int maPK)
        {
            InitializeComponent();
            _maPK = maPK;
            InitializeDonThuocTable();
            ConfigureDanhMucThuocGrid();
            ConfigureDonThuocGrid();
        }

        // =============================================
        // Form Load
        // =============================================

        private void frmDonThuoc_Load(object sender, EventArgs e)
        {
            LoadPatientInfo();
            LoadDanhMucThuoc();
        }

        // =============================================
        // Initialization helpers
        // =============================================

        /// <summary>
        /// Creates the in-memory DataTable that backs dgvDonThuoc.
        /// </summary>
        private void InitializeDonThuocTable()
        {
            _donThuocTable = new DataTable();
            _donThuocTable.Columns.Add("MaThuoc", typeof(int));
            _donThuocTable.Columns.Add("TenThuoc", typeof(string));
            _donThuocTable.Columns.Add("DonVi", typeof(string));
            _donThuocTable.Columns.Add("SoLuong", typeof(int));
            _donThuocTable.Columns.Add("LieuDung", typeof(string));
        }

        /// <summary>
        /// Configures columns for the medicine catalogue grid.
        /// </summary>
        private void ConfigureDanhMucThuocGrid()
        {
            dgvDanhMucThuoc.AutoGenerateColumns = false;
            dgvDanhMucThuoc.AllowUserToAddRows = false;
            dgvDanhMucThuoc.AllowUserToDeleteRows = false;
            dgvDanhMucThuoc.ReadOnly = true;
            dgvDanhMucThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhMucThuoc.MultiSelect = false;
            dgvDanhMucThuoc.RowHeadersVisible = false;
            dgvDanhMucThuoc.BackgroundColor = Color.White;
            dgvDanhMucThuoc.BorderStyle = BorderStyle.None;
            dgvDanhMucThuoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDanhMucThuoc.GridColor = Color.FromArgb(240, 242, 245);
            dgvDanhMucThuoc.RowTemplate.Height = 36;

            // Header style
            dgvDanhMucThuoc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvDanhMucThuoc.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDanhMucThuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvDanhMucThuoc.ColumnHeadersHeight = 36;
            dgvDanhMucThuoc.EnableHeadersVisualStyles = false;
            dgvDanhMucThuoc.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvDanhMucThuoc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvDanhMucThuoc.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvDanhMucThuoc.Columns.Clear();

            // Hidden MaThuoc
            dgvDanhMucThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaThuoc",
                DataPropertyName = "MaThuoc",
                Visible = false
            });

            dgvDanhMucThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenThuoc",
                HeaderText = "Tên thuốc",
                DataPropertyName = "TenThuoc",
                Width = 250
            });

            dgvDanhMucThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonVi",
                HeaderText = "Đơn vị",
                DataPropertyName = "DonVi",
                Width = 100
            });

            dgvDanhMucThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NhaSanXuat",
                HeaderText = "Nhà sản xuất",
                DataPropertyName = "NhaSanXuat",
                Width = 200
            });
        }

        /// <summary>
        /// Configures columns for the prescription grid (dgvDonThuoc).
        /// Includes STT, TenThuoc, DonVi, SoLuong, LieuDung, and a delete button.
        /// </summary>
        private void ConfigureDonThuocGrid()
        {
            dgvDonThuoc.AutoGenerateColumns = false;
            dgvDonThuoc.AllowUserToAddRows = false;
            dgvDonThuoc.AllowUserToDeleteRows = false;
            dgvDonThuoc.ReadOnly = true;
            dgvDonThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonThuoc.MultiSelect = false;
            dgvDonThuoc.RowHeadersVisible = false;
            dgvDonThuoc.BackgroundColor = Color.White;
            dgvDonThuoc.BorderStyle = BorderStyle.None;
            dgvDonThuoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDonThuoc.GridColor = Color.FromArgb(240, 242, 245);
            dgvDonThuoc.RowTemplate.Height = 40;

            // Header style
            dgvDonThuoc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);
            dgvDonThuoc.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDonThuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvDonThuoc.ColumnHeadersHeight = 36;
            dgvDonThuoc.EnableHeadersVisualStyles = false;
            dgvDonThuoc.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvDonThuoc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvDonThuoc.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvDonThuoc.Columns.Clear();

            // STT (computed, not bound)
            dgvDonThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "STT",
                HeaderText = "STT",
                Width = 50,
                ReadOnly = true
            });

            // Hidden MaThuoc
            dgvDonThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaThuoc",
                DataPropertyName = "MaThuoc",
                Visible = false
            });

            dgvDonThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenThuoc",
                HeaderText = "Tên thuốc",
                DataPropertyName = "TenThuoc",
                Width = 220,
                ReadOnly = true
            });

            dgvDonThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonVi",
                HeaderText = "Đơn vị",
                DataPropertyName = "DonVi",
                Width = 80,
                ReadOnly = true
            });

            dgvDonThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoLuong",
                HeaderText = "Số lượng",
                DataPropertyName = "SoLuong",
                Width = 80,
                ReadOnly = true
            });

            dgvDonThuoc.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LieuDung",
                HeaderText = "Liều dùng",
                DataPropertyName = "LieuDung",
                Width = 180,
                ReadOnly = true
            });

            // Delete button column (Requirement 7.7)
            var colDelete = new DataGridViewButtonColumn
            {
                Name = "colXoa",
                HeaderText = "",
                Text = "🗑️ Xóa",
                UseColumnTextForButtonValue = true,
                Width = 80,
                FlatStyle = FlatStyle.Flat
            };
            dgvDonThuoc.Columns.Add(colDelete);

            // Bind the in-memory table
            dgvDonThuoc.DataSource = _donThuocTable;
        }

        // =============================================
        // Data loading
        // =============================================

        /// <summary>
        /// Loads patient info from sp_GetPhieuKhamByMaLich using MaPK.
        /// Fills the left panel labels.
        /// </summary>
        private void LoadPatientInfo()
        {
            try
            {
                DataTable dt = ThuocBLL.GetPhieuKhamByMaPK(_maPK);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    lblMaPK_Value.Text = _maPK.ToString();

                    lblTenBN_Value.Text = row.Table.Columns.Contains("TenBN") && row["TenBN"] != DBNull.Value
                        ? row["TenBN"].ToString()
                        : "-";

                    if (row.Table.Columns.Contains("NgayKham") && row["NgayKham"] != DBNull.Value)
                    {
                        try
                        {
                            lblNgayKham_Value.Text = Convert.ToDateTime(row["NgayKham"]).ToString("dd/MM/yyyy");
                        }
                        catch
                        {
                            lblNgayKham_Value.Text = row["NgayKham"].ToString();
                        }
                    }
                    else
                    {
                        lblNgayKham_Value.Text = "-";
                    }

                    lblTenBS_Value.Text = row.Table.Columns.Contains("TenBS") && row["TenBS"] != DBNull.Value
                        ? row["TenBS"].ToString()
                        : "-";
                }
                else
                {
                    lblMaPK_Value.Text = _maPK.ToString();
                }
            }
            catch (Exception ex)
            {
                // Non-fatal — just show the MaPK
                lblMaPK_Value.Text = _maPK.ToString();
                lblTenBN_Value.Text = "(Lỗi tải thông tin)";
                System.Diagnostics.Debug.WriteLine($"LoadPatientInfo error: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads the full medicine catalogue from sp_GetAllThuoc and binds to dgvDanhMucThuoc.
        /// </summary>
        private void LoadDanhMucThuoc()
        {
            try
            {
                _danhMucThuocFull = ThuocBLL.GetAll();

                dgvDanhMucThuoc.DataSource = _danhMucThuocFull;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh mục thuốc:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============================================
        // Event handlers — search / filter
        // =============================================

        /// <summary>
        /// Real-time filter on dgvDanhMucThuoc by TenThuoc LIKE %input%.
        /// Requirement 7.4
        /// </summary>
        private void txtTimThuoc_TextChanged(object sender, EventArgs e)
        {
            if (_danhMucThuocFull == null) return;

            string keyword = txtTimThuoc.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(keyword))
            {
                _danhMucThuocFull.DefaultView.RowFilter = "";
            }
            else
            {
                _danhMucThuocFull.DefaultView.RowFilter = $"TenThuoc LIKE '%{keyword}%'";
            }
        }

        // =============================================
        // Event handlers — add drug to prescription
        // =============================================

        /// <summary>
        /// Validates selection, checks for duplicates (Requirement 7.6), adds to in-memory table.
        /// </summary>
        private void btnThemVaoDon_Click(object sender, EventArgs e)
        {
            // Validate: drug must be selected
            if (dgvDanhMucThuoc.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thuốc từ danh mục.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate: SoLuong >= 1 (Requirement 7.5, BR-34)
            if (numSoLuong.Value < 1)
            {
                MessageBox.Show("Số lượng phải tối thiểu là 1.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numSoLuong.Focus();
                return;
            }

            // Validate: LieuDung not empty (BR-35)
            if (string.IsNullOrWhiteSpace(txtLieuDung.Text))
            {
                MessageBox.Show("Vui lòng nhập liều dùng.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLieuDung.Focus();
                return;
            }

            DataGridViewRow selectedRow = dgvDanhMucThuoc.SelectedRows[0];
            int maThuoc = Convert.ToInt32(selectedRow.Cells["MaThuoc"].Value);
            string tenThuoc = selectedRow.Cells["TenThuoc"].Value?.ToString() ?? "";
            string donVi = selectedRow.Cells["DonVi"].Value?.ToString() ?? "";
            int soLuong = (int)numSoLuong.Value;
            string lieuDung = txtLieuDung.Text.Trim();

            // Check if drug already in prescription (Requirement 7.6, BR-33)
            DataRow[] existing = _donThuocTable.Select($"MaThuoc = {maThuoc}");
            if (existing.Length > 0)
            {
                DialogResult answer = MessageBox.Show(
                    $"Thuốc \"{tenThuoc}\" đã có trong đơn.\nCập nhật số lượng thành {soLuong}?",
                    "Thuốc đã tồn tại",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    existing[0]["SoLuong"] = soLuong;
                    existing[0]["LieuDung"] = lieuDung;
                    RefreshDonThuocSTT();
                }
                return;
            }

            // Add new row to in-memory DataTable
            DataRow newRow = _donThuocTable.NewRow();
            newRow["MaThuoc"] = maThuoc;
            newRow["TenThuoc"] = tenThuoc;
            newRow["DonVi"] = donVi;
            newRow["SoLuong"] = soLuong;
            newRow["LieuDung"] = lieuDung;
            _donThuocTable.Rows.Add(newRow);

            RefreshDonThuocSTT();

            // Reset inputs
            numSoLuong.Value = 1;
            txtLieuDung.Clear();
        }

        // =============================================
        // Event handlers — delete row from prescription
        // =============================================

        /// <summary>
        /// Handles click on the delete button column in dgvDonThuoc.
        /// Removes the row from the in-memory DataTable (Requirement 7.7).
        /// </summary>
        private void dgvDonThuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvDonThuoc.Columns[e.ColumnIndex].Name != "colXoa") return;

            // Get MaThuoc from the bound DataTable row
            DataRowView drv = dgvDonThuoc.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;

            string tenThuoc = drv.Row["TenThuoc"].ToString();

            DialogResult confirm = MessageBox.Show(
                $"Xóa thuốc \"{tenThuoc}\" khỏi đơn?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                drv.Row.Delete();
                _donThuocTable.AcceptChanges();
                RefreshDonThuocSTT();
            }
        }

        // =============================================
        // Event handlers — save prescription
        // =============================================

        /// <summary>
        /// Validates at least 1 drug, builds JSON, calls sp_LuuDonThuoc.
        /// On success disables btnLuuDon and enables btnInDon (Requirement 7.8, 20.5).
        /// </summary>
        private void btnLuuDon_Click(object sender, EventArgs e)
        {
            // Validate: at least 1 drug
            if (_donThuocTable.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một loại thuốc vào đơn.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Build JSON string from _donThuocTable
            string json = BuildDonThuocJson();

            try
            {
                DataTable dtResult = ThuocBLL.LuuDonThuoc(_maPK, json);

                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);
                    string thongBao = dtResult.Rows[0]["ThongBao"].ToString();

                    if (ketQua == 1)
                    {
                        // Get MaDon from result
                        if (dtResult.Rows[0].Table.Columns.Contains("MaDon"))
                        {
                            _maDon = Convert.ToInt32(dtResult.Rows[0]["MaDon"]);
                        }

                        MessageBox.Show(thongBao, "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Disable save button — already saved
                        btnLuuDon.Enabled = false;
                        btnLuuDon.BackColor = Color.FromArgb(156, 163, 175);

                        // Enable print button (Requirement 20.8)
                        btnInDon.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show(thongBao, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Không nhận được phản hồi từ cơ sở dữ liệu.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu đơn thuốc:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============================================
        // Event handlers — print prescription
        // =============================================

        /// <summary>
        /// Prints the prescription using PrintHelper.
        /// Requirements: 20.5, 20.8
        /// </summary>
        private void btnInDon_Click(object sender, EventArgs e)
        {
            if (_maDon <= 0)
            {
                MessageBox.Show("Vui lòng lưu đơn thuốc trước khi in.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PrintHelper.PrintDonThuoc(_maDon);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in đơn thuốc:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============================================
        // Event handlers — close
        // =============================================

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // =============================================
        // Helpers
        // =============================================

        /// <summary>
        /// Refreshes the STT (row number) column in dgvDonThuoc after add/delete.
        /// </summary>
        private void RefreshDonThuocSTT()
        {
            int stt = 1;
            foreach (DataGridViewRow row in dgvDonThuoc.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Cells["STT"].Value = stt++;
                }
            }
        }

        /// <summary>
        /// Builds a JSON array string from _donThuocTable rows.
        /// Format: [{"MaThuoc":X,"SoLuong":Y,"LieuDung":"Z"},...]
        /// </summary>
        private string BuildDonThuocJson()
        {
            var sb = new StringBuilder("[");
            bool first = true;

            foreach (DataRow row in _donThuocTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                if (!first) sb.Append(",");
                first = false;

                int maThuoc = Convert.ToInt32(row["MaThuoc"]);
                int soLuong = Convert.ToInt32(row["SoLuong"]);
                string lieuDung = row["LieuDung"].ToString()
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"");

                sb.Append($"{{\"MaThuoc\":{maThuoc},\"SoLuong\":{soLuong},\"LieuDung\":\"{lieuDung}\"}}");
            }

            sb.Append("]");
            return sb.ToString();
        }
    }
}
