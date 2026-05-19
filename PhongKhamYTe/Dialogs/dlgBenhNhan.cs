using System;
using System.Data;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Dialogs
{
    /// <summary>
    /// Dialog for adding/editing patient information
    /// Requirements: 2.3, 2.4, 2.5, 2.6
    /// </summary>
    public partial class dlgBenhNhan : Form
    {
        private int? _maBN = null;
        private bool _isEditMode = false;

        /// <summary>
        /// Gets the patient ID after successful save
        /// </summary>
        public int? MaBN => _maBN;

        /// <summary>
        /// Constructor for adding new patient
        /// </summary>
        public dlgBenhNhan()
        {
            InitializeComponent();
            _isEditMode = false;
            lblTitle.Text = "Thêm Bệnh Nhân Mới";
            this.Text = "Thêm Bệnh Nhân Mới";
            
            // Set default values
            cbGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Now.AddYears(-30);
            dtpNgaySinh.MaxDate = DateTime.Today;
        }

        /// <summary>
        /// Constructor for editing existing patient
        /// </summary>
        public dlgBenhNhan(int maBN, string tenBN, string cccd, DateTime ngaySinh, 
            string gioiTinh, string soDienThoai, string diaChi)
        {
            InitializeComponent();
            _isEditMode = true;
            _maBN = maBN;
            
            lblTitle.Text = "Sửa Thông Tin Bệnh Nhân";
            this.Text = "Sửa Thông Tin Bệnh Nhân";
            
            // Load existing data
            txtTenBN.Text = tenBN;
            txtCCCD.Text = cccd;
            txtCCCD.Enabled = false; // CCCD cannot be changed per requirements
            dtpNgaySinh.Value = ngaySinh;
            dtpNgaySinh.MaxDate = DateTime.Today;
            cbGioiTinh.SelectedItem = gioiTinh;
            txtSoDienThoai.Text = soDienThoai;
            txtDiaChi.Text = diaChi ?? string.Empty;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Clear previous error
            lblError.Text = string.Empty;

            // Validate required fields using ValidationHelper
            // Requirements: 12.7, 12.8
            
            // Validate name
            if (!ValidationHelper.ValidateName(txtTenBN.Text, "Tên bệnh nhân", out string errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtTenBN);
                return;
            }

            // Validate CCCD
            if (!ValidationHelper.ValidateCCCD(txtCCCD.Text, out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtCCCD);
                return;
            }

            // Validate date of birth
            if (!ValidationHelper.ValidateNgaySinh(dtpNgaySinh.Value, out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, dtpNgaySinh);
                return;
            }

            // Validate phone number
            if (!ValidationHelper.ValidateSoDienThoai(txtSoDienThoai.Text, out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtSoDienThoai);
                return;
            }

            // Check gender selection
            if (!ValidationHelper.ValidateComboBoxRequired(cbGioiTinh, "giới tính", out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, cbGioiTinh);
                return;
            }

            try
            {
                if (_isEditMode)
                {
                    // Update existing patient
                    UpdateBenhNhan();
                }
                else
                {
                    // Add new patient
                    AddBenhNhan();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void AddBenhNhan()
        {
            DataTable result = DatabaseHelper.ExecuteSP("sp_ThemBenhNhan",
                DatabaseHelper.CreateParameter("@TenBN", txtTenBN.Text.Trim()),
                DatabaseHelper.CreateParameter("@CCCD", txtCCCD.Text.Trim()),
                DatabaseHelper.CreateParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                DatabaseHelper.CreateParameter("@GioiTinh", cbGioiTinh.SelectedItem.ToString()),
                DatabaseHelper.CreateParameter("@SoDienThoai", txtSoDienThoai.Text.Trim()),
                DatabaseHelper.CreateParameter("@DiaChi", txtDiaChi.Text.Trim())
            );

            if (result.Rows.Count > 0)
            {
                int ketQua = Convert.ToInt32(result.Rows[0]["KetQua"]);
                
                if (ketQua == 1)
                {
                    _maBN = Convert.ToInt32(result.Rows[0]["MaBN"]);
                    MessageBox.Show("Thêm bệnh nhân thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string thongBao = result.Rows[0]["ThongBao"].ToString();
                    throw new Exception(thongBao);
                }
            }
        }

        private void UpdateBenhNhan()
        {
            DataTable result = DatabaseHelper.ExecuteSP("sp_CapNhatBenhNhan",
                DatabaseHelper.CreateParameter("@MaBN", _maBN.Value),
                DatabaseHelper.CreateParameter("@TenBN", txtTenBN.Text.Trim()),
                DatabaseHelper.CreateParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                DatabaseHelper.CreateParameter("@GioiTinh", cbGioiTinh.SelectedItem.ToString()),
                DatabaseHelper.CreateParameter("@SoDienThoai", txtSoDienThoai.Text.Trim()),
                DatabaseHelper.CreateParameter("@DiaChi", txtDiaChi.Text.Trim())
            );

            if (result.Rows.Count > 0)
            {
                int ketQua = Convert.ToInt32(result.Rows[0]["KetQua"]);
                
                if (ketQua == 1)
                {
                    MessageBox.Show("Cập nhật thông tin bệnh nhân thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string thongBao = result.Rows[0]["ThongBao"].ToString();
                    throw new Exception(thongBao);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
