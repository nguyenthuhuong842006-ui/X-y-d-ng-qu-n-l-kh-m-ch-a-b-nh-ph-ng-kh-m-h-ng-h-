using System;
using System.Text.RegularExpressions;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Validator for patient (Bệnh Nhân) data
    /// Requirements: 2.4, 2.5, BR-02, BR-03
    /// </summary>
    public static class BenhNhanValidator
    {
        /// <summary>
        /// Validate CCCD (Citizen ID) - must be exactly 12 digits
        /// </summary>
        public static (bool isValid, string errorMessage) ValidateCCCD(string cccd)
        {
            if (string.IsNullOrWhiteSpace(cccd))
            {
                return (false, "CCCD không được để trống");
            }

            // Remove any whitespace
            cccd = cccd.Trim();

            // Check length
            if (cccd.Length != 12)
            {
                return (false, "CCCD phải đúng 12 chữ số");
            }

            // Check if all characters are digits
            if (!Regex.IsMatch(cccd, @"^\d{12}$"))
            {
                return (false, "CCCD chỉ được chứa chữ số");
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Validate date of birth - cannot be in the future
        /// </summary>
        public static (bool isValid, string errorMessage) ValidateNgaySinh(DateTime ngaySinh)
        {
            DateTime today = DateTime.Today;

            if (ngaySinh.Date > today)
            {
                return (false, "Ngày sinh không thể trong tương lai");
            }

            // Check if age is reasonable (not more than 150 years old)
            if (ngaySinh.Date < today.AddYears(-150))
            {
                return (false, "Ngày sinh không hợp lệ");
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Validate phone number - must be 10-11 digits
        /// </summary>
        public static (bool isValid, string errorMessage) ValidateSoDienThoai(string soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(soDienThoai))
            {
                return (false, "Số điện thoại không được để trống");
            }

            // Remove any whitespace
            soDienThoai = soDienThoai.Trim();

            // Check if all characters are digits
            if (!Regex.IsMatch(soDienThoai, @"^\d+$"))
            {
                return (false, "Số điện thoại chỉ được chứa chữ số");
            }

            // Check length (10-11 digits)
            if (soDienThoai.Length < 10 || soDienThoai.Length > 11)
            {
                return (false, "Số điện thoại phải có 10-11 chữ số");
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Validate patient name - cannot be empty
        /// </summary>
        public static (bool isValid, string errorMessage) ValidateTenBN(string tenBN)
        {
            if (string.IsNullOrWhiteSpace(tenBN))
            {
                return (false, "Tên bệnh nhân không được để trống");
            }

            // Check minimum length
            if (tenBN.Trim().Length < 2)
            {
                return (false, "Tên bệnh nhân phải có ít nhất 2 ký tự");
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Validate all patient data at once
        /// </summary>
        public static (bool isValid, string errorMessage) ValidateAll(
            string tenBN, 
            string cccd, 
            DateTime ngaySinh, 
            string soDienThoai)
        {
            var tenResult = ValidateTenBN(tenBN);
            if (!tenResult.isValid)
                return tenResult;

            var cccdResult = ValidateCCCD(cccd);
            if (!cccdResult.isValid)
                return cccdResult;

            var ngaySinhResult = ValidateNgaySinh(ngaySinh);
            if (!ngaySinhResult.isValid)
                return ngaySinhResult;

            var sdtResult = ValidateSoDienThoai(soDienThoai);
            if (!sdtResult.isValid)
                return sdtResult;

            return (true, string.Empty);
        }
    }
}
