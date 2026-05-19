using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Dialogs
{
    public partial class dlgDoiMatKhau : Form
    {
        private bool[] validationChecks = new bool[4]; // 4 tiêu chí validation

        public dlgDoiMatKhau()
        {
            InitializeComponent();
            InitializeValidation();
        }

        private void InitializeValidation()
        {
            // Khởi tạo tất cả checks là false
            for (int i = 0; i < validationChecks.Length; i++)
            {
                validationChecks[i] = false;
            }
            UpdateValidationUI();
        }

        #region Toggle Password Visibility

        private void btnToggleOld_Click(object sender, EventArgs e)
        {
            txtMatKhauCu.UseSystemPasswordChar = !txtMatKhauCu.UseSystemPasswordChar;
        }

        private void btnToggleNew_Click(object sender, EventArgs e)
        {
            txtMatKhauMoi.UseSystemPasswordChar = !txtMatKhauMoi.UseSystemPasswordChar;
        }

        private void btnToggleConfirm_Click(object sender, EventArgs e)
        {
            txtXacNhanMatKhau.UseSystemPasswordChar = !txtXacNhanMatKhau.UseSystemPasswordChar;
        }

        #endregion

        #region Real-time Validation

        private void txtMatKhauMoi_TextChanged(object sender, EventArgs e)
        {
            ValidatePassword();
        }

        private void txtXacNhanMatKhau_TextChanged(object sender, EventArgs e)
        {
            ValidatePassword();
        }

        private void ValidatePassword()
        {
            string newPassword = txtMatKhauMoi.Text;
            string oldPassword = txtMatKhauCu.Text;
            string confirmPassword = txtXacNhanMatKhau.Text;

            // Check 1: Tối thiểu 8 ký tự
            validationChecks[0] = newPassword.Length >= 8;

            // Check 2: Có ít nhất 1 chữ hoa
            validationChecks[1] = newPassword.Any(char.IsUpper);

            // Check 3: Có ít nhất 1 chữ số
            validationChecks[2] = newPassword.Any(char.IsDigit);

            // Check 4: Khác mật khẩu cũ
            validationChecks[3] = !string.IsNullOrEmpty(newPassword) && 
                                   !string.IsNullOrEmpty(oldPassword) && 
                                   newPassword != oldPassword;

            UpdateValidationUI();
        }

        private void UpdateValidationUI()
        {
            // Update check labels
            lblCheck1.Text = validationChecks[0] ? "✅ Tối thiểu 8 ký tự" : "❌ Tối thiểu 8 ký tự";
            lblCheck1.ForeColor = validationChecks[0] ? Color.FromArgb(66, 183, 42) : Color.Gray;

            lblCheck2.Text = validationChecks[1] ? "✅ Có ít nhất 1 chữ hoa" : "❌ Có ít nhất 1 chữ hoa";
            lblCheck2.ForeColor = validationChecks[1] ? Color.FromArgb(66, 183, 42) : Color.Gray;

            lblCheck3.Text = validationChecks[2] ? "✅ Có ít nhất 1 chữ số" : "❌ Có ít nhất 1 chữ số";
            lblCheck3.ForeColor = validationChecks[2] ? Color.FromArgb(66, 183, 42) : Color.Gray;

            lblCheck4.Text = validationChecks[3] ? "✅ Khác mật khẩu cũ" : "❌ Khác mật khẩu cũ";
            lblCheck4.ForeColor = validationChecks[3] ? Color.FromArgb(66, 183, 42) : Color.Gray;

            // Update progress bar
            int passedChecks = validationChecks.Count(c => c);
            progressStrength.Value = passedChecks;

            // Update progress bar color based on strength
            if (passedChecks == 4)
            {
                progressStrength.ForeColor = Color.FromArgb(66, 183, 42); // Green
                lblStrength.Text = "Độ mạnh mật khẩu: Mạnh";
                lblStrength.ForeColor = Color.FromArgb(66, 183, 42);
            }
            else if (passedChecks >= 2)
            {
                progressStrength.ForeColor = Color.FromArgb(247, 181, 0); // Yellow
                lblStrength.Text = "Độ mạnh mật khẩu: Trung bình";
                lblStrength.ForeColor = Color.FromArgb(247, 181, 0);
            }
            else
            {
                progressStrength.ForeColor = Color.FromArgb(228, 64, 95); // Red
                lblStrength.Text = "Độ mạnh mật khẩu: Yếu";
                lblStrength.ForeColor = Color.FromArgb(228, 64, 95);
            }

            // Enable/disable confirm button
            bool allChecksPassed = validationChecks.All(c => c);
            bool passwordsMatch = txtMatKhauMoi.Text == txtXacNhanMatKhau.Text && 
                                  !string.IsNullOrEmpty(txtXacNhanMatKhau.Text);
            
            btnXacNhan.Enabled = allChecksPassed && passwordsMatch;
        }

        #endregion

        #region Button Handlers

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtMatKhauCu.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu cũ.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauCu.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMatKhauMoi.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu mới.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauMoi.Focus();
                    return;
                }

                if (txtMatKhauMoi.Text != txtXacNhanMatKhau.Text)
                {
                    MessageBox.Show("Mật khẩu xác nhận không khớp.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtXacNhanMatKhau.Focus();
                    return;
                }

                // Hash passwords
                string oldPasswordHash = HashPassword(txtMatKhauCu.Text);
                string newPasswordHash = HashPassword(txtMatKhauMoi.Text);

                // Call stored procedure
                var parameters = new[]
                {
                    DatabaseHelper.CreateParameter("@MaTK", SessionManager.MaTK),
                    DatabaseHelper.CreateParameter("@MatKhauCu", oldPasswordHash),
                    DatabaseHelper.CreateParameter("@MatKhauMoi", newPasswordHash)
                };

                DataTable result = DatabaseHelper.ExecuteSP("sp_DoiMatKhau", parameters);

                if (result.Rows.Count > 0)
                {
                    int ketQua = Convert.ToInt32(result.Rows[0]["KetQua"]);

                    if (ketQua == 1)
                    {
                        MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        string thongBao = result.Rows[0]["ThongBao"].ToString();
                        MessageBox.Show(thongBao, "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMatKhauCu.Focus();
                        txtMatKhauCu.SelectAll();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đổi mật khẩu: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region Helper Methods

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Add salt (using username as salt for simplicity)
                string saltedPassword = password + SessionManager.TenDangNhap;
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
                
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        #endregion
    }
}
