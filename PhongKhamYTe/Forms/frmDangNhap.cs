using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using PhongKhamYTe.BLL;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Forms
{
    /// <summary>
    /// Login form for the Phong Kham Y Te system
    /// Handles user authentication with account locking mechanism
    /// Requirements: 1.1, 1.2, 1.3, 1.4, 1.5
    /// </summary>
    public partial class frmDangNhap : Form
    {
        #region Fields

        private Timer _cooldownTimer;
        private int _secondsLeft = 0;
        private int _localFailedAttempts = 0; // Track failed attempts in current session
        private int _currentCycle = 0; // 1=15s, 2=30s, 3=30s then permanent lock

        #endregion

        #region Constructor

        public frmDangNhap()
        {
            InitializeComponent();
            InitializeForm();
        }

        #endregion

        #region Initialization

        /// <summary>
        /// Initialize form settings and event handlers
        /// </summary>
        private void InitializeForm()
        {
            // Hide error label initially
            lblThongBaoLoi.Visible = false;
            lblThongBaoLoi.ForeColor = System.Drawing.Color.Red;

            // Set password character
            txtMatKhau.UseSystemPasswordChar = true;

            // Wire up event handlers
            btnDangNhap.Click += btnDangNhap_Click;
            txtMatKhau.KeyPress += txtMatKhau_KeyPress;
            txtTenDangNhap.KeyPress += txtTenDangNhap_KeyPress;
            btnTogglePassword.Click += btnTogglePassword_Click;

            // Set focus to username textbox
            this.Load += (s, e) => txtTenDangNhap.Focus();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handle login button click
        /// </summary>
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            PerformLogin();
        }

        /// <summary>
        /// Handle Enter key press in username textbox
        /// </summary>
        private void txtTenDangNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtMatKhau.Focus();
            }
        }

        /// <summary>
        /// Handle Enter key press in password textbox
        /// </summary>
        private void txtMatKhau_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                PerformLogin();
            }
        }

        /// <summary>
        /// Handle toggle password visibility button click
        /// </summary>
        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            // Toggle password visibility
            txtMatKhau.UseSystemPasswordChar = !txtMatKhau.UseSystemPasswordChar;
            
            // Update button icon (opposite of current state)
            // When password is hidden (UseSystemPasswordChar=true), show 👁 (eye open to indicate "click to see")
            // When password is visible (UseSystemPasswordChar=false), show 🙈 (eye closed to indicate "click to hide")
            btnTogglePassword.Text = txtMatKhau.UseSystemPasswordChar ? "\U0001F441" : "\U0001F648"; // 👁 : 🙈
            
            // Keep focus on password field
            txtMatKhau.Focus();
        }

        #endregion

        #region Login Logic

        /// <summary>
        /// Perform login authentication
        /// Calls sp_DangNhap stored procedure and handles all result codes
        /// </summary>
        private void PerformLogin()
        {
            try
            {
                // Validate input
                string tenDangNhap = txtTenDangNhap.Text.Trim();
                string matKhau = txtMatKhau.Text;

                if (string.IsNullOrEmpty(tenDangNhap))
                {
                    ShowError("Vui lòng nhập tên đăng nhập.");
                    txtTenDangNhap.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(matKhau))
                {
                    ShowError("Vui lòng nhập mật khẩu.");
                    txtMatKhau.Focus();
                    return;
                }

                // Disable button to prevent double-click
                btnDangNhap.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                // Gọi BLL để đăng nhập (hashing được xử lý trong AuthBLL)

                DataTable result = AuthBLL.DangNhap(tenDangNhap, matKhau);

                // Check if result has rows
                if (result.Rows.Count == 0)
                {
                    ShowError("Không nhận được phản hồi từ hệ thống. Vui lòng thử lại.");
                    return;
                }

                // Parse result
                DataRow row = result.Rows[0];
                int ketQua = Convert.ToInt32(row["KetQua"]);
                string thongBao = row["ThongBao"].ToString();

                // Handle result codes
                switch (ketQua)
                {
                    case 1: // Success
                        HandleLoginSuccess(row);
                        break;

                    case -1: // Account not exist
                        ShowError("Tên đăng nhập hoặc mật khẩu không đúng.");
                        break;

                    case -2: // Account locked (permanent or temporary)
                        HandleAccountLocked(thongBao);
                        break;

                    case -3: // Wrong password
                        HandleWrongPassword(thongBao);
                        break;

                    default:
                        ShowError("Lỗi không xác định. Vui lòng thử lại.");
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Lỗi đăng nhập: {ex.Message}");
            }
            finally
            {
                // Re-enable button and restore cursor
                btnDangNhap.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Handle successful login
        /// Initialize SessionManager and open Mainform
        /// </summary>
        private void HandleLoginSuccess(DataRow row)
        {
            try
            {
                // Extract user information from result
                int maTK = Convert.ToInt32(row["MaTK"]);
                string vaiTro = row["VaiTro"].ToString();
                string tenNhanVien = row["TenNhanVien"].ToString();
                string maNhanVien = row["MaNhanVien"].ToString();
                string loaiBacSi = row["LoaiBacSi"] != DBNull.Value ? row["LoaiBacSi"].ToString() : null;

                // Initialize session
                SessionManager.Initialize(
                    maTK: maTK,
                    tenDangNhap: txtTenDangNhap.Text.Trim(),
                    vaiTro: vaiTro,
                    tenNhanVien: tenNhanVien,
                    maNhanVien: maNhanVien,
                    loaiBacSi: loaiBacSi
                );

                // Reset local counters on successful login
                _localFailedAttempts = 0;
                _currentCycle = 0;
                HideError();

                // Đóng frmDangNhap — Program.cs sẽ phát hiện IsLoggedIn=true và mở Mainform
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError($"Lỗi khởi tạo phiên đăng nhập: {ex.Message}");
            }
        }

        /// <summary>
        /// Handle account locked scenario
        /// Display appropriate message
        /// </summary>
        private void HandleAccountLocked(string thongBao)
        {
            ShowError(thongBao);
            
            // If permanent lock, disable button
            if (thongBao.Contains("vĩnh viễn") || thongBao.Contains("vô hiệu"))
            {
                btnDangNhap.Enabled = false;
            }
        }

        /// <summary>
        /// Handle wrong password scenario
        /// Implements 3-cycle cooldown system: 15s → 30s → 30s → permanent lock
        /// </summary>
        private void HandleWrongPassword(string thongBao)
        {
            _localFailedAttempts++;
            
            // Calculate which cycle we're in (each cycle = 5 attempts)
            int attemptsInCurrentCycle = _localFailedAttempts % 5;
            if (attemptsInCurrentCycle == 0) attemptsInCurrentCycle = 5;
            
            int remainingInCycle = 5 - attemptsInCurrentCycle;
            
            // Determine current cycle (1-3)
            _currentCycle = (_localFailedAttempts - 1) / 5 + 1;
            
            // Check if we've hit the 5th attempt in a cycle
            if (attemptsInCurrentCycle == 5)
            {
                if (_currentCycle == 1)
                {
                    // First cycle: 15 second cooldown
                    StartCooldown(15);
                    ShowError("Bạn đã nhập sai 5 lần. Tài khoản tạm thời bị khóa 15 giây.");
                }
                else if (_currentCycle == 2)
                {
                    // Second cycle: 30 second cooldown
                    StartCooldown(30);
                    ShowError("Bạn đã nhập sai 5 lần nữa. Tài khoản tạm thời bị khóa 30 giây.");
                }
                else if (_currentCycle >= 3)
                {
                    // Third cycle: 30 second cooldown, then permanent lock
                    StartCooldown(30);
                    ShowError("Bạn đã nhập sai 5 lần nữa. Tài khoản tạm thời bị khóa 30 giây. Sau đó nếu vẫn sai sẽ bị khóa vĩnh viễn.");
                }
            }
            else
            {
                // Show warning message based on current cycle
                string warningMessage = "";
                
                if (_currentCycle == 1)
                {
                    warningMessage = $"Mật khẩu hoặc tài khoản sai, bạn còn {remainingInCycle} lần nhập trước khi bị tạm thời khóa 15 giây.";
                }
                else if (_currentCycle == 2)
                {
                    warningMessage = $"Mật khẩu hoặc tài khoản sai, bạn còn {remainingInCycle} lần nhập trước khi bị tạm thời khóa 30 giây.";
                }
                else if (_currentCycle == 3)
                {
                    warningMessage = $"Mật khẩu hoặc tài khoản sai, bạn còn {remainingInCycle} lần nhập trước khi bị khóa.";
                }
                else // _currentCycle >= 4 (after 3rd cooldown)
                {
                    // Permanent lock
                    ShowError("Tài khoản của bạn đã bị khóa. Hãy liên hệ quản trị viên hoặc quản lý.");
                    btnDangNhap.Enabled = false;
                    return;
                }
                
                ShowError(warningMessage);
            }
        }

        #endregion

        #region Cooldown Timer

        /// <summary>
        /// Start cooldown timer with specified duration
        /// Disables login button and shows countdown
        /// Requirements: 1.2
        /// </summary>
        private void StartCooldown(int seconds)
        {
            // Disable button and set countdown
            btnDangNhap.Enabled = false;
            _secondsLeft = seconds;

            // Update button text immediately
            btnDangNhap.Text = $"Đăng nhập ({_secondsLeft}s)";

            // Create and configure timer if not exists
            if (_cooldownTimer == null)
            {
                _cooldownTimer = new Timer();
                _cooldownTimer.Interval = 1000; // 1 second
                _cooldownTimer.Tick += (sender, e) => CooldownTimer_Tick(sender, e);
            }

            // Start the timer
            _cooldownTimer.Start();
        }

        /// <summary>
        /// Handle cooldown timer tick event
        /// Decrements counter and updates button text
        /// </summary>
        private void CooldownTimer_Tick(object sender, EventArgs e)
        {
            _secondsLeft--;

            // Update button text
            btnDangNhap.Text = $"Đăng nhập ({_secondsLeft}s)";

            if (_secondsLeft <= 0)
            {
                // Stop timer and re-enable button
                _cooldownTimer.Stop();
                btnDangNhap.Enabled = true;
                btnDangNhap.Text = "Đăng nhập";
                
                // Hide warning message after cooldown expires
                HideError();
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Hash password using SHA-256
        /// </summary>
        /// <param name="password">Plain text password</param>
        /// <returns>SHA-256 hash as hexadecimal string</returns>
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

        /// <summary>
        /// Display error message in lblThongBaoLoi
        /// </summary>
        /// <param name="message">Error message to display</param>
        private void ShowError(string message)
        {
            lblThongBaoLoi.Text = message;
            lblThongBaoLoi.Visible = true;
        }

        /// <summary>
        /// Hide error message
        /// </summary>
        private void HideError()
        {
            lblThongBaoLoi.Visible = false;
        }

        #endregion

        #region Cleanup

        /// <summary>
        /// Clean up resources when form is closing
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Stop and dispose timer if running
            if (_cooldownTimer != null)
            {
                _cooldownTimer.Stop();
                _cooldownTimer.Dispose();
                _cooldownTimer = null;
            }

            base.OnFormClosing(e);
        }

        #endregion

        private void pnlBackground_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
