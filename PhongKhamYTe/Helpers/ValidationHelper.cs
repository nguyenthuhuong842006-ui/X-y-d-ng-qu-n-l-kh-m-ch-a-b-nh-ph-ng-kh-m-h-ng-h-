using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Centralized validation helper for all forms
    /// Validates data before calling stored procedures to prevent crashes
    /// Requirements: 12.7, 12.8
    /// </summary>
    public static class ValidationHelper
    {
        #region CCCD Validation

        /// <summary>
        /// Validate CCCD (Citizen ID) - must be exactly 12 digits
        /// Requirements: 2.4, BR-02
        /// </summary>
        public static bool ValidateCCCD(string cccd, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(cccd))
            {
                errorMessage = "CCCD không được để trống";
                return false;
            }

            // Remove any whitespace
            cccd = cccd.Trim();

            // Check length
            if (cccd.Length != 12)
            {
                errorMessage = "CCCD phải đúng 12 chữ số";
                return false;
            }

            // Check if all characters are digits
            if (!Regex.IsMatch(cccd, @"^\d{12}$"))
            {
                errorMessage = "CCCD chỉ được chứa chữ số (0-9)";
                return false;
            }

            return true;
        }

        #endregion

        #region Phone Number Validation

        /// <summary>
        /// Validate phone number - must be 10-11 digits
        /// Requirements: BR-03
        /// </summary>
        public static bool ValidateSoDienThoai(string soDienThoai, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(soDienThoai))
            {
                errorMessage = "Số điện thoại không được để trống";
                return false;
            }

            // Remove any whitespace
            soDienThoai = soDienThoai.Trim();

            // Check if all characters are digits
            if (!Regex.IsMatch(soDienThoai, @"^\d+$"))
            {
                errorMessage = "Số điện thoại chỉ được chứa chữ số (0-9)";
                return false;
            }

            // Check length (10-11 digits)
            if (soDienThoai.Length < 10 || soDienThoai.Length > 11)
            {
                errorMessage = "Số điện thoại phải có 10-11 chữ số";
                return false;
            }

            return true;
        }

        #endregion

        #region Date of Birth Validation

        /// <summary>
        /// Validate date of birth - cannot be in the future
        /// Requirements: 2.5
        /// </summary>
        public static bool ValidateNgaySinh(DateTime ngaySinh, out string errorMessage)
        {
            errorMessage = string.Empty;
            DateTime today = DateTime.Today;

            if (ngaySinh.Date > today)
            {
                errorMessage = "Ngày sinh không thể trong tương lai";
                return false;
            }

            // Check if age is reasonable (not more than 150 years old)
            if (ngaySinh.Date < today.AddYears(-150))
            {
                errorMessage = "Ngày sinh không hợp lệ (quá xa trong quá khứ)";
                return false;
            }

            return true;
        }

        #endregion

        #region Required Field Validation

        /// <summary>
        /// Validate that a text field is not empty
        /// </summary>
        public static bool ValidateRequired(string value, string fieldName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                errorMessage = $"{fieldName} không được để trống";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validate that a ComboBox has a selection
        /// Fixed BUG-02: Check SelectedIndex and Text instead of SelectedValue
        /// </summary>
        public static bool ValidateComboBoxRequired(ComboBox comboBox, string fieldName, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Check if nothing is selected
            if (comboBox.SelectedIndex == -1)
            {
                errorMessage = $"Vui lòng chọn {fieldName}";
                return false;
            }

            // Additional check: ensure the selected text is not empty
            // This handles cases where SelectedIndex might be set but Text is empty
            if (string.IsNullOrWhiteSpace(comboBox.Text))
            {
                errorMessage = $"Vui lòng chọn {fieldName}";
                return false;
            }

            return true;
        }

        #endregion

        #region Name Validation

        /// <summary>
        /// Validate person name - cannot be empty and must have minimum length
        /// </summary>
        public static bool ValidateName(string name, string fieldName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = $"{fieldName} không được để trống";
                return false;
            }

            // Check minimum length
            if (name.Trim().Length < 2)
            {
                errorMessage = $"{fieldName} phải có ít nhất 2 ký tự";
                return false;
            }

            return true;
        }

        #endregion

        #region Password Validation

        /// <summary>
        /// Validate password strength
        /// Requirements: 1.7
        /// </summary>
        public static bool ValidatePassword(string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Mật khẩu không được để trống";
                return false;
            }

            if (password.Length < 8)
            {
                errorMessage = "Mật khẩu phải có ít nhất 8 ký tự";
                return false;
            }

            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                errorMessage = "Mật khẩu phải chứa ít nhất 1 chữ hoa";
                return false;
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                errorMessage = "Mật khẩu phải chứa ít nhất 1 chữ số";
                return false;
            }

            return true;
        }

        #endregion

        #region UI Helper Methods

        /// <summary>
        /// Show validation error message and focus on the invalid control
        /// Requirements: 12.7
        /// </summary>
        public static void ShowValidationError(string errorMessage, Control controlToFocus = null)
        {
            MessageBox.Show(
                errorMessage,
                "Lỗi Nhập Liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            // Focus on the invalid control if provided
            if (controlToFocus != null && controlToFocus.CanFocus)
            {
                controlToFocus.Focus();
            }
        }

        /// <summary>
        /// Validate and show error if validation fails
        /// Returns true if valid, false if invalid (and shows error)
        /// </summary>
        public static bool ValidateAndShowError(bool isValid, string errorMessage, Control controlToFocus = null)
        {
            if (!isValid)
            {
                ShowValidationError(errorMessage, controlToFocus);
            }
            return isValid;
        }

        #endregion

        #region Composite Validation Methods

        /// <summary>
        /// Validate all patient data at once
        /// Requirements: 2.3, 2.4, 2.5
        /// </summary>
        public static bool ValidatePatientData(
            string tenBN,
            string cccd,
            DateTime ngaySinh,
            string soDienThoai,
            out string errorMessage,
            out Control invalidControl)
        {
            errorMessage = string.Empty;
            invalidControl = null;

            // Validate name
            if (!ValidateName(tenBN, "Tên bệnh nhân", out errorMessage))
            {
                return false;
            }

            // Validate CCCD
            if (!ValidateCCCD(cccd, out errorMessage))
            {
                return false;
            }

            // Validate date of birth
            if (!ValidateNgaySinh(ngaySinh, out errorMessage))
            {
                return false;
            }

            // Validate phone number
            if (!ValidateSoDienThoai(soDienThoai, out errorMessage))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validate staff data (Bác sĩ, Lễ tân, Quản lý)
        /// Requirements: 9.4, 9.5
        /// </summary>
        public static bool ValidateStaffData(
            string tenNhanVien,
            string soDienThoai,
            string tenDangNhap,
            string matKhau,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validate name
            if (!ValidateName(tenNhanVien, "Tên nhân viên", out errorMessage))
            {
                return false;
            }

            // Validate phone number
            if (!ValidateSoDienThoai(soDienThoai, out errorMessage))
            {
                return false;
            }

            // Validate username
            if (!ValidateRequired(tenDangNhap, "Tên đăng nhập", out errorMessage))
            {
                return false;
            }

            // Validate password (only for new staff)
            if (!string.IsNullOrEmpty(matKhau))
            {
                if (!ValidatePassword(matKhau, out errorMessage))
                {
                    return false;
                }
            }

            return true;
        }

        #endregion
    }
}
