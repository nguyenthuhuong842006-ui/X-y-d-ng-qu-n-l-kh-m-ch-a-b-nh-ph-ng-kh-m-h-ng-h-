using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Dialogs
{
    /// <summary>
    /// Dialog for adding/editing receptionist information
    /// Requirements: 9.5, 9.6, 9.7, 9.8
    /// </summary>
    public partial class dlgLeTan : Form
    {
        private string _maLT = null;
        private bool _isEditMode = false;

        /// <summary>
        /// Gets the receptionist ID after successful save
        /// </summary>
        public string MaLT => _maLT;

        /// <summary>
        /// Constructor for adding new receptionist
        /// </summary>
        public dlgLeTan()
        {
            InitializeComponent();
            _isEditMode = false;
            lblTitle.Text = "Thêm Lễ Tân Mới";
            this.Text = "Thêm Lễ Tân Mới";
        }

        /// <summary>
        /// Constructor for editing existing receptionist
        /// </summary>
        public dlgLeTan(string maLT)
        {
            InitializeComponent();
            _isEditMode = true;
            _maLT = maLT;
            
            lblTitle.Text = "Sửa Thông Tin Lễ Tân";
            this.Text = "Sửa Thông Tin Lễ Tân";
            
            // Hide account fields in edit mode
            lblTenDangNhap.Visible = false;
            txtTenDangNhap.Visible = false;
            lblMatKhau.Visible = false;
            txtMatKhau.Visible = false;
            
            // Adjust layout
            lblTenLT.Top = lblTenDangNhap.Top;
            txtTenLT.Top = txtTenDangNhap.Top;
            lblSoDT.Top = lblMatKhau.Top;
            txtSoDT.Top = txtMatKhau.Top;
            lblError.Top = lblTenLT.Top + 100;
            btnLuu.Top = lblError.Top + 60;
            btnHuy.Top = lblError.Top + 60;
            
            // Adjust form height
            this.Height = 350;
            
            // Load existing data
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteSP("sp_GetAllLeTan");
                
                foreach (DataRow row in dt.Rows)
                {
                    if (row["MaLT"].ToString() == _maLT)
                    {
                        txtTenLT.Text = row["TenLT"].ToString();
                        txtSoDT.Text = row["SoDienThoai"].ToString();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin lễ tân:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Clear previous error
            lblError.Text = string.Empty;

            // Validate fields
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                if (_isEditMode)
                {
                    // Update existing receptionist
                    UpdateLeTan();
                }
                else
                {
                    // Add new receptionist
                    AddLeTan();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private bool ValidateInput()
        {
            // Validate TenLT using ValidationHelper
            // Requirements: 12.7, 12.8
            if (!ValidationHelper.ValidateName(txtTenLT.Text, "Họ tên lễ tân", out string errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtTenLT);
                return false;
            }

            // Validate SoDT
            if (!ValidationHelper.ValidateSoDienThoai(txtSoDT.Text, out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtSoDT);
                return false;
            }

            // Additional validation for Add mode
            if (!_isEditMode)
            {
                // Validate TenDangNhap
                if (!ValidationHelper.ValidateRequired(txtTenDangNhap.Text, "Tên đăng nhập", out errorMsg))
                {
                    ValidationHelper.ShowValidationError(errorMsg, txtTenDangNhap);
                    return false;
                }

                if (txtTenDangNhap.Text.Trim().Length < 3)
                {
                    ValidationHelper.ShowValidationError("Tên đăng nhập phải có ít nhất 3 ký tự", txtTenDangNhap);
                    return false;
                }

                // Validate MatKhau
                if (!ValidationHelper.ValidatePassword(txtMatKhau.Text, out errorMsg))
                {
                    ValidationHelper.ShowValidationError(errorMsg, txtMatKhau);
                    return false;
                }
            }

            return true;
        }

        private void AddLeTan()
        {
            // Hash password using SHA-256
            string hashedPassword = HashPassword(txtMatKhau.Text);

            DataTable result = DatabaseHelper.ExecuteSP("sp_ThemLeTan_Full",
                DatabaseHelper.CreateParameter("@TenDangNhap", txtTenDangNhap.Text.Trim()),
                DatabaseHelper.CreateParameter("@MatKhau", hashedPassword),
                DatabaseHelper.CreateParameter("@TenLT", txtTenLT.Text.Trim()),
                DatabaseHelper.CreateParameter("@SoDT", txtSoDT.Text.Trim())
            );

            if (result.Rows.Count > 0)
            {
                int ketQua = Convert.ToInt32(result.Rows[0]["KetQua"]);
                
                if (ketQua == 1)
                {
                    _maLT = result.Rows[0]["MaLT"].ToString();
                    MessageBox.Show("Thêm lễ tân thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string thongBao = result.Rows[0]["ThongBao"].ToString();
                    throw new Exception(thongBao);
                }
            }
        }

        private void UpdateLeTan()
        {
            DataTable result = DatabaseHelper.ExecuteSP("sp_SuaLeTan",
                DatabaseHelper.CreateParameter("@MaLT", _maLT),
                DatabaseHelper.CreateParameter("@TenLT", txtTenLT.Text.Trim()),
                DatabaseHelper.CreateParameter("@SoDT", txtSoDT.Text.Trim())
            );

            if (result.Rows.Count > 0)
            {
                int ketQua = Convert.ToInt32(result.Rows[0]["KetQua"]);
                
                if (ketQua == 1)
                {
                    MessageBox.Show("Cập nhật thông tin lễ tân thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string thongBao = result.Rows[0]["ThongBao"].ToString();
                    throw new Exception(thongBao);
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
