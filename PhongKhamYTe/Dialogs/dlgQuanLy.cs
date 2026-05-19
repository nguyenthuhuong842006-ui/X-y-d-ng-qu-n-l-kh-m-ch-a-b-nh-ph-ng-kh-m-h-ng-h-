using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Dialogs
{
    /// <summary>
    /// Dialog for adding manager (Quản lý only supports Add, not Edit)
    /// Requirements: 9.12, 9.13
    /// </summary>
    public partial class dlgQuanLy : Form
    {
        private string _maQL = null;

        /// <summary>
        /// Gets the manager ID after successful save
        /// </summary>
        public string MaQL => _maQL;

        /// <summary>
        /// Constructor for adding new manager
        /// </summary>
        public dlgQuanLy()
        {
            InitializeComponent();
            lblTitle.Text = "Thêm Quản Lý Mới";
            this.Text = "Thêm Quản Lý Mới";
            
            // Show warning about full system access
            lblWarning.Text = "⚠️ CẢNH BÁO: Tài khoản này sẽ có toàn quyền hệ thống!";
            lblWarning.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);
            lblWarning.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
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

            // Confirm action
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn tạo tài khoản Quản lý mới?\n\n" +
                "Tài khoản này sẽ có toàn quyền truy cập và quản lý hệ thống.",
                "Xác nhận tạo Quản lý",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                AddQuanLy();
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
            // Validate using ValidationHelper
            // Requirements: 12.7, 12.8
            
            // Validate TenDangNhap
            if (!ValidationHelper.ValidateRequired(txtTenDangNhap.Text, "Tên đăng nhập", out string errorMsg))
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

            // Validate TenQL
            if (!ValidationHelper.ValidateName(txtTenQL.Text, "Họ tên quản lý", out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtTenQL);
                return false;
            }

            // Validate SoDT
            if (!ValidationHelper.ValidateSoDienThoai(txtSoDT.Text, out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtSoDT);
                return false;
            }

            return true;
        }

        private void AddQuanLy()
        {
            // Hash password using SHA-256
            string hashedPassword = HashPassword(txtMatKhau.Text);

            DataTable result = DatabaseHelper.ExecuteSP("sp_TaoTaiKhoan_QuanLy",
                DatabaseHelper.CreateParameter("@TenDangNhap", txtTenDangNhap.Text.Trim()),
                DatabaseHelper.CreateParameter("@MatKhau", hashedPassword),
                DatabaseHelper.CreateParameter("@TenQL", txtTenQL.Text.Trim()),
                DatabaseHelper.CreateParameter("@SoDT", txtSoDT.Text.Trim())
            );

            if (result.Rows.Count > 0)
            {
                int ketQua = Convert.ToInt32(result.Rows[0]["KetQua"]);
                
                if (ketQua == 1)
                {
                    _maQL = result.Rows[0]["MaQL"].ToString();
                    MessageBox.Show("Thêm quản lý thành công!", "Thành công",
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
