using System;

using System.Data;

using System.Drawing;

using System.Windows.Forms;

using PhongKhamYTe.BLL;

using PhongKhamYTe.Helpers;



namespace PhongKhamYTe.Forms

{

    /// <summary>

    /// Form quản lý danh mục thuốc — chỉ dành cho vai trò Quản lý.

    /// Requirements: 8.1, 8.2, 8.3, 8.4, 8.5, 8.6, 8.7, 8.8

    /// </summary>

    public partial class frmQuanLyThuoc : Form

    {

        private int _editingMaThuoc = -1;

        private const string PlaceholderTimThuoc = "🔍 Tìm theo tên thuốc...";



        public frmQuanLyThuoc()

        {

            InitializeComponent();

            ConfigureDataGridView();

        }



        #region Form Load



        private void frmQuanLyThuoc_Load(object sender, EventArgs e)

        {

            if (!SessionManager.IsQuanLy)

            {

                MessageBox.Show(

                    "Bạn không có quyền truy cập chức năng quản lý thuốc.\nChỉ Quản lý mới được phép sử dụng.",

                    "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                this.Close();

                return;

            }

            LoadNhaSXFilter();

            LoadThuoc();

        }



        #endregion



        #region DataGridView Configuration



        private void ConfigureDataGridView()

        {

            dgvThuoc.AutoGenerateColumns = false;

            dgvThuoc.AllowUserToAddRows = false;

            dgvThuoc.AllowUserToDeleteRows = false;

            dgvThuoc.ReadOnly = true;

            dgvThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvThuoc.MultiSelect = false;

            dgvThuoc.RowHeadersVisible = false;

            dgvThuoc.BackgroundColor = Color.White;

            dgvThuoc.BorderStyle = BorderStyle.None;

            dgvThuoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvThuoc.GridColor = Color.FromArgb(240, 242, 245);

            dgvThuoc.RowTemplate.Height = 44;



            dgvThuoc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 156, 219);

            dgvThuoc.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvThuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvThuoc.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            dgvThuoc.ColumnHeadersHeight = 40;

            dgvThuoc.EnableHeadersVisualStyles = false;

            dgvThuoc.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            dgvThuoc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);

            dgvThuoc.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvThuoc.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);



            dgvThuoc.Columns.Clear();



            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaThuoc", DataPropertyName = "MaThuoc", Visible = false });

            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc", HeaderText = "Tên thuốc", DataPropertyName = "TenThuoc", FillWeight = 30 });

            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi", HeaderText = "Đơn vị", DataPropertyName = "DonVi", FillWeight = 10 });

            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "NhaSanXuat", HeaderText = "Nhà sản xuất", DataPropertyName = "NhaSanXuat", FillWeight = 20 });

            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "MoTa", HeaderText = "Mô tả / Công dụng", DataPropertyName = "MoTa", FillWeight = 30 });



            var colEdit = new DataGridViewButtonColumn { Name = "colEdit", HeaderText = "", Text = "✏️ Sửa", UseColumnTextForButtonValue = true, FillWeight = 5 };

            colEdit.DefaultCellStyle.BackColor = Color.FromArgb(227, 242, 253);

            colEdit.DefaultCellStyle.ForeColor = Color.FromArgb(45, 156, 219);

            dgvThuoc.Columns.Add(colEdit);



            var colDelete = new DataGridViewButtonColumn { Name = "colDelete", HeaderText = "", Text = "🗑️ Xóa", UseColumnTextForButtonValue = true, FillWeight = 5 };

            colDelete.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238);

            colDelete.DefaultCellStyle.ForeColor = Color.FromArgb(198, 40, 40);

            dgvThuoc.Columns.Add(colDelete);

        }



        #endregion



        #region Load Data



        private void LoadThuoc()

        {

            try

            {

                string tenThuoc = GetSearchText();

                string nhaSX = cbNhaSX.SelectedIndex <= 0 ? null : cbNhaSX.SelectedItem?.ToString();



                DataTable dt = ThuocBLL.GetAll(tenThuoc, nhaSX);



                dgvThuoc.DataSource = dt;

                lblFooter.Text = $"Tổng: {dt?.Rows.Count ?? 0} thuốc";

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi tải danh sách thuốc:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        private void LoadNhaSXFilter()

        {

            try

            {

                DataTable dt = ThuocBLL.GetDanhSachNhaSX();

                cbNhaSX.Items.Clear();

                cbNhaSX.Items.Add("Tất cả nhà SX");



                AutoCompleteStringCollection acSource = new AutoCompleteStringCollection();

                if (dt != null)

                {

                    foreach (DataRow row in dt.Rows)

                    {

                        string nhaSX = row["NhaSanXuat"]?.ToString();

                        if (!string.IsNullOrWhiteSpace(nhaSX))

                        {

                            cbNhaSX.Items.Add(nhaSX);

                            acSource.Add(nhaSX);

                        }

                    }

                }

                cbNhaSX.SelectedIndex = 0;



                txtNhaSX.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

                txtNhaSX.AutoCompleteSource = AutoCompleteSource.CustomSource;

                txtNhaSX.AutoCompleteCustomSource = acSource;

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi tải danh sách nhà sản xuất:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        #endregion



        #region Filter Events



        private void txtTimThuoc_Enter(object sender, EventArgs e)

        {

            if (txtTimThuoc.Text == PlaceholderTimThuoc) { txtTimThuoc.Text = ""; txtTimThuoc.ForeColor = Color.Black; }

        }



        private void txtTimThuoc_Leave(object sender, EventArgs e)

        {

            if (string.IsNullOrWhiteSpace(txtTimThuoc.Text)) { txtTimThuoc.Text = PlaceholderTimThuoc; txtTimThuoc.ForeColor = Color.Gray; }

        }



        private void txtTimThuoc_TextChanged(object sender, EventArgs e)

        {

            if (txtTimThuoc.Text == PlaceholderTimThuoc) return;

            LoadThuoc();

        }



        private void cbNhaSX_SelectedIndexChanged(object sender, EventArgs e) => LoadThuoc();



        private void btnResetFilter_Click(object sender, EventArgs e)

        {

            txtTimThuoc.Text = PlaceholderTimThuoc;

            txtTimThuoc.ForeColor = Color.Gray;

            cbNhaSX.SelectedIndex = 0;

            LoadThuoc();

        }



        private string GetSearchText()

        {

            string text = txtTimThuoc.Text.Trim();

            return (text == PlaceholderTimThuoc || string.IsNullOrWhiteSpace(text)) ? null : text;

        }



        #endregion



        #region Inline Form



        private void btnThemThuoc_Click(object sender, EventArgs e)

        {

            _editingMaThuoc = -1;

            ClearInlineForm();

            lblInlineTitle.Text = "➕ Thêm thuốc mới";

            pnlInlineForm.Visible = true;

            txtTenThuoc.Focus();

        }



        private void ShowEditForm(int maThuoc, string tenThuoc, string donVi, string nhaSX, string moTa)

        {

            _editingMaThuoc = maThuoc;

            txtTenThuoc.Text = tenThuoc ?? "";

            txtDonVi.Text = donVi ?? "";

            txtNhaSX.Text = nhaSX ?? "";

            txtMoTa.Text = moTa ?? "";

            lblInlineTitle.Text = "✏️ Sửa thuốc";

            pnlInlineForm.Visible = true;

            txtTenThuoc.Focus();

        }



        private void ClearInlineForm()

        {

            txtTenThuoc.Text = "";

            txtDonVi.Text = "";

            txtNhaSX.Text = "";

            txtMoTa.Text = "";

        }



        private void btnHuyInline_Click(object sender, EventArgs e)

        {

            pnlInlineForm.Visible = false;

            _editingMaThuoc = -1;

        }



        private void btnLuuThuoc_Click(object sender, EventArgs e)

        {

            if (string.IsNullOrWhiteSpace(txtTenThuoc.Text))

            {

                MessageBox.Show("Vui lòng nhập tên thuốc.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtTenThuoc.Focus(); return;

            }

            if (string.IsNullOrWhiteSpace(txtDonVi.Text))

            {

                MessageBox.Show("Vui lòng nhập đơn vị.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtDonVi.Focus(); return;

            }



            try

            {

                string tenThuoc = txtTenThuoc.Text.Trim();

                string donVi = txtDonVi.Text.Trim();

                string nhaSX = string.IsNullOrWhiteSpace(txtNhaSX.Text) ? null : txtNhaSX.Text.Trim();

                string moTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim();



                DataTable dtResult;

                if (_editingMaThuoc == -1)

                {

                    dtResult = ThuocBLL.Them(tenThuoc, donVi, nhaSX, moTa);

                }

                else

                {

                    dtResult = ThuocBLL.Sua(_editingMaThuoc, tenThuoc, donVi, nhaSX, moTa);

                }



                if (dtResult != null && dtResult.Rows.Count > 0)

                {

                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);

                    string thongBao = dtResult.Rows[0]["ThongBao"]?.ToString();



                    if (ketQua == 1)

                    {

                        pnlInlineForm.Visible = false;

                        _editingMaThuoc = -1;

                        LoadNhaSXFilter();

                        LoadThuoc();

                        MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }

                    else

                    {

                        MessageBox.Show(thongBao, "Không thể lưu", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi lưu thuốc:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        #endregion



        #region Grid Actions



        private void dgvThuoc_CellContentClick(object sender, DataGridViewCellEventArgs e)

        {

            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvThuoc.Rows[e.RowIndex];

            int maThuoc = Convert.ToInt32(row.Cells["MaThuoc"].Value);

            string tenThuoc = row.Cells["TenThuoc"].Value?.ToString();

            string colName = dgvThuoc.Columns[e.ColumnIndex].Name;



            if (colName == "colEdit")

                ShowEditForm(maThuoc, tenThuoc, row.Cells["DonVi"].Value?.ToString(), row.Cells["NhaSanXuat"].Value?.ToString(), row.Cells["MoTa"].Value?.ToString());

            else if (colName == "colDelete")

                DeleteThuoc(maThuoc, tenThuoc);

        }



        private void DeleteThuoc(int maThuoc, string tenThuoc)

        {

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa thuốc \"{tenThuoc}\"?\nThao tác này không thể hoàn tác.",

                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;



            try

            {

                DataTable dtResult = ThuocBLL.Xoa(maThuoc);



                if (dtResult != null && dtResult.Rows.Count > 0)

                {

                    int ketQua = Convert.ToInt32(dtResult.Rows[0]["KetQua"]);

                    string thongBao = dtResult.Rows[0]["ThongBao"]?.ToString();



                    if (ketQua == 1)

                    {

                        LoadThuoc();

                        MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }

                    else if (ketQua == -2)

                    {

                        MessageBox.Show($"{thongBao}\n\nGợi ý: Hãy sử dụng chức năng ✏️ Sửa để cập nhật thông tin thuốc thay vì xóa.",

                            "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }

                    else

                    {

                        MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Lỗi khi xóa thuốc:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }



        #endregion

    }

}

